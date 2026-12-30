// Draws a model as a hologram that stands out against both pale and dark backgrounds.
// Opacity is separate from the glow, so the background is covered evenly instead of only behind the scan lines.
Shader "DaftAppleGames/HoloDisplayHologram"
{
	Properties
	{
		[Header(Colour)]
		[HDR] _BodyColor("Body Color", Color) = (0, 0.16, 0.62, 1)
		[HDR] _EdgeColor("Edge Color", Color) = (0.2, 2, 2.6, 1)
		_Brightness("Brightness", Range(0, 4)) = 1

		[Header(Visibility)]
		_Opacity("Opacity", Range(0, 1)) = 0.82
		_EdgeWidth("Edge Width", Range(0.1, 1)) = 0.45

		[Header(Scan Lines)]
		[NoScaleOffset] _LineTexture("Line Texture", 2D) = "gray" {}
		_LineStrength("Line Strength", Range(0, 3)) = 1
		_LineScale("Line Scale", Float) = 1
		_LineSpeed("Line Speed", Float) = 0.1

		[Header(Glitch)]
		_GlitchFrequency("Glitches Per Minute", Range(0, 30)) = 6
		_GlitchMagnitude("Glitch Magnitude", Range(0, 1)) = 0.5
		[HideInInspector] _GlitchSeed("Glitch Seed", Float) = 0
	}

	SubShader
	{
		Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
		Cull Back

		CGINCLUDE
		#include "UnityCG.cginc"

		sampler2D _HoloDisplayBackground;
		sampler2D _LineTexture;
		float4 _BodyColor;
		float4 _EdgeColor;
		float _Brightness;
		float _Opacity;
		float _EdgeWidth;
		float _LineStrength;
		float _LineScale;
		float _LineSpeed;
		float _GlitchFrequency;
		float _GlitchMagnitude;
		float _GlitchSeed;

		struct v2f
		{
			float4 pos : SV_POSITION;
			float3 worldPos : TEXCOORD0;
			float3 worldNormal : TEXCOORD1;
			float4 grabPos : TEXCOORD2;
			// How strong the glitch is, which of its random patterns is showing, and which slices this pass draws
			nointerpolation float3 glitch : TEXCOORD3;
		};

		static const float GlitchLength = 0.6;
		static const float GlitchStepsPerSecond = 14;

		// 0 to 1, always the same for the same input
		float GlitchRandom(float3 p)
		{
			p = frac(p * 0.1031);
			p += dot(p, p.zyx + 31.32);
			return frac((p.x + p.y) * p.z);
		}

		// Returns how strong the glitch is now, 0 for none, and the number of its current random pattern
		float2 GetGlitch()
		{
			// Time is split into equal slots, with one glitch at a random moment in each
			float slotLength = 60 / max(_GlitchFrequency, 0.01);
			float slotTime = _Time.y / slotLength;
			float slot = floor(slotTime);
			float3 slotKey = float3(slot, _GlitchSeed * 977, 0);
			float start = GlitchRandom(slotKey + 0.5) * (slotLength - 1);
			float time = (slotTime - slot) * slotLength - start;
			if (_GlitchFrequency < 0.01 || time < 0 || time > GlitchLength)
			{
				return 0;
			}

			// The pattern jumps a few times during a glitch, and some of the jumps go back to normal for a moment
			float pattern = floor(time * GlitchStepsPerSecond) + floor(GlitchRandom(slotKey + 7.5) * 500) * 10;
			float level = GlitchRandom(float3(pattern, 3.7, 1.3));
			return float2(level < 0.2 ? 0 : lerp(0.6, 1, level) * _GlitchMagnitude, pattern);
		}

		// Which pass draws a height: 0 for the normal one, 1 and 2 for the two that are moved sideways
		float GetSlice(float height, float strength, float pattern)
		{
			float thick = GlitchRandom(float3(floor(height * 7), pattern, 11));
			float thin = GlitchRandom(float3(floor(height * 28), pattern, 23));
			float torn = strength * 0.9;
			float pick = thin < torn * 0.5 ? thin / 0.5 : thick;
			return pick < torn * 0.5 ? 1 : pick < torn ? 2 : 0;
		}

		v2f GetVertex(appdata_base v, float slice, float direction)
		{
			v2f o;
			o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
			o.glitch = float3(GetGlitch(), slice);
			// Moved along the screen, which keeps the heights the same, so that the slices of all passes fit together
			float offset = lerp(0.04, 0.3, GlitchRandom(float3(o.glitch.y, slice, 31))) * o.glitch.x;
			o.worldPos += UNITY_MATRIX_V[0].xyz * offset * direction;
			o.pos = mul(UNITY_MATRIX_VP, float4(o.worldPos, 1));
			if (slice > 0 && o.glitch.x <= 0)
			{
				// Nothing to draw: puts every vertex on the same point outside the screen
				o.pos = float4(2, 2, 2, 1);
			}
			o.worldNormal = UnityObjectToWorldNormal(v.normal);
			o.grabPos = ComputeGrabScreenPos(o.pos);
			return o;
		}

		v2f vert(appdata_base v)
		{
			return GetVertex(v, 0, 0);
		}

		v2f vertRight(appdata_base v)
		{
			return GetVertex(v, 1, 1);
		}

		v2f vertLeft(appdata_base v)
		{
			return GetVertex(v, 2, -1);
		}

		float4 frag(v2f i) : SV_Target
		{
			float strength = i.glitch.x;
			float pattern = i.glitch.y;
			if (strength > 0 && abs(GetSlice(i.worldPos.y, strength, pattern) - i.glitch.z) > 0.5)
			{
				discard;
			}

			// 0 where the surface faces the player, 1 where it turns away
			float3 viewDir = normalize(UnityWorldSpaceViewDir(i.worldPos));
			float facingAway = 1 - saturate(dot(normalize(i.worldNormal), viewDir));
			float edge = pow(facingAway, 1 / _EdgeWidth);

			// World position keeps the lines level and still while the model turns
			float2 lineUV = i.worldPos.xy * _LineScale + float2(0, _LineSpeed * _Time.y);
			float lines = tex2D(_LineTexture, lineUV).r * _LineStrength;

			float shading = lerp(0.35, 1, facingAway);
			float3 body = _BodyColor.rgb * shading * (0.25 + 3.5 * lines);
			float3 glow = _EdgeColor.rgb * edge * (0.6 + 1.5 * lines);

			float alpha = lerp(_Opacity, 1, saturate(max(edge, lines)));
			// The glow is added in full, and the opacity decides only how much of the background is covered
			float3 background = tex2Dproj(_HoloDisplayBackground, i.grabPos).rgb;
			float3 hologram = (body + glow) * _Brightness + background * (1 - alpha);

			if (strength > 0)
			{
				// Static: fine grain that drops out or lights up, gathered in horizontal bars. It changes faster than the slices.
				float bar = GlitchRandom(float3(floor(i.worldPos.y * 10), pattern, 41));
				float amount = strength * lerp(0.1, 0.8, bar * bar);
				float across = dot(i.worldPos, UNITY_MATRIX_V[0].xyz);
				float grain = GlitchRandom(float3(floor(across * 130), floor(i.worldPos.y * 260), pattern + floor(frac(_Time.y) * 30) * 17));
				hologram = lerp(hologram, background, grain < amount ? 0.85 : 0);
				hologram += grain > 1 - amount * 0.4 ? _EdgeColor.rgb * _Brightness * 0.5 : 0;
			}
			return float4(hologram, 1);
		}
		ENDCG

		// A copy of the scene behind the holograms, shared by all of them
		GrabPass { "_HoloDisplayBackground" }

		// Blends with that copy instead of with the screen, so only the nearest surface shows. With normal blending, a model
		// made of several meshes changes brightness when it turns, because the order in which its meshes are drawn swaps.
		Pass
		{
			ZWrite On
			ColorMask RGB

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			ENDCG
		}

		// The slices that a glitch moves to the right
		Pass
		{
			ZWrite On
			ColorMask RGB

			CGPROGRAM
			#pragma vertex vertRight
			#pragma fragment frag
			#pragma target 3.0
			ENDCG
		}

		// The slices that a glitch moves to the left
		Pass
		{
			ZWrite On
			ColorMask RGB

			CGPROGRAM
			#pragma vertex vertLeft
			#pragma fragment frag
			#pragma target 3.0
			ENDCG
		}
	}
}

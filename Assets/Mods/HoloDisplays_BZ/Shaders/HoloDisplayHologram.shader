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
	}

	SubShader
	{
		Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
		Cull Back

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

			struct v2f
			{
				float4 pos : SV_POSITION;
				float3 worldPos : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
				float4 grabPos : TEXCOORD2;
			};

			v2f vert(appdata_base v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				o.grabPos = ComputeGrabScreenPos(o.pos);
				return o;
			}

			float4 frag(v2f i) : SV_Target
			{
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
				return float4((body + glow) * _Brightness + background * (1 - alpha), 1);
			}
			ENDCG
		}
	}
}

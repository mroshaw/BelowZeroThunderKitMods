# Vehicle Framework BZ: ThunderKit compilation

Unity 2019's Editor script compilation and ThunderKit's assembly staging are separate compilation paths. CSharpCompilerSettingsForUnity hooks Editor compilation, but does not hook the standalone `AssemblyBuilder` used by `StageAssembliesExt`. Consequently, working Editor compilation did not establish that a ThunderKit release build would support C# 11.

`StageAssembliesExt` now checks the compiler configuration for each asmdef. When a custom compiler is selected, `CustomCompilerBuild` invokes that compiler directly and uses the compiler package's response-file configuration logic. This preserves the selected language version, nullable settings, analyzers and symbol modifiers. The asmdef directory's `csc.rsp` is also included, which supplies the framework's PolySharp configuration. Assemblies using the built-in compiler retain the existing `AssemblyBuilder` path.

The build uses the native builder's target defines and references, the job's release/debug selection, and the assembly's unsafe setting. It does not copy the Editor-compiled framework DLL. Compiler diagnostics feed the existing pipeline logging and failure handling, and successful outputs pass through the existing staging/weaving code. Compiler response files and raw logs are saved beside assembly artifacts for diagnosis.

The integration calls internal APIs in CSharpCompilerSettingsForUnity through an isolated reflection bridge because that package does not expose a public build API. A package API change may require updating this bridge.

## Current configuration

- Framework asmdef: Microsoft.Net.Compilers.Toolset 4.4.0, language version Latest, nullable enabled.
- Project analyzer settings: PolySharp 1.16.0, restricted to the framework folder.
- `Scripts/csc.rsp` includes `Scripts/PolySharp.globalconfig`, which disables PolySharp's generated EmbeddedAttribute annotation for compatibility with Roslyn 4.4.

## Verification

An isolated Unity pipeline ran the actual `StageAssembliesExt` job for `DaftAppleModTools_BZ.Core` and `VehicleFramework_BZ`, writing artifacts and staged DLLs to `Temp/ThunderKitCompilerValidation`. Both assemblies compiled and staged successfully. The framework compiler log identifies Roslyn 4.4.0; its response file contains Latest, nullable enabled, PolySharp and release optimization, without the UNITY_EDITOR define. Artifact and staged DLL hashes match. Existing framework warnings remain.

This check covers assembly compilation and staging. The full asset-bundle, merge, packaging and deployment pipeline was not run. The temporary validation harness and compiler evidence are retained under Temp; the harness is not shipped as Editor tooling.

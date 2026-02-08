# StrykerX64Repro

Minimal reproduction project for the Stryker.NET x64 binary location bug.

## The Issue

Stryker uses [Buildalyzer](https://github.com/phmonte/Buildalyzer) to resolve the project output path via MSBuild's `TargetDir` property. When a solution has x64 platform configurations and the `OutputPath` includes `$(Platform)`, Stryker fails with:

```
The test project binaries could not be found at ...\bin\<Project>\Debug\...
```

The root cause is in `InputFileResolver.cs`: the solution's per-project platform (e.g. `x64`) is extracted by `GetProjectsWithDetails()` but dropped before reaching Buildalyzer. The initial build runs with `/property:Platform=x64` (output at `bin\...\x64\Debug\`), but Buildalyzer evaluates without Platform and reports `bin\...\AnyCPU\Debug\`.

## Project Structure

```
StrykerX64Repro/
├── Directory.Build.props               # OutputPath with $(Platform)
├── StrykerX64Repro.sln                 # Traditional .sln with Debug|x64 config
├── src/StrykerX64Repro/                # Class library (x64)
├── tests/StrykerX64Repro.Tests/        # xUnit test project (x64)
├── tools/DiagnoseBuild/                # Diagnostic: shows Buildalyzer path vs actual
└── stryker-config.json
```

## Reproducing

### 1. Build and test (works fine)

```bash
dotnet build StrykerX64Repro.sln -c Debug -p:Platform=x64
dotnet test --no-build
```

Output goes to `bin/StrykerX64Repro/x64/Debug/net10.0/StrykerX64Repro.dll`.

### 2. Run Stryker (triggers the error)

```bash
dotnet tool restore
dotnet stryker --config-file stryker-config.json
```

Stryker detects `Debug|x64` from the solution, builds with `Platform=x64`, but Buildalyzer evaluates without Platform → path mismatch → crash.

### 3. Diagnose with Buildalyzer directly

```bash
cd tools/DiagnoseBuild
dotnet run
```

This shows the path Buildalyzer reports vs whether the file actually exists.

## Key Configuration

`Directory.Build.props` uses `$(Platform)` in the output path:

```xml
<OutputPath>$(MSBuildThisFileDirectory)..\bin\$(MSBuildProjectName)\$(Platform)\$(Configuration)\</OutputPath>
```

The `.sln` declares only `Debug|x64` and `Release|x64` solution configurations.

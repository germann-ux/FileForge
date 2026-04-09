# Project Guidelines

## Scope
- Use this workspace instruction file as the single always-on guidance file for the repository.
- Use `FileForge.sln` as the default entry point for build and test tasks.
- The active MAUI app is `FileForge/FileForge.csproj` (project inside the `FileForge/` folder).
- A second root-level `FileForge.csproj` exists but is not part of `FileForge.sln`; do not switch to it unless the user explicitly asks.

## Architecture
- Respect layer boundaries:
  - `FileForge/` is MAUI Blazor UI and composition root.
  - `FileForge.Core/` contains contracts, models, and settings abstractions.
  - `FileForge.infrastructure/` contains implementations, conversion processes, and DI wiring.
  - `PruebasFileForge/` contains tests.
- Keep orchestration logic in `IConversionOrchestrator` implementations, not in UI pages.
- Keep format detection in `IFormatProbe` implementations (magic numbers first, extension only fallback).
- Run conversions inside `IJobScope` from `IFileStore` to preserve isolated temp work and controlled output finalization.

## Build and Test
- Restore: `dotnet restore FileForge.sln`
- Build: `dotnet build FileForge.sln -c Debug`
- Test: `dotnet test PruebasFileForge/PruebasFileForge.csproj`
- Run MAUI app on Windows: `dotnet build FileForge/FileForge.csproj -t:Run -f net8.0-windows10.0.19041.0`

## Conventions
- Conversion capability is declared by each process through `ProcessKey` and `CanHandle(sourceFormat, targetFormat)`.
- Add new conversion support by:
  1. Creating/using a settings DTO in `FileForge.Core/Core/Settings/`.
  2. Implementing `IConversionProcess` in `FileForge.infrastructure/Process/CrossPlatform/` (or platform-specific area when needed).
  3. Registering the process in `FileForge.infrastructure/Conversions/ServiceCollectionExtensions.cs`.
  4. Exposing it in UI (`FileForge/Components/Pages/UploadAndConvert.razor`) when user-facing.
- Preserve the settings resolution chain in `SettingsFactory`: Defaults -> Stub JSON -> Runtime Overrides -> Clamp.
- Prefer `sealed` records/classes for immutable models and concrete service/process implementations, consistent with existing code.

## Environment Pitfalls
- Ensure MAUI workload is installed and aligned with SDK: `dotnet workload install maui` and update when needed.
- Windows target is conditional in the app project and only available on Windows hosts.
- Syncfusion license registration is configured in `FileForge/MauiProgram.cs` under `#if WINDOWS`; do not remove or expose secrets in logs.
- FFmpeg-dependent features rely on discoverability via `FFMPEG_PATH` or system PATH.

## Documentation Map (Link, Do Not Duplicate)
- Project overview and feature scope: `README.md`
- Architecture details and flow: `Docs/arquitectura.md`
- Setup and prerequisites: `Docs/guia.md`
- Product concept and use cases: `Docs/concepto.md`

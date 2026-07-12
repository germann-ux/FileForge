# Guía del Proyecto

## Alcance
- Usa este archivo como guía siempre activa y única para el repositorio.
- Usa `FileForge.sln` como punto de entrada por defecto para compilar y probar.
- La app MAUI activa es `FileForge/FileForge.csproj` (proyecto dentro de `FileForge/`).
- Existe un `FileForge.csproj` en raíz que no pertenece a `FileForge.sln`; no cambiar a ese proyecto salvo petición explícita.

## Arquitectura
- Respeta los límites por capa:
  - `FileForge/`: UI MAUI Blazor y composición de servicios.
  - `FileForge.Core/`: contratos, capacidades, modelos y registro de settings.
  - `FileForge.infrastructure/`: procesos y servicios core multiplataforma.
  - `FileForge.Infrastructure.Windows/`: extensiones y procesos Windows-only.
  - `PruebasFileForge/`: pruebas.
- Mantén la orquestación en `IConversionOrchestrator`; no mover lógica de coordinación a páginas Razor.
- El matching de conversiones se basa en `Capability`, `ProcessKey` y descriptor de ejecución/plataforma; evita comparaciones manuales por proceso.
- Usa `IConversionSettingsRegistry` para resolver settings; evita activación implícita o cadenas ad-hoc.
- `ConversionResult` usa `OutputPaths` como contrato canónico y `PrimaryOutputPath` solo como conveniencia.

## Build y Test
- Restaurar: `dotnet restore FileForge.sln`
- Compilar: `dotnet build FileForge.sln -c Debug`
- Probar: `dotnet test PruebasFileForge/PruebasFileForge.csproj`
- Ejecutar app en Windows: `dotnet build FileForge/FileForge.csproj -t:Run -f net8.0-windows10.0.19041.0`

## Convenciones
- Declara una conversión mediante `ProcessKey` y el contrato de `IConversionProcess`.
- Registra capacidades core en `AddFileForgeCoreConversions()` dentro de `FileForge.infrastructure/Conversions/ServiceCollectionExtensions.cs`.
- Registra extensiones Windows en `AddFileForgeWindowsExtensions()` dentro de `FileForge.Infrastructure.Windows/ServiceCollectionExtensions.cs`.
- En composición MAUI, usa `AddFileForgeCoreConversions()` y agrega `AddFileForgeWindowsExtensions()` solo bajo `#if WINDOWS`.
- Para agregar una conversión nueva:
  1. Crear/actualizar settings DTO en `FileForge.Core/Core/Settings/`.
  2. Implementar `IConversionProcess` en `FileForge.infrastructure/Process/CrossPlatform/` o en `FileForge.Infrastructure.Windows/Processes/`.
  3. Registrar proceso y descriptor de settings en los `ServiceCollectionExtensions` correspondientes.
  4. Exponer la capacidad en UI si aplica.
- Preferir `sealed` para implementaciones concretas y modelos inmutables, consistente con el proyecto.

## Riesgos de Entorno
- Verificar workload MAUI alineado al SDK: `dotnet workload install maui` y actualización si aplica.
- El target Windows es condicional y solo compila/ejecuta en host Windows.
- Funcionalidades FFmpeg dependen de `FFMPEG_PATH` o PATH del sistema.
- Registro/licencia de Syncfusion se hace en extensión Windows; no exponer claves en logs o respuestas.

## Mapa de Documentación (Enlazar, No Duplicar)
- Visión general y alcance: `README.md`
- Arquitectura por capas: `Docs/Arquitectura.md`
- Arquitectura runtime y reglas de composición: `Docs/Arquitectura.Runtime.md`
- Setup y prerequisitos: `Docs/guia.md`
- Concepto y casos de uso: `Docs/concepto.md`

# Arquitectura Runtime de FileForge

## Capas
- `FileForge.Core`: contratos, tipos canónicos, metadata de capacidades, resultados y registro de settings.
- `FileForge.infrastructure`: procesos y servicios universales.
- `FileForge.Infrastructure.Windows`: backends `WindowsExtended` y su registro DI.
- `FileForge`: app MAUI, UI y composición.

## Reglas
- La selección de proceso se resuelve por `Capability + Execution + plataforma`.
- La app no contiene implementaciones de backend Windows.
- `ConversionResult` usa `OutputPaths` como contrato canónico y `PrimaryOutputPath` como conveniencia.
- Los settings se resuelven por `IConversionSettingsRegistry`, no por activación implícita.
- `ProcessKey` y `Capability` son la fuente de verdad para matching; no se usan comparaciones manuales por proceso.

## Perfiles
- `Universal`: procesos cross-platform registrados desde `FileForge.infrastructure`.
- `WindowsExtended`: procesos Windows-only registrados desde `FileForge.Infrastructure.Windows`.

## Composición
- La app registra `AddFileForgeCoreConversions()`.
- En Windows, la app añade `AddFileForgeWindowsExtensions()`.
- El catálogo expone capacidades deduplicadas y el selector decide el backend concreto.

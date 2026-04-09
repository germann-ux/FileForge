---
description: "Usar cuando se implementen o modifiquen procesos de conversion core, selector/orquestador de conversion y registro DI en infraestructura multiplataforma."
name: "Conversiones Core"
applyTo:
  - "FileForge.infrastructure/Process/CrossPlatform/**/*.cs"
  - "FileForge.infrastructure/Conversions/**/*.cs"
---
# Guía de Conversiones Core

## Arquitectura y límites
- Mantén la coordinación en `IConversionOrchestrator`; no mover lógica de negocio a UI.
- Selecciona procesos por `Capability`, `ProcessKey` y descriptor de ejecución/plataforma.
- Evita comparaciones manuales por tipo concreto de proceso.

## Registro y composición
- Registra capacidades core en `AddFileForgeCoreConversions()` de infraestructura.
- Si agregas un proceso, registra también su descriptor de settings correspondiente.
- Conserva la separación entre perfil universal y perfil Windows extendido.

## Settings
- Resuelve settings con `IConversionSettingsRegistry`.
- Evita activación implícita de settings y cadenas ad-hoc fuera del registro.
- Aplica clamp/validación en el descriptor para mantener invariantes.

## Contratos de resultado
- Usa `ConversionResult.OutputPaths` como contrato canónico.
- Usa `PrimaryOutputPath` solo para acceso rápido al primer output.
- Mantén códigos de error consistentes y mensajes accionables.

## Al agregar una conversión
1. Crear o actualizar DTO de settings en Core.
2. Implementar proceso en CrossPlatform si es universal.
3. Registrar proceso y settings descriptor en DI.
4. Validar selección por capability y agregar/actualizar pruebas.

## Referencias
- `README.md`
- `Docs/Arquitectura.md`
- `Docs/Arquitectura.Runtime.md`

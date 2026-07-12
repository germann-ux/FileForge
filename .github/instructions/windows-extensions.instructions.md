---
description: "Usar cuando se editen extensiones Windows, procesos Windows-only, registro de backends nativos y wiring de servicios bajo compilacion condicional."
name: "Extensiones Windows"
applyTo: "FileForge.Infrastructure.Windows/**/*.cs"
---
# Guía de Extensiones Windows

## Composición
- Registra extensiones en `AddFileForgeWindowsExtensions()`.
- En MAUI, agrega extensiones Windows solo bajo `#if WINDOWS`.
- No introduzcas implementaciones Windows-only en la app fuera de esa frontera.

## Backends y selección
- Declara descriptores de ejecución WindowsExtended para procesos nativos.
- Respeta matching por capability y descriptor; evita bypass del selector.
- Mantén compatibilidad con procesos universales ya registrados en core.

## Dependencias nativas
- Para funciones FFmpeg, valida resolución vía `IFFmpegLocator` y entorno.
- Si tocas Syncfusion/licencias, no imprimir ni exponer claves en logs o mensajes.
- Maneja errores de plataforma como resultados de conversión controlados.

## Calidad y seguridad
- Evita acoplar rutas fijas o suposiciones de instalación local.
- Devuelve errores estándar cuando falte dependencia nativa o soporte de plataforma.
- Agrega pruebas cuando cambie prioridad de selección entre Universal y WindowsExtended.

## Referencias
- `Docs/Arquitectura.Runtime.md`
- `Docs/Arquitectura.md`
- `Docs/guia.md`

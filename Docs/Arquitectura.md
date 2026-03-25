# Arquitectura de FileForge

## Visión general
FileForge se estructura como un sistema de procesamiento modular que separa interfaz, orquestación, núcleo de dominio y servicios de infraestructura. La meta es mantener la lógica de conversión aislada de los contenedores (UI, CLI o servicios) y de las particularidades de cada plataforma, permitiendo extender capacidades sin romper el contrato central.

Principios guía:
- Capas claras y dependencias dirigidas: la UI consume la aplicación, la aplicación depende del núcleo, y la infraestructura implementa contratos del núcleo.
- Selección por capacidades, no por extensiones: cada proceso declara el `ProcessKey` que puede manejar.
- Aislamiento de I/O: toda conversión se ejecuta en un `JobScope` temporal para proteger datos de entrada y salida.
- Configuración jerárquica y validada: valores por defecto, stubs en disco, overrides en tiempo de ejecución y clamp final.
- Errores estandarizados para favorecer la integración en pipelines automatizados.

## Capas y responsabilidades
- **Capa de presentación (UI MAUI Blazor)**: ofrece la experiencia de carga y conversión; inyecta el orquestador y delega todo el trabajo de archivos.
- **Capa de aplicación**: expone `IConversionOrchestrator`, responsable de coordinar detección de formato, selección de proceso y gestión del ciclo de vida del trabajo.
- **FileForge Core (dominio)**: define contratos (`IConversionProcess`, `IFileStore`, `IFormatProbe`, `ISettingsFactory`, `IJobScope`) y modelos (`ConversionRequest`, `ConversionResult`, `ErrorCodes`). No contiene dependencias de infraestructura.
- **Infraestructura**: implementa los contratos de Core (p. ej. `FormatProbe`, `FileStore`, `RuntimePlatformDetector`, `FfmpegLocator`) y las clases concretas de procesos de conversión. Se registra mediante extensiones de DI.

## Flujo de procesamiento
1. La UI invoca al orquestador con un `ConversionRequest`.
2. El orquestador solicita a `FormatProbe` el formato real del archivo (magic numbers como fuente de verdad).
3. Selecciona el proceso que declara compatibilidad con la combinación origen->destino solicitada.
4. Pide a `FileStore` un `JobScope`, que clona el input en una carpeta temporal aislada y define rutas de salida seguras.
5. Ejecuta el proceso de conversión dentro del scope. Si la operación produce un archivo, el scope lo mueve a la ubicación final siguiendo políticas de renombrado y sobreescritura configuradas.
6. Devuelve un `ConversionResult` con ruta final y códigos de error coherentes en caso de fallos.

## Componentes clave
- **ConversionOrchestrator**: núcleo de coordinación; asegura que ningún proceso opere fuera de un ámbito controlado y maneja excepciones para devolver resultados consistentes.
- **FormatProbe**: detección de formato por magic numbers para evitar suposiciones basadas en extensión. Tabla actual: PDF (`%PDF`), JPG (`FF D8 FF`), PNG (`89 50 4E 47 0D 0A 1A 0A`), WebP (`RIFF....WEBP`), FLAC (`fLaC`), WAV (`RIFF....WAVE`), MP3 (`ID3` o `0xFFEx`), MP4/MOV (`ftyp`), DOCX (`PK`).
- **FileStore / JobScope**: creación de carpetas temporales en `%TEMP%/FileForge/work/{jobId}/`, salida consolidada en `%DOCUMENTS%/FileForge/`, limpieza automática al finalizar el scope.
- **Sistema de configuración**: `ISettingsFactory` aplica la cadena Defaults -> Stub JSON -> Overrides -> Clamp, devolviendo configuraciones tipadas para cada `ProcessKey` y plataforma.
- **Detección de plataforma**: `RuntimePlatformDetector` mapea compilación condicional a `PlatformId` para decidir motores y configuraciones específicas.
- **Localizador de herramientas externas**: `FfmpegLocator` prioriza variable `FFMPEG_PATH`, PATH del sistema y binarios embebidos, asegurando que procesos que dependan de FFmpeg encuentren el ejecutable.

## Capacidades de conversión vigentes
Procesos implementados (imagenes):
- `image/png -> image/jpeg`
- `image/jpeg -> image/png`
- `image/png -> image/webp`
- `image/jpeg -> image/webp`
- `image/webp -> image/png`
- `image/webp -> image/jpeg`

Motores empleados:
- En todas las plataformas: ImageSharp para operaciones comunes de imagen.
- Solo en Windows: Magick.NET para formatos avanzados y mejor calidad; FFmpeg y Syncfusion están listos para audio/video y DOCX<->PDF, pero las conversiones correspondientes aún no están habilitadas en el código actual.

## Diagramación de dependencias
```text
UI (Blazor) --> IConversionOrchestrator --> [IFormatProbe, IFileStore, IConversionProcess*]
                                     IConversionProcess* --> SettingsFactory, PlatformDetector, motores de imagen/audio externos
```

## Extensibilidad
- **Nuevos procesos**: agregar DTO de settings en Core, implementar `IConversionProcess<TSettings>` en infraestructura, registrar en DI y exponer la capacidad en la UI o servicio que lo consuma.
- **Nuevas plataformas**: ampliar `PlatformId`, actualizar `RuntimePlatformDetector` y ajustar procesos que dependan de motores específicos.
- **Nuevas herramientas externas**: encapsular localización en servicios similares a `FfmpegLocator` para mantener el desacoplamiento.

## Estado actual y consideraciones
- El diseño ya soporta imágenes multi-plataforma con configuración controlada, gestión de temporales y detección robusta de formatos.
- Audio, video y documentos están contemplados en la infraestructura (detección y localización de herramientas) pero carecen de procesos de conversión implementados; cualquier integración debe considerar esta brecha.

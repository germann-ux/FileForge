# Guía de instalación y puesta en marcha

## 1. Requisitos
- .NET SDK 8.0 con workload de .NET MAUI instalado.
- IDE compatible (Visual Studio 2022 17.8+ con soporte MAUI) o CLI .NET 8.
- Windows, macOS, Android o iOS para ejecutar los targets correspondientes.
- FFmpeg accesible vía `FFMPEG_PATH` o en el PATH del sistema (requerido para futuras conversiones de audio/video).
- Licencia de Syncfusion si se van a habilitar conversiones DOCX↔PDF en Windows.

## 2. Pasos generales de instalación
1) Clona el repositorio de FileForge en tu entorno de trabajo.  
2) Asegura que el workload de MAUI esté instalado en la misma versión del SDK que usarás.  
3) Restaura las dependencias de la solución FileForge.sln.  
4) Verifica que FFmpeg sea localizable (variable `FFMPEG_PATH` o binario en PATH) antes de habilitar tareas multimedia.  
5) Compila la solución; confirma que los proyectos `FileForge`, `FileForge.Core`, `FileForge.infrastructure` y `PruebasFileForge` se restauran sin errores.  
6) Ejecuta el proyecto `FileForge` en la plataforma objetivo; usa el perfil/plataforma adecuado (Android, iOS, macOS o Windows).  
7) (Opcional) Ejecuta el proyecto de pruebas `PruebasFileForge` para validar las capacidades actuales de conversión de imágenes.  

> Estado actual: las capacidades incluidas en el código se centran en conversiones de imágenes (PNG, JPG, WebP). Audio, video y documentos requieren procesos adicionales aún no implementados.

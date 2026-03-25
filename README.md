<div align="center">

# 🔥 FileForge ⚒️

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![MAUI](https://img.shields.io/badge/MAUI-Blazor_Hybrid-68217A?style=for-the-badge&logo=.net&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![Platforms](https://img.shields.io/badge/Platforms-Android_|_iOS_|_Windows_|_macOS-green?style=for-the-badge)](/)


**🔨 Motor universal de conversión de archivos**

</div>

---

## 📖 Descripción

FileForge es un motor de conversión de archivos multi-plataforma diseñado como un motor robusto y embebible. Toma un archivo de entrada, detecta su formato, selecciona el proceso de conversión correcto, aplica ajustes inteligentes por plataforma, ejecuta la conversión en un entorno aislado y devuelve un resultado limpio y controlado.

---

## ✨ Características Principales

- **Arquitectura por capacidades** — Los procesos se definen por `ProcessKey` (ej. `image/png->image/jpeg`), no por hacks
- **Orquestación inteligente** — El orquestador selecciona automáticamente el proceso correcto para cada conversión
- **Ejecución aislada** — Cada conversión corre en un `JobScope` seguro con carpetas temporales
- **Motores desacoplados** — Herramientas externas como FFmpeg pueden usarse sin acoplamiento
- **Soporte multi-plataforma** — Android, iOS, Windows y macOS desde un solo codebase
- **Errores estandarizados** — Códigos de error consistentes para formatos no soportados, archivos corruptos, permisos, etc.
- **Configuración flexible** — Ajustes validables y versionables (calidad JPEG, resize, metadata, etc.)

---

## 🏗️ Arquitectura

```
┌─────────────────────────────────────────────────────────────┐
│                    FileForge.sln                            │
├─────────────────────────────────────────────────────────────┤
│  FileForge           │ App MAUI Blazor (Capa UI)            │
│  FileForge.Core      │ Interfaces, Modelos y DTOs           │
│  FileForge.infrastructure │ Servicios y Procesos            │
│  PruebasFileForge    │ Tests xUnit                          │
└─────────────────────────────────────────────────────────────┘
```

### Componentes Principales

| Componente | Responsabilidad |
|------------|-----------------|
| `IConversionOrchestrator` | Coordina el flujo completo de conversión |
| `IConversionProcess` | Define una capacidad de conversión |
| `IFileStore` / `IJobScope` | Gestiona carpetas temporales aisladas |
| `IFormatProbe` | Detecta formatos por magic numbers |
| `ISettingsFactory` | Maneja configuración jerárquica |

---

## 🔄 Cómo Funciona

```
Archivo de Entrada
    │
    ▼
┌──────────────────┐
│   FormatProbe    │ ──► Detecta formato real (magic numbers)
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│   Orchestrator   │ ──► Selecciona proceso compatible
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│    JobScope      │ ──► Crea carpeta de trabajo aislada
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│ ConversionProcess│ ──► Ejecuta conversión con ajustes
└────────┬─────────┘
         │
         ▼
   Archivo de Salida
```

---

## 📦 Conversiones Soportadas

### Imágenes
| Origen | Destino |
|--------|---------|
| PNG | JPG, WebP |
| JPG | PNG, WebP |
| WebP | PNG, JPG |

### Próximamente
- Conversiones de audio (MP3, WAV, FLAC)
- Conversiones de video (MP4, MOV)
- Conversiones de documentos (DOCX, PDF)

---

## 🖥️ Soporte por Plataforma

| Plataforma | Motor de Imágenes | Funcionalidades Extra |
|------------|-------------------|----------------------|
| **Android** | ImageSharp | — |
| **iOS** | ImageSharp | — |
| **macOS** | ImageSharp | — |
| **Windows** | Magick.NET + ImageSharp | FFmpeg, Syncfusion (DOCX/PDF), HEIC/PSD/RAW/SVG |

---

## ⚙️ Sistema de Configuración

Los ajustes siguen una cadena de prioridad:

```
1. Defaults (código) → 2. Stub JSON (archivo) → 3. Overrides (runtime) → 4. Clamp (validación)
```

Ejemplos de ajustes:
- Calidad JPEG (1-100)
- Resize máximo en píxeles
- Eliminar metadata
- Color de fondo para composición alpha
- Nivel de compresión

---

## 🚀 Inicio Rápido

### Requisitos
- .NET 8 SDK
- Visual Studio 2022 con workload de MAUI

### Compilar y Ejecutar
```bash
# Clonar el repositorio
git clone https://github.com/tu-usuario/FileForge.git

# Navegar al proyecto
cd FileForge

# Restaurar dependencias
dotnet restore

# Compilar la solución
dotnet build

# Ejecutar en Windows
dotnet run --project FileForge
```

---

## 🧪 Tests

```bash
# Ejecutar pruebas unitarias
dotnet test PruebasFileForge/PruebasFileForge.csproj
```

---

## 📁 Estructura del Proyecto

```
FileForge/
├── FileForge/                    # App MAUI Blazor
│   ├── Components/Pages/         # Páginas Razor
│   ├── Resources/                # Assets y herramientas
│   ├── Services/                 # Servicios propios de la app MAUI
│   └── Platforms/                # Código específico por plataforma
├── FileForge.Core/               # Capa de dominio
│   ├── Core/Interfaces/          # Contratos
│   ├── Core/Models/              # DTOs y records
│   └── Core/Settings/            # DTOs de configuración
├── FileForge.infrastructure/     # Capa de implementación
│   ├── Conversions/              # Orquestador y DI
│   ├── Infrastructure/Services/  # FileStore, FormatProbe, etc.
│   └── Process/CrossPlatform/    # Procesos de conversión
└── PruebasFileForge/             # Tests
    └── Tests/                    # Clases de prueba xUnit
```

---

## 🔌 Extender FileForge

### Agregar un Nuevo Proceso de Conversión

1. Crear un DTO de settings en `FileForge.Core/Core/Settings/`
2. Implementar `IConversionProcess<TSettings>` en `FileForge.infrastructure/Process/`
3. Registrar el proceso en `ServiceCollectionExtensions.cs`
4. La UI descubrirá la nueva capacidad automáticamente desde el catálogo si el formato origen coincide

---

## 🎯 Filosofía

FileForge no convierte archivos "porque sí" — **los forja con criterio**.

Hoy es el núcleo de un convertidor. Mañana puede ser un motor multi-plataforma embebible en apps, CLIs o servicios.

---

## 📄 Licencia

MIT License — Ver [LICENSE](LICENSE) para más detalles.

---

## 🤝 Contribuir

¡Las contribuciones son bienvenidas!

---

<p align="center">
  <b>Construido con ❤️ usando .NET 8 MAUI Blazor</b>
</p>

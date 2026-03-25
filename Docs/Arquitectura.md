# FileForge - Documentación de Arquitectura

## Resumen Ejecutivo

**FileForge** es una aplicación multi-plataforma de conversión de archivos construida con **.NET 8 MAUI Blazor Hybrid**. Soporta **Android, iOS, macOS y Windows** con una arquitectura limpia basada en capas que separa las responsabilidades entre interfaces, lógica de negocio e implementación.

---

## Estructura de la Solución

```mermaid
graph TB
    subgraph Solution["FileForge.sln"]
        FF[FileForge<br/>MAUI Blazor App]
        Core[FileForge.Core<br/>Interfaces y Modelos]
        Infra[FileForge.infrastructure<br/>Servicios e Implementación]
        Tests[PruebasFileForge<br/>Tests xUnit]
    end
    
    FF --> Core
    FF --> Infra
    Infra --> Core
    Tests --> FF
```

| Proyecto | Tipo | Descripción |
|----------|------|-------------|
| **FileForge** | MAUI Blazor App | UI Blazor Hybrid con páginas Razor |
| **FileForge.Core** | Class Library (.NET 8) | Interfaces, modelos y DTOs de configuración |
| **FileForge.infrastructure** | Class Library (.NET 8) | Implementaciones de servicios y procesos de conversión |
| **PruebasFileForge** | xUnit Test Project | Pruebas unitarias e integración |

---

## Dependencias y Paquetes

### FileForge (Aplicación Principal)

| Paquete | Versión | Uso |
|---------|---------|-----|
| `Microsoft.Maui.Controls` | MauiVersion | Core de MAUI |
| `CommunityToolkit.Maui` | 8.0.1 | Extensiones y herramientas MAUI |
| `SixLabors.ImageSharp` | 3.* | Procesamiento de imágenes cross-platform |
| `SixLabors.ImageSharp.Drawing` | 2.1.7 | Dibujo sobre imágenes |
| `Magick.NET-Q8-AnyCPU` | 14.9.1 | (Solo Windows) Formatos avanzados |
| `FFMpegCore` | 5.2.0 | (Solo Windows) Audio/Video |
| `PdfiumViewer.Core` | 1.0.4 | (Solo Windows) PDF rendering |
| `Syncfusion.DocIO.Net.Core` | 30.2.7 | (Solo Windows) DOCX ⇄ PDF |
| `Syncfusion.Pdf.Net.Core` | 30.2.7 | (Solo Windows) PDFs |

### FileForge.infrastructure

| Paquete | Uso |
|---------|-----|
| `SixLabors.ImageSharp` | Motor de procesamiento de imágenes |
| `Microsoft.Extensions.DependencyInjection.Abstractions` | DI abstractions |
| `CommunityToolkit.Maui` | Acceso a FilePicker/FileSaver |

---

## Arquitectura de Capas

```mermaid
flowchart TD
    subgraph Presentation["Capa de Presentación"]
        UI["Blazor Components<br/>(Pages, Layout)"]
    end
    
    subgraph Application["Capa de Aplicación"]
        Orch["ConversionOrchestrator"]
        Settings["SettingsFactory"]
    end
    
    subgraph Domain["Capa de Dominio (Core)"]
        IOrch["IConversionOrchestrator"]
        IProc["IConversionProcess"]
        IFile["IFileStore"]
        IProbe["IFormatProbe"]
        Models["ConversionRequest<br/>ConversionResult"]
    end
    
    subgraph Infrastructure["Capa de Infraestructura"]
        FileStore["FileStore"]
        FormatProbe["FormatProbe"]
        Processes["Conversion Processes<br/>(PngToJpg, JpgToPng, etc.)"]
        Catalog["ConversionCapabilityCatalog"]
    end

    subgraph App["App MAUI"]
        FileDialog["FileDialogService"]
    end
    
    UI --> Orch
    Orch --> IProc
    Orch --> IFile
    Orch --> IProbe
    Orch -.-> Models
    
    FileStore -.-> IFile
    FormatProbe -.-> IProbe
    Processes -.-> IProc
    Catalog -.-> IProc
```

---

## FileForge.Core - Núcleo del Dominio

### Interfaces Principales

#### [IConversionOrchestrator](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Interfaces/IConversionOrchestrator.cs)

Orquestador central que coordina las conversiones.

```csharp
public interface IConversionOrchestrator
{
    Task<ConversionResult> RunAsync(
        ConversionRequest request,
        CancellationToken cancellationToken = default
    );
}
```

#### [IConversionProcess](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Interfaces/IConversionProcess.cs)

Contrato que define un proceso de conversión.

```csharp
public interface IConversionProcess
{
    string ProcessKey { get; }
    bool CanHandle(string sourceFormat, string targetFormat);
    Task<ConversionResult> ConvertAsync(ConversionRequest request, CancellationToken ct = default);
}
```

#### [IConversionProcess\<TSettings\>](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Interfaces/IGenericConversionProcess.cs)

Extensión genérica con soporte para configuraciones tipadas.

```csharp
public interface IConversionProcess<TSettings> : IConversionProcess
{
    TSettings GetDefaults(PlatformId platform);
    void Validate(TSettings settings, PlatformId platform);
}
```

#### [IFileStore](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Interfaces/IFileStore.cs)

Abstracción de I/O para aislar carpetas de trabajo.

```csharp
public interface IFileStore
{
    Task<IJobScope> CreateJobScopeAsync(
        string InputPath,
        string TargetFormat,
        CancellationToken cancellationToken = default
    );
}
```

#### [IJobScope](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Interfaces/IJobScope.cs)

Ámbito de trabajo temporal para una conversión.

```csharp
public interface IJobScope : IAsyncDisposable, IDisposable
{
    string WorkDir { get; }                   // Carpeta temporal aislada
    string InputPath { get; }                 // Copia del input dentro de WorkDir
    string SuggestOutputPath(string extensionOrName); // Sugerir ruta para salida
    string FinalizeOutput(string producedPath);       // Mover a carpeta destino final
}
```

#### [IFormatProbe](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Interfaces/IFormatProbe.cs)

Detector de formatos de archivo basado en magic numbers.

```csharp
public interface IFormatProbe
{
    string DetectFormat(string filePath);
}
```

#### [ISettings](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Interfaces/ISettings.cs)

Configuración global de conversión.

```csharp
public interface ISettings
{
    byte JpegQuality { get; }      // 1..100
    int Mp3BitrateKbps { get; }   // 96..320
    int Mp4Crf { get; }           // 18..28
    bool OverwriteExisting { get; }
}
```

---

### Modelos

#### [ConversionRequest](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Models/ConversionRequest.cs)

```csharp
public sealed record ConversionRequest(
    string InputPath,
    string? TargetFormat = null,
    IReadOnlyDictionary<string, string>? Overrides = null
);
```

| Propiedad | Descripción |
|-----------|-------------|
| `InputPath` | Ruta absoluta del archivo de entrada |
| `TargetFormat` | Formato de salida (ej. "jpg", "png", "webp") |
| `Overrides` | Diccionario para sobrescribir configuraciones específicas |

#### [ConversionResult](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Models/ConversionResult.cs)

```csharp
public sealed record ConversionResult(
    bool Success,
    string? OutputPath,
    string? ErrorCode = null,
    string? Message = null
);
```

#### [ErrorCodes](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Models/ErrorCodes.cs)

```csharp
public static class ErrorCodes
{
    public const string UnsupportedFormat = "UnsupportedFormat";
    public const string CorruptFile = "CorruptFile";
    public const string AdapterFailure = "AdapterFailure";
    public const string OutOfSpace = "OutOfSpace";
    public const string PermissionDenied = "PermissionDenied";
    public const string Unknown = "Unknown";
    public const string UnsupportedPlatform = "UnsupportedPlatform";
}
```

---

### Sistema de Configuración (Settings)

#### [ISettingsFactory](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Settings/ISettingsFactory.cs)

```csharp
public enum PlatformId { Android, iOS, MacOS, Windows, Linux, Unknown }

public interface ISettingsFactory
{
    TSettings GetFor<TSettings>(
        string processKey,
        PlatformId platform,
        IReadOnlyDictionary<string, string>? overrides = null
    );
    void Save<TSettings>(string processKey, TSettings settings);
    void Reset(string processKey);
}
```

#### Flujo de Prioridad de Settings

```mermaid
flowchart LR
    A["1. Defaults<br/>(código)"] --> B["2. Stub JSON<br/>(archivo)"]
    B --> C["3. Overrides<br/>(runtime)"]
    C --> D["4. Clamp<br/>(validación)"]
    D --> E["Settings Final"]
```

---

### DTOs de Configuración de Imágenes

| DTO | ProcessKey | Propiedades Principales |
|-----|------------|------------------------|
| [PngToJpgSettingsDTO](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Settings/ImagesProcess/PngToJpgSettingsDTO.cs) | `image/png->image/jpeg` | Quality, BackgroundColorHex, ResizeMaxPx, StripMetadata, Subsampling |
| [JpgToPngSettingsDTO](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Settings/ImagesProcess/JpgToPngSettingsDTO.cs) | `image/jpeg->image/png` | CompressionLevel, ResizeMaxPx, StripMetadata, ReducePalette |
| [JpgToWebPSettingsDTO](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Settings/ImagesProcess/JpgToWebPSettingsDTO.cs) | `image/jpeg->image/webp` | Quality, Lossless, ResizeMaxPx, StripMetadata, Method |
| [WebPToJpgSettingsDTO](file:///c:/Users/unesp/source/repos/FileForge/FileForge.Core/Core/Settings/ImagesProcess/WebPToJpgSettingsDTO.cs) | `image/webp->image/jpeg` | Quality, BackgroundColorHex, ResizeMaxPx, StripMetadata, Subsampling |

---

## FileForge.infrastructure - Implementación

### Servicios de Infraestructura

#### [ConversionOrchestrator](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Conversions/ConversionOrchestrator.cs)

Implementación del orquestador que:
1. Detecta el formato real del archivo (magic numbers)
2. Selecciona el proceso compatible
3. Aísla el trabajo en un scope temporal
4. Ejecuta la conversión
5. Mueve el resultado a la carpeta de salida

```mermaid
sequenceDiagram
    participant UI as Blazor UI
    participant Orch as ConversionOrchestrator
    participant Probe as FormatProbe
    participant Store as FileStore
    participant Proc as ConversionProcess
    
    UI->>Orch: RunAsync(request)
    Orch->>Probe: DetectFormat(inputPath)
    Probe-->>Orch: "png"
    Orch->>Store: CreateJobScopeAsync(input, target)
    Store-->>Orch: IJobScope
    Orch->>Proc: ConvertAsync(scopedRequest)
    Proc-->>Orch: ConversionResult
    Orch->>Store: FinalizeOutput(outputPath)
    Orch-->>UI: ConversionResult (finalPath)
```

#### [FileStore](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Infrastructure/Services/FileStore.cs)

- Crea carpetas temporales aisladas en `%TEMP%/FileForge/work/`
- Salida final en `%DOCUMENTS%/FileForge/`
- Limpieza automática via `IAsyncDisposable`

#### [FormatProbe](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Infrastructure/Services/FormatProbe.cs)

Detecta formatos por **magic numbers**:

| Formato | Magic Bytes |
|---------|-------------|
| PDF | `%PDF` |
| JPG | `FF D8 FF` |
| PNG | `89 50 4E 47 0D 0A 1A 0A` |
| WebP | `RIFF....WEBP` |
| FLAC | `fLaC` |
| WAV | `RIFF....WAVE` |
| MP3 | `ID3` o `0xFFEx` |
| MP4/MOV | `ftyp` |
| DOCX | `PK` (ZIP) |

#### [RuntimePlatformDetector](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Infrastructure/Services/RuntimePlatformDetector.cs)

Detecta la plataforma actual usando directivas de compilación condicional:
- `#if ANDROID` → `PlatformId.Android`
- `#if IOS` → `PlatformId.iOS`
- `#if MACCATALYST` → `PlatformId.MacOS`
- `#if WINDOWS` → `PlatformId.Windows`

#### [FfmpegLocator](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Infrastructure/Services/FfmpegLocator.cs)

Busca FFmpeg en este orden:
1. Variable de entorno `FFMPEG_PATH`
2. PATH del sistema
3. `Resources/Tools/{rid}/ffmpeg.exe`
4. Nombre genérico (fallback)

---

### Procesos de Conversión

Todos los procesos implementan `IConversionProcess<TSettings>` y usan:
- **ImageSharp** para plataformas cross-platform (Android, iOS, macOS)
- **Magick.NET** para Windows (mayor calidad y formatos avanzados)

#### Matriz de Conversiones Implementadas

```mermaid
graph LR
    subgraph Images["Procesos de Imágenes"]
        PNG --> JPG
        JPG --> PNG
        PNG --> WebP
        JPG --> WebP
        WebP --> PNG
        WebP --> JPG
    end
```

| Proceso | Archivo | Características |
|---------|---------|-----------------|
| [PngToJpgProcess](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Process/CrossPlatform/PngToJpgProcess.cs) | `PngToJpgProcess.cs` | Composite de alpha sobre color de fondo, calidad configurable |
| [JpgToPngProcess](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Process/CrossPlatform/JpgToPngProcess.cs) | `JpgToPngProcess.cs` | Nivel de compresión, reducción de paleta |
| [JpgToWebP](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Process/CrossPlatform/JpgToWebP.cs) | `JpgToWebP.cs` | Modo lossless/lossy, método de encoding (0-6) |
| [PngToWebP](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Process/CrossPlatform/PngToWebP.cs) | `PngToWebP.cs` | Similar a JpgToWebP |
| [WebPToJpg](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Process/CrossPlatform/WebPToJpg.cs) | `WebPToJpg.cs` | Composite de transparencia, subsampling JPEG |
| [WebPToPng](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Process/CrossPlatform/WebPToPng.cs) | `WebPToPng.cs` | Preservar/quitar canal alpha |

#### Características Comunes de los Procesos

- **Resize configurable**: `ResizeMaxPx` (lado más largo)
- **Strip metadata**: Eliminar EXIF/ICC/XMP
- **Unique output paths**: Renombrado automático si existe
- **Cancellation support**: Soporte completo para `CancellationToken`

---

### Registro de Dependencias

#### [ServiceCollectionExtensions](file:///c:/Users/unesp/source/repos/FileForge/FileForge.infrastructure/Conversions/ServiceCollectionExtensions.cs)

```csharp
public static IServiceCollection AddFileForgeConversion(this IServiceCollection services)
{
    // Fabrica de settings
    services.AddSingleton<ISettingsFactory, SettingsFactory>();

    // Detector de plataforma
    services.AddSingleton<IPlatformDetector, RuntimePlatformDetector>();

    // Procesos de conversión disponibles
    services.AddSingleton<IConversionProcess, PngToJpgProcess>();
    services.AddSingleton<IConversionProcess, JpgToPngProcess>();
    services.AddSingleton<IConversionProcess, PngToWebP>();
    services.AddSingleton<IConversionProcess, JpgToWebP>();
    services.AddSingleton<IConversionProcess, WebPToPng>();
    services.AddSingleton<IConversionProcess, WebPToJpg>();
    services.AddSingleton<IConversionCapabilityCatalog, ConversionCapabilityCatalog>();

    // Orquestador general de conversiones
    services.AddSingleton<IConversionOrchestrator, ConversionOrchestrator>();
    return services;
}
```

---

## FileForge - Aplicación MAUI Blazor

### Punto de Entrada

#### [MauiProgram.cs](file:///c:/Users/unesp/source/repos/FileForge/FileForge/MauiProgram.cs)

Configura:
1. MAUI controls y fonts
2. CommunityToolkit.Maui para FilePicker/FileSaver
3. Servicios de infraestructura (ISettings, IFileStore, IFormatProbe, IFFmpegLocator)
4. Orquestador de conversiones via `AddFileForgeConversion()`
5. Licencia Syncfusion (solo Windows)

### Estructura de Componentes

```
FileForge/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   ├── MainLayout.razor.css
│   │   ├── NavMenu.razor
│   │   └── NavMenu.razor.css
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── UploadAndConvert.razor    ← Página principal de conversión
│   │   ├── Counter.razor
│   │   └── Weather.razor
│   ├── Routes.razor
│   └── _Imports.razor
├── wwwroot/
│   └── (assets estáticos)
├── Resources/
└── Platforms/
    └── (código específico por plataforma)
```

### Página de Conversión

#### [UploadAndConvert.razor](file:///c:/Users/unesp/source/repos/FileForge/FileForge/Components/Pages/UploadAndConvert.razor)

```razor
@page "/upload"
@inject IConversionOrchestrator Orchestrator
@inject IFileDialogService FileDlg

<!-- UI para seleccionar archivo, formato destino y convertir -->
```

**Flujo de Usuario:**
1. **Seleccionar archivo** → `FileDlg.PickToTempAsync()`
2. **Elegir formato destino** según las capacidades reales del archivo origen
3. **Convertir** → `Orchestrator.RunAsync(request)`
4. **Guardar como...** → `FileDlg.SaveAsAsync()`

---

## PruebasFileForge - Tests

### Framework de Testing

- **xUnit** 2.5.3
- **Coverlet** para cobertura de código
- **SixLabors.ImageSharp** para crear imágenes de prueba

### Tests Implementados

| Test | Archivo | Descripción |
|------|---------|-------------|
| `Convert_RespetaStub_Background_Resize_Strip` | [PngToJpgProcess_IntegrationTests.cs](file:///c:/Users/unesp/source/repos/FileForge/PruebasFileForge/Tests/PngToJpgProcess_IntegrationTests.cs) | Verifica que se respeten los settings de stub, resize y strip metadata |
| `Overrides_PisanStub_Y_Clamp` | [OverridesPriorityTests.cs](file:///c:/Users/unesp/source/repos/FileForge/PruebasFileForge/Tests/OverridesPriorityTests.cs) | Verifica que overrides sobrescriban el stub y que Clamp() se aplique |
| `GetTargetFormats_ForKnownSource_ReturnsExpectedTargets` | [ConversionCapabilityCatalogTests.cs](file:///c:/Users/unesp/source/repos/FileForge/PruebasFileForge/Tests/ConversionCapabilityCatalogTests.cs) | Verifica que el catálogo derive formatos destino desde los procesos registrados |

---

## Diagrama de Arquitectura Completo

```mermaid
flowchart TB
    subgraph UI["UI Layer - MAUI Blazor"]
        UploadPage["UploadAndConvert.razor"]
        NavMenu["NavMenu.razor"]
    end
    
    subgraph DI["Dependency Injection"]
        Services["IServiceCollection"]
    end
    
    subgraph Core["FileForge.Core"]
        subgraph Interfaces["Interfaces"]
            IOrch["IConversionOrchestrator"]
            IProc["IConversionProcess"]
            IFile["IFileStore"]
            IProbe["IFormatProbe"]
            IPlatform["IPlatformDetector"]
            ISett["ISettings"]
        end
        
        subgraph Models["Models"]
            Request["ConversionRequest"]
            Result["ConversionResult"]
            Errors["ErrorCodes"]
        end
        
        subgraph Settings["Settings DTOs"]
            PngJpg["PngToJpgSettingsDTO"]
            JpgPng["JpgToPngSettingsDTO"]
            JpgWebP["JpgToWebPSettingsDTO"]
            Others["...otros DTOs"]
        end
        
        subgraph Caps["Capabilities"]
            Catalog["IConversionCapabilityCatalog"]
            Cap["ConversionCapability"]
        end
    end
    
    subgraph Infra["FileForge.infrastructure"]
        subgraph Orchestration["Conversions"]
            Orch["ConversionOrchestrator"]
            DIExt["ServiceCollectionExtensions"]
        end
        
        subgraph Services["Infrastructure/Services"]
            FileStore["FileStore"]
            FormatProbe["FormatProbe"]
            FFmpeg["FfmpegLocator"]
            Platform["RuntimePlatformDetector"]
            JsonSett["JsonSettings"]
            FileDialog["FileDialogService"]
        end
        
        subgraph Processes["Process/CrossPlatform"]
            P1["PngToJpgProcess"]
            P2["JpgToPngProcess"]
            P3["JpgToWebP"]
            P4["PngToWebP"]
            P5["WebPToJpg"]
            P6["WebPToPng"]
        end
    end
    
    UploadPage --> IOrch
    UploadPage --> FileDialog
    
    Orch --> IProc
    Orch --> IFile
    Orch --> IProbe
    
    P1 -.-> IProc
    P2 -.-> IProc
    P3 -.-> IProc
    P4 -.-> IProc
    P5 -.-> IProc
    P6 -.-> IProc
    
    FileStore -.-> IFile
    FormatProbe -.-> IProbe
    Platform -.-> IPlatform
    JsonSett -.-> ISett
```

---

## Plataformas Soportadas

| Plataforma | Motor de Imágenes | Funcionalidades Exclusivas |
|------------|-------------------|---------------------------|
| **Android** | ImageSharp | - |
| **iOS** | ImageSharp | - |
| **macOS** | ImageSharp | - |
| **Windows** | Magick.NET + ImageSharp | FFmpeg, Syncfusion (DOCX/PDF), formatos avanzados (HEIC/PSD/RAW/SVG) |

---

## Extensibilidad

### Agregar un Nuevo Proceso de Conversión

1. **Crear DTO de Settings** en `FileForge.Core/Core/Settings/`
2. **Implementar proceso** en `FileForge.infrastructure/Process/CrossPlatform/`
   - Implementar `IConversionProcess<TSettings>`
   - Definir `ProcessKey` (ej. `"image/bmp->image/png"`)
   - Implementar `CanHandle()` y `ConvertAsync()`
3. **Registrar en DI** en `ServiceCollectionExtensions.cs`
4. La UI descubrirá la nueva capacidad automáticamente desde el catálogo si el formato origen coincide

### Agregar Soporte para Nueva Plataforma

1. Agregar enum value en `PlatformId`
2. Actualizar `RuntimePlatformDetector`
3. Agregar condicionales `#if` en procesos que lo requieran

---

## Rutas de Archivos del Sistema

| Ubicación | Ruta | Propósito |
|-----------|------|-----------|
| Trabajo temporal | `%TEMP%/FileForge/work/{jobId}/` | Conversiones en progreso |
| Salida por defecto | `%DOCUMENTS%/FileForge/` | Archivos convertidos |
| Configuración | `%APPDATA%/FileForge/settings.json` | Preferencias globales |
| Cache | `FileSystem.CacheDirectory` | Archivos seleccionados |

---

## Conclusión

FileForge implementa una arquitectura limpia y extensible que:

- ✅ Separa claramente las responsabilidades (Core → Infrastructure → UI)
- ✅ Soporta múltiples plataformas con un solo codebase
- ✅ Permite configuración jerárquica (Defaults → Stub → Overrides → Clamp)
- ✅ Aísla operaciones de I/O en scopes temporales
- ✅ Detecta formatos por magic numbers (no solo extensión)
- ✅ Es fácilmente extensible para nuevos formatos

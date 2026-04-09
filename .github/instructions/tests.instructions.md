---
description: "Usar cuando se creen o modifiquen pruebas en xUnit para PruebasFileForge, incluyendo unit tests, integration tests, fixtures y helpers de testing."
name: "Pruebas FileForge"
applyTo: "PruebasFileForge/Tests/**/*.cs"
---
# Guía de Pruebas

## Enfoque
- Prioriza pruebas de comportamiento observable sobre detalles internos de implementación.
- Mantén el patrón Arrange, Act, Assert con secciones claras.
- Cubre casos felices, casos límite y errores esperados para cada conversión.

## Convenciones
- Usa nombres de pruebas descriptivos con formato Escenario_ResultadoEsperado.
- Verifica `Success`, `ErrorCode` y rutas de salida cuando aplique.
- Para resultados de conversión, valida `OutputPaths` y usa `PrimaryOutputPath` solo como conveniencia.
- Evita dependencias de orden global entre pruebas; cada test debe ser aislado.

## I/O y archivos temporales
- Crea artefactos de prueba en carpetas temporales por test y limpia al finalizar.
- No dependas de rutas absolutas del entorno local.
- Si se usan stubs/configs, documenta el objetivo del archivo en el propio test.

## Calidad
- Evita pruebas frágiles por tolerancias demasiado estrictas en imágenes con compresión.
- Añade aserciones útiles de diagnóstico para fallos de formato, tamaño o metadata.
- Al agregar una capacidad nueva, incluye al menos una prueba de integración del flujo completo.

## Referencias
- `README.md`
- `Docs/Arquitectura.md`
- `Docs/Arquitectura.Runtime.md`

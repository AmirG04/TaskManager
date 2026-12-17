---
name: feature
description: Desarrollar una funcionalidad nueva del proyecto paso a paso, enseñando los conceptos necesarios y repartiendo el trabajo con el usuario.
argument-hint: "<nombre o descripción de la funcionalidad>"
---

Funcionalidad: $ARGUMENTS

1. **Contexto**: lee `docs/PROGRESS.md` y solo los archivos afectados.
2. **Plan pequeño**:
   - Qué archivos se crean o modifican y por qué.
   - Qué conceptos nuevos aparecen.
   - Qué queda fuera, para no adelantarse.

   **Espera la aprobación del usuario.**
3. **Conceptos**: explica cada concepto nuevo con los 5 pasos de CLAUDE.md antes de usarlo.
4. **Reparto**: propón qué partes escribe el usuario (las adecuadas a su nivel) y cuáles escribes tú.
5. **Implementación** en pasos pequeños: antes de cada cambio en un archivo, di qué cambias y por qué. Para las partes del usuario, usa `/review-solution`.
6. **Verificación**: ejecuta `dotnet build` y, si aplica, una prueba manual (por ejemplo, con `TaskManager.Api.http`). Informa del resultado real.
7. **Cierre**:
   - Resume lo aprendido.
   - Propón actualizar `docs/PROGRESS.md` (funcionalidad completada, conceptos y decisiones técnicas).
   - Commit solo si el usuario lo pide.

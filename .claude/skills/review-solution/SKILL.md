---
name: review-solution
description: Revisar código que el usuario ha escrito por sí mismo (por ejemplo, una tarea propuesta) y darle feedback educativo.
argument-hint: "[archivo o descripción de lo que implementó]"
---

Revisa la solución del usuario: $ARGUMENTS

1. Identifica qué cambió: usa `git diff` o el archivo indicado. Lee solo lo necesario.
2. Ejecuta `dotnet build` y comunica el resultado tal cual, con los errores si los hay.
3. Da feedback en este orden:
   - **Qué está bien**: sé concreto.
   - **Errores**: qué falla y por qué. Da primero una pista y la solución completa solo si la pide o tras un segundo intento.
   - **Mejoras opcionales**: pocas, adecuadas a su nivel, explicando el porqué.
4. **No corrijas el código tú mismo** salvo que lo pida explícitamente.
5. Si demostró dominar un concepto, propón moverlo a "aprendidos" en `docs/PROGRESS.md`.

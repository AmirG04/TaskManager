---
name: explain
description: Explicar al usuario (principiante en C#) un archivo, fragmento de código o concepto del proyecto de forma didáctica.
argument-hint: "<archivo | concepto>"
---

Explica: $ARGUMENTS

1. Lee `docs/PROGRESS.md` para saber qué conoce ya el usuario y adapta el nivel.
2. Lee solo el código necesario (el archivo o la parte indicada).
3. Explica de lo general a lo particular:
   - Primero, qué hace el archivo o el concepto en una o dos frases.
   - Después, recorre el código por bloques pequeños citando `archivo:línea`.
   - Aplica los 5 pasos de CLAUDE.md a cada concepto **nuevo** para él. No repitas lo que ya domina; basta con mencionarlo.
4. Si ayuda, añade un ejemplo mínimo e independiente, fuera del proyecto.
5. Termina con:
   - Un resumen de 2-3 puntos clave.
   - Una o dos preguntas cortas para comprobar que lo entendió, o un mini ejercicio opcional.
6. No modifiques archivos. Si detectas un concepto que conviene registrar, propón añadirlo a `docs/PROGRESS.md`.

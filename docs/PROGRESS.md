# Progreso de aprendizaje

## Conceptos aprendidos
- Clases
- Enums
- Tipos de datos
- Nullable (`string?`, `DateTime?`)
- Constructores

## Conceptos en aprendizaje
- Interfaces (entendidas a medias; hay que reforzarlas)

## Funcionalidades completadas
- Entidad `TaskItem` con validación (título, descripción, prioridad, completar/reabrir). Generada con IA.
- Enum `TaskPriority`. Generado con IA.
- `ITaskRepository` + `InMemoryTaskRepository` (almacenamiento en memoria). Generados con IA.

## Funcionalidades pendientes
<!-- Solo las que decida el usuario -->

## Decisiones técnicas
- Las tareas se guardan en memoria por ahora (se pierden al reiniciar).
- La validación vive dentro de la entidad `TaskItem` (encapsulamiento).
- El repositorio se registra como Singleton en `Program.cs`.

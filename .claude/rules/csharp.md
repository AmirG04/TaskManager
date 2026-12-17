---
paths:
  - "**/*.cs"
---

# Calidad de código C#

- Sigue las buenas prácticas y convenciones de C# (PascalCase para miembros públicos, `_camelCase` para campos privados, namespaces file-scoped).
- Respeta el estilo existente: validación dentro de las entidades, setters privados y métodos con nombre (`Rename`, `Complete`) en lugar de modificar propiedades desde fuera.
- Aplica SOLID solo cuando aporte algo claro y el usuario pueda entender su utilidad; explícalo cuando lo hagas.
- Usa interfaces solo cuando realmente aporten valor.
- Nada de patrones de diseño avanzados ni abstracciones innecesarias. Ante dos soluciones válidas, elige la más simple y adecuada a su nivel.
- Código legible y organizado; evita la duplicación.
- Verifica con `dotnet build` después de cambiar código.

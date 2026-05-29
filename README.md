# PromptingDemo

Proyecto base para explorar técnicas de prompt engineering con un modelo de IA local mediante Ollama.

## Requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) o superior
- [Ollama](https://ollama.com/download) corriendo en `localhost:11434`
- Un modelo descargado en Ollama (por defecto: `llama3.2:1b`)

## Configuración

Editar `src/PromptingDemo/appsettings.json`:

```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "Model": "llama3.2:1b"
  },
  "Assistant": {
    "Domain": "soporte técnico de software general (Windows, internet, hardware básico, aplicaciones de uso común)"
  }
}
```

- `BaseUrl`: URL donde corre Ollama.
- `Model`: nombre del modelo descargado (`ollama list` para ver los disponibles).
- `Domain`: descripción del dominio del asistente.

## Ejecución

```bash
dotnet run --project src/PromptingDemo
```

Se mostrará un menú con las cuatro técnicas de prompting:

1. Zero-shot
2. Few-shot
3. Chain-of-Thought
4. Role Prompting

Seleccione una opción, escriba una consulta y observe la respuesta del modelo.

## Estructura

```
src/PromptingDemo/
├── Program.cs                  Menú principal
├── appsettings.json            Configuración
├── Configuration/
│   └── AppSettings.cs
└── Techniques/
    ├── IPromptingTechnique.cs
    ├── ZeroShot.cs
    ├── FewShot.cs
    ├── ChainOfThought.cs
    └── RolePrompting.cs
```

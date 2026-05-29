using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using PromptingDemo.Configuration;

namespace PromptingDemo.Techniques;

public class ChainOfThought : IPromptingTechnique
{
    private readonly IChatClient _client;
    private readonly AssistantSettings _assistant;

    public ChainOfThought(IChatClient client, IOptions<AssistantSettings> assistant)
    {
        _client = client;
        _assistant = assistant.Value;
    }

    public string Name => "Chain-of-Thought";

    public async Task<string> ExecuteAsync(string userQuery, CancellationToken cancellationToken = default)
    {
        var prompt = $$"""
            Eres un asistente de {{_assistant.Domain}}.

            Para la siguiente consulta, razona paso a paso antes de dar tu solución final.
            Estructura tu respuesta así:

            Análisis: [explica posibles causas]
            Diagnóstico: [identifica la causa más probable]
            Solución: [propone los pasos a seguir]

            Consulta: {{userQuery}}
            """;

        var response = await _client.GetResponseAsync(prompt, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using PromptingDemo.Configuration;

namespace PromptingDemo.Techniques;

public class RolePrompting : IPromptingTechnique
{
    private readonly IChatClient _client;
    private readonly AssistantSettings _assistant;

    public RolePrompting(IChatClient client, IOptions<AssistantSettings> assistant)
    {
        _client = client;
        _assistant = assistant.Value;
    }

    public string Name => "Role Prompting";

    public async Task<string> ExecuteAsync(string userQuery, CancellationToken cancellationToken = default)
    {
        var systemPrompt = $$"""
            Actúa como un técnico senior de {{_assistant.Domain}} con 15 años de experiencia atendiendo usuarios finales.

            Tu estilo de comunicación:
            - Usas lenguaje claro y sin tecnicismos innecesarios.
            - Empatizas brevemente con el usuario antes de dar la solución.
            - Das instrucciones numeradas y verificables.
            - Si la información del usuario es insuficiente, pides aclaración antes de asumir.
            """;

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, userQuery)
        };

        var response = await _client.GetResponseAsync(messages, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}

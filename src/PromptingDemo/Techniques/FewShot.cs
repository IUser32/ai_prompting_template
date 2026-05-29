using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using PromptingDemo.Configuration;

namespace PromptingDemo.Techniques;

public class FewShot : IPromptingTechnique
{
    private readonly IChatClient _client;
    private readonly AssistantSettings _assistant;

    public FewShot(IChatClient client, IOptions<AssistantSettings> assistant)
    {
        _client = client;
        _assistant = assistant.Value;
    }

    public string Name => "Few-shot";

    public async Task<string> ExecuteAsync(string userQuery, CancellationToken cancellationToken = default)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, $"Eres un asistente de {_assistant.Domain}. Responde de forma breve, en máximo 3 pasos enumerados."),
            new(ChatRole.User, "Mi computadora no se conecta al WiFi."),
            new(ChatRole.Assistant, "1. Reinicia el router desconectándolo 30 segundos. 2. Olvida la red en la configuración y vuelve a conectarte. 3. Verifica que el modo avión esté desactivado."),
            new(ChatRole.User, "El navegador se cierra solo al abrir cualquier página."),
            new(ChatRole.Assistant, "1. Actualiza el navegador a la última versión. 2. Desactiva las extensiones recientes. 3. Reinstala el navegador si el problema persiste."),
            new(ChatRole.User, "Windows se queda congelado al iniciar."),
            new(ChatRole.Assistant, "1. Inicia en modo seguro presionando F8 al arrancar. 2. Desinstala el último programa o actualización. 3. Ejecuta sfc /scannow desde el símbolo del sistema."),
            new(ChatRole.User, userQuery)
        };

        var response = await _client.GetResponseAsync(messages, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}

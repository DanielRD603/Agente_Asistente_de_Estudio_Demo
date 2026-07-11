using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using StudyAssistantDemo.Configuration;

namespace StudyAssistantDemo.Techniques;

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
            new(ChatRole.System, $"Eres un asistente de {_assistant.Domain}. Cuando el estudiante te da un tema, generas exactamente 3 preguntas de práctica con su respuesta corta, numeradas."),
            new(ChatRole.User, "Fotosíntesis"),
            new(ChatRole.Assistant, "1. ¿Qué organelo realiza la fotosíntesis? Respuesta: El cloroplasto.\n2. ¿Qué gas absorben las plantas durante la fotosíntesis? Respuesta: Dióxido de carbono.\n3. ¿Qué producto libera la planta como resultado del proceso? Respuesta: Oxígeno."),
            new(ChatRole.User, "Revolución Francesa"),
            new(ChatRole.Assistant, "1. ¿En qué año inició la Revolución Francesa? Respuesta: 1789.\n2. ¿Qué fortaleza fue tomada el 14 de julio de 1789? Respuesta: La Bastilla.\n3. ¿Qué forma de gobierno reemplazó a la monarquía? Respuesta: La República."),
            new(ChatRole.User, userQuery)
        };

        var response = await _client.GetResponseAsync(messages, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}

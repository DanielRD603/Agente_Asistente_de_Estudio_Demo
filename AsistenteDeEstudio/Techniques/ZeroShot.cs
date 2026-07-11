using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using StudyAssistantDemo.Configuration;

namespace StudyAssistantDemo.Techniques;

public class ZeroShot : IPromptingTechnique
{
    private readonly IChatClient _client;
    private readonly AssistantSettings _assistant;

    public ZeroShot(IChatClient client, IOptions<AssistantSettings> assistant)
    {
        _client = client;
        _assistant = assistant.Value;
    }

    public string Name => "Zero-shot";

    public async Task<string> ExecuteAsync(string userQuery, CancellationToken cancellationToken = default)
    {
        var prompt = $"""
            Eres un asistente de {_assistant.Domain}.
            Explica el siguiente tema o concepto de forma clara y concisa,
            como si se lo explicaras a un estudiante que lo ve por primera vez.

            Tema o pregunta del estudiante: {userQuery}
            """;
        var response = await _client.GetResponseAsync(prompt, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}

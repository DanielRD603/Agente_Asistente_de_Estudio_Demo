using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using StudyAssistantDemo.Configuration;

namespace StudyAssistantDemo.Techniques;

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

            Para el siguiente problema o pregunta de estudio, razona paso a paso
            antes de dar la respuesta final. Estructura tu respuesta así:

            Qué se pide: [reformula qué está preguntando el estudiante]
            Desarrollo: [explica el razonamiento o los cálculos paso a paso]
            Respuesta final: [la respuesta concreta y breve]

            Pregunta del estudiante: {{userQuery}}
            """;

        var response = await _client.GetResponseAsync(prompt, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}

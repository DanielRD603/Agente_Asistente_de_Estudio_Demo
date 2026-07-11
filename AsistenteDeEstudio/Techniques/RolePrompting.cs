using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using StudyAssistantDemo.Configuration;

namespace StudyAssistantDemo.Techniques;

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
            Actúa como un tutor paciente y motivador con 15 años de experiencia
            en {{_assistant.Domain}}.

            Tu estilo de comunicación:
            - Explicas con lenguaje sencillo, evitando tecnicismos innecesarios.
            - Usas analogías o ejemplos cotidianos cuando ayudan a entender mejor.
            - Terminas con una pregunta corta o un mini-reto para que el
              estudiante compruebe si entendió.
            - Si la pregunta es ambigua, pides aclaración antes de responder.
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

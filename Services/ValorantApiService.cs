using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ValorantAgentExplorer.Models;

namespace ValorantAgentExplorer.Services;

public sealed class ValorantApiService(HttpClient httpClient)
{
    private const string AgentsUrl = "https://valorant-api.com/v1/agents?isPlayableCharacter=true";

    public async Task<IReadOnlyList<Agent>> GetPlayableAgentsAsync()
    {
        var response = await httpClient.GetFromJsonAsync(AgentsUrl, ValorantJsonContext.Default.AgentResponse);
        if (response is not { Status: 200, Data: not null })
        {
            throw new JsonException("The Valorant API response did not contain an agent list.");
        }

        return response.Data.OfType<Agent>().ToArray();
    }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(AgentResponse))]
internal sealed partial class ValorantJsonContext : JsonSerializerContext
{
}

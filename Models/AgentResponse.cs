namespace ValorantAgentExplorer.Models;

public sealed class AgentResponse
{
    public int Status { get; init; }
    public List<Agent?>? Data { get; init; }
}

namespace ValorantAgentExplorer.Models;

public sealed class Agent
{
    public Guid? Uuid { get; init; }
    public string? DisplayName { get; init; }
    public string? Description { get; init; }
    public string? DisplayIcon { get; init; }
    public string? FullPortrait { get; init; }
    public string? Background { get; init; }
    public Role? Role { get; init; }
    public List<Ability>? Abilities { get; init; }
}

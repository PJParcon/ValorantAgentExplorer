namespace ValorantAgentExplorer.Models;

public sealed class Role
{
    public Guid? Uuid { get; init; }
    public string? DisplayName { get; init; }
    public string? Description { get; init; }
    public string? DisplayIcon { get; init; }
}

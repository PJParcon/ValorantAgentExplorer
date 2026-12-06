using ValorantAgentExplorer.Models;

namespace ValorantAgentExplorer.Services;

public sealed class TeamComposition
{
    public const int MaxTeamSize = 5;

    public static IReadOnlyList<string> StandardRoles { get; } =
        Array.AsReadOnly(new[] { "Duelist", "Controller", "Initiator", "Sentinel" });

    private readonly Agent?[] slots = new Agent?[MaxTeamSize];

    public TeamComposition()
    {
        Slots = Array.AsReadOnly(slots);
    }

    public IReadOnlyList<Agent?> Slots { get; }

    public int Size => slots.Count(agent => agent is not null);

    public bool IsFull => Size == MaxTeamSize;

    public bool Contains(Guid? uuid) => uuid is Guid id && slots.Any(agent => agent?.Uuid == id);

    public bool CanAdd(Agent agent) =>
        agent.Uuid is Guid uuid && uuid != Guid.Empty && !Contains(uuid) && !IsFull;

    public bool TryAdd(Agent agent)
    {
        if (!CanAdd(agent))
        {
            return false;
        }

        slots[Array.IndexOf(slots, null)] = agent;
        return true;
    }

    public void RemoveAt(int slotIndex)
    {
        if (slotIndex is >= 0 and < MaxTeamSize)
        {
            slots[slotIndex] = null;
        }
    }

    public void Reset() => Array.Clear(slots);

    public TeamAnalysis GetAnalysis()
    {
        var distribution = StandardRoles.Select(role =>
            (Role: role, Count: slots.Count(agent =>
                string.Equals(agent?.Role?.DisplayName?.Trim(), role, StringComparison.OrdinalIgnoreCase))))
            .ToArray();

        var coveredRoles = distribution.Where(item => item.Count > 0).Select(item => item.Role).ToArray();
        var missingRoles = distribution.Where(item => item.Count == 0).Select(item => item.Role).ToArray();
        var coveragePercentage = 100 * coveredRoles.Length / StandardRoles.Count;

        return new TeamAnalysis(distribution, coveredRoles, missingRoles, coveragePercentage);
    }
}

public sealed record TeamAnalysis(
    IReadOnlyList<(string Role, int Count)> Distribution,
    IReadOnlyList<string> CoveredRoles,
    IReadOnlyList<string> MissingRoles,
    int CoveragePercentage);

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceWatchKargoInstanceAgents1 operation.
/// </summary>
public sealed record KargoServiceWatchKargoInstanceAgents1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public string? AgentId { get; init; }

    public string? MinAgentName { get; init; }

    public string? MaxAgentName { get; init; }
}

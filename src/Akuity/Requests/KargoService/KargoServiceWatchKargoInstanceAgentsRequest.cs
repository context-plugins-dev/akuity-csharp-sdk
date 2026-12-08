namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceWatchKargoInstanceAgents operation.
/// </summary>
public sealed record KargoServiceWatchKargoInstanceAgentsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public string? AgentId { get; init; }

    public string? MinAgentName { get; init; }

    public string? MaxAgentName { get; init; }

    public string? WorkspaceId { get; init; }
}

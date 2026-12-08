namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceListKargoInstanceAgents operation.
/// </summary>
public sealed record KargoServiceListKargoInstanceAgentsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public string? WorkspaceId { get; init; }
}

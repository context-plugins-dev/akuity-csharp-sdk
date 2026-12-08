namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceListKargoInstanceAgents1 operation.
/// </summary>
public sealed record KargoServiceListKargoInstanceAgents1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }
}

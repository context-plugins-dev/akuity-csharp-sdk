namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetInstanceAgentCommand operation.
/// </summary>
public sealed record KargoServiceGetInstanceAgentCommandRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public string? LocationOrigin { get; init; }

    public string? Type { get; init; }

    public bool? SkipNamespace { get; init; }

    public string? WorkspaceId { get; init; }
}

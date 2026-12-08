namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetKargoInstanceAgentManifests operation.
/// </summary>
public sealed record KargoServiceGetKargoInstanceAgentManifestsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public bool? SkipNamespace { get; init; }

    public string? WorkspaceId { get; init; }
}

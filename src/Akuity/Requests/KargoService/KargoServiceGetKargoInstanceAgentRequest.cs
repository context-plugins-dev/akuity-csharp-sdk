namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetKargoInstanceAgent operation.
/// </summary>
public sealed record KargoServiceGetKargoInstanceAgentRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}

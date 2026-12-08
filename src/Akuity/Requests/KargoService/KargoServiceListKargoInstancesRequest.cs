namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceListKargoInstances operation.
/// </summary>
public sealed record KargoServiceListKargoInstancesRequest
{
    public required string OrganizationId { get; init; }

    public string? WorkspaceId { get; init; }
}

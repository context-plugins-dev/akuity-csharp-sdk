namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceListKargoInstances1 operation.
/// </summary>
public sealed record KargoServiceListKargoInstances1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }
}

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceWatchKargoInstances1 operation.
/// </summary>
public sealed record KargoServiceWatchKargoInstances1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public string? InstanceId { get; init; }
}

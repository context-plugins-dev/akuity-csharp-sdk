namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceWatchKargoInstances operation.
/// </summary>
public sealed record KargoServiceWatchKargoInstancesRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? WorkspaceId { get; init; }
}

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListInstanceClusters operation.
/// </summary>
public sealed record ArgoCdServiceListInstanceClustersRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public string? WorkspaceId { get; init; }
}

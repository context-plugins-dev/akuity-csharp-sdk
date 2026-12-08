namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchInstanceClusters operation.
/// </summary>
public sealed record ArgoCdServiceWatchInstanceClustersRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public string? ClusterId { get; init; }

    public string? MinClusterName { get; init; }

    public string? MaxClusterName { get; init; }

    public string? WorkspaceId { get; init; }
}

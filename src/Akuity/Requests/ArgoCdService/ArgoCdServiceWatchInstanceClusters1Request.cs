namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchInstanceClusters1 operation.
/// </summary>
public sealed record ArgoCdServiceWatchInstanceClusters1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public string? ClusterId { get; init; }

    public string? MinClusterName { get; init; }

    public string? MaxClusterName { get; init; }
}

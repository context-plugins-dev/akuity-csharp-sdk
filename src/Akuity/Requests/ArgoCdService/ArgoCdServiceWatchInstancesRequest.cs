namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchInstances operation.
/// </summary>
public sealed record ArgoCdServiceWatchInstancesRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? WorkspaceId { get; init; }
}

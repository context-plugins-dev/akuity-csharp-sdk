namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchInstances1 operation.
/// </summary>
public sealed record ArgoCdServiceWatchInstances1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public string? InstanceId { get; init; }
}

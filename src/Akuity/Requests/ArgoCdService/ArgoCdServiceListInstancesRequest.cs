namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListInstances operation.
/// </summary>
public sealed record ArgoCdServiceListInstancesRequest
{
    public required string OrganizationId { get; init; }

    public string? WorkspaceId { get; init; }
}

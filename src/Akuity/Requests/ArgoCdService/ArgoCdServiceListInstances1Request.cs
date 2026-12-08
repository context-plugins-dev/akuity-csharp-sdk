namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListInstances1 operation.
/// </summary>
public sealed record ArgoCdServiceListInstances1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }
}

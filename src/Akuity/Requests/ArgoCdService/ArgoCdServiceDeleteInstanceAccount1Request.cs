namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceDeleteInstanceAccount1 operation.
/// </summary>
public sealed record ArgoCdServiceDeleteInstanceAccount1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Name { get; init; }
}

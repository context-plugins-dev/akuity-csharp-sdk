namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListInstanceAddonErrors operation.
/// </summary>
public sealed record ArgoCdServiceListInstanceAddonErrorsRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public int? Limit { get; init; }

    public int? Offset { get; init; }
}

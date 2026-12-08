namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListInstanceAddonErrors1 operation.
/// </summary>
public sealed record ArgoCdServiceListInstanceAddonErrors1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }

    public int? Limit { get; init; }

    public int? Offset { get; init; }
}

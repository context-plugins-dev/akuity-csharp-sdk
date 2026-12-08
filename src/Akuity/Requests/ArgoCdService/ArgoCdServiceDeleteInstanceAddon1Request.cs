namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceDeleteInstanceAddon1 operation.
/// </summary>
public sealed record ArgoCdServiceDeleteInstanceAddon1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceName { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }

    public string? InstanceId { get; init; }
}

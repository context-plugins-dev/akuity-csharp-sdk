namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceAddon1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceAddon1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceName { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }

    public string? InstanceId { get; init; }
}

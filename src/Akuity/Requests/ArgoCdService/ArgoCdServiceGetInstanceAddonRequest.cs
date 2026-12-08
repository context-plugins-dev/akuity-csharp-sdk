namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceAddon operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceAddonRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public string? InstanceName { get; init; }
}

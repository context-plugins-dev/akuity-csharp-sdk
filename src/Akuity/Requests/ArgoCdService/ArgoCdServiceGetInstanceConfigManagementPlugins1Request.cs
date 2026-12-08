namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceConfigManagementPlugins1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceConfigManagementPlugins1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}

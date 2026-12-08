namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceConfigManagementPlugins operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceConfigManagementPluginsRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}

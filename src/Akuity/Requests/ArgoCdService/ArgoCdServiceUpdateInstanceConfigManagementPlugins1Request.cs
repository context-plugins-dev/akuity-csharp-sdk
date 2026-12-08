using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceConfigManagementPlugins1 operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceConfigManagementPluginsRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceConfigManagementPlugins operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceConfigManagementPluginsRequest Body { get; init; }
}

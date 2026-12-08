using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceRefreshInstanceAddon operation.
/// </summary>
public sealed record ArgoCdServiceRefreshInstanceAddonRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1RefreshInstanceAddonRequest Body { get; init; }
}

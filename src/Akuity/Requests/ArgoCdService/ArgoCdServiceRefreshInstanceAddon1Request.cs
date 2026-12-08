using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceRefreshInstanceAddon1 operation.
/// </summary>
public sealed record ArgoCdServiceRefreshInstanceAddon1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1RefreshInstanceAddonRequest Body { get; init; }
}

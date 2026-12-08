using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceRefreshInstanceAddonRepo1 operation.
/// </summary>
public sealed record ArgoCdServiceRefreshInstanceAddonRepo1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1RefreshInstanceAddonRepoRequest Body { get; init; }
}

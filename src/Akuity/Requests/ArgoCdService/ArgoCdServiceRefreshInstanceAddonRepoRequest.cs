using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceRefreshInstanceAddonRepo operation.
/// </summary>
public sealed record ArgoCdServiceRefreshInstanceAddonRepoRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1RefreshInstanceAddonRepoRequest Body { get; init; }
}

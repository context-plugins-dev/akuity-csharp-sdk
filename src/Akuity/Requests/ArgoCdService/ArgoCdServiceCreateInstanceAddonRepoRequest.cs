using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceCreateInstanceAddonRepo operation.
/// </summary>
public sealed record ArgoCdServiceCreateInstanceAddonRepoRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1CreateInstanceAddonRepoRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceCreateInstanceAddonRepo1 operation.
/// </summary>
public sealed record ArgoCdServiceCreateInstanceAddonRepo1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1CreateInstanceAddonRepoRequest Body { get; init; }
}

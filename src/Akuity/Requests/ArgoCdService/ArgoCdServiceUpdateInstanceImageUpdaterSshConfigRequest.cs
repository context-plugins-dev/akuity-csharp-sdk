using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceImageUpdaterSshConfig operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceImageUpdaterSshConfigRequest Body { get; init; }
}

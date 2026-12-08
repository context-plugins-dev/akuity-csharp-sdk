using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceAccountPassword operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceAccountPasswordRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Name { get; init; }

    public required AkuityArgocdV1UpdateInstanceAccountPasswordRequest Body { get; init; }
}

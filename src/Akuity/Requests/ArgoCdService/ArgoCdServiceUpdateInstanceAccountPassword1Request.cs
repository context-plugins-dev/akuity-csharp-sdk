using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceAccountPassword1 operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceAccountPassword1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Name { get; init; }

    public required AkuityArgocdV1UpdateInstanceAccountPasswordRequest Body { get; init; }
}

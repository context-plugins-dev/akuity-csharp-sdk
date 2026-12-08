using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceNotificationConfig operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceNotificationConfigRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceNotificationConfigRequest Body { get; init; }
}

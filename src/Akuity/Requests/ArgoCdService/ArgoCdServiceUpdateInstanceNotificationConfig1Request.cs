using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceNotificationConfig1 operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceNotificationConfig1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceNotificationConfigRequest Body { get; init; }
}

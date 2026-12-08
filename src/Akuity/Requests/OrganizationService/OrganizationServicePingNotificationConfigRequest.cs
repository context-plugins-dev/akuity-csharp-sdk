using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServicePingNotificationConfig operation.
/// </summary>
public sealed record OrganizationServicePingNotificationConfigRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1PingNotificationConfigRequest Body { get; init; }
}

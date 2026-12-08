using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateNotificationConfig operation.
/// </summary>
public sealed record OrganizationServiceUpdateNotificationConfigRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateNotificationConfigRequest Body { get; init; }
}

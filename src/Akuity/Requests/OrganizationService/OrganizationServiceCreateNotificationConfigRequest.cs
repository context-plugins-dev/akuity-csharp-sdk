using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateNotificationConfig operation.
/// </summary>
public sealed record OrganizationServiceCreateNotificationConfigRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1CreateNotificationConfigRequest Body { get; init; }
}

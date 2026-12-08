using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceRedeliverNotification operation.
/// </summary>
public sealed record OrganizationServiceRedeliverNotificationRequest
{
    public required string OrganizationId { get; init; }

    public required string ConfigId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1RedeliverNotificationRequest Body { get; init; }
}

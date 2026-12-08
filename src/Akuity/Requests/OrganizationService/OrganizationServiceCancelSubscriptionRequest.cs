using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCancelSubscription operation.
/// </summary>
public sealed record OrganizationServiceCancelSubscriptionRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1CancelSubscriptionRequest Body { get; init; }
}

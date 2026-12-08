using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateSubscription operation.
/// </summary>
public sealed record OrganizationServiceUpdateSubscriptionRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateSubscriptionRequest Body { get; init; }
}

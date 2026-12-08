using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceBillingCheckout operation.
/// </summary>
public sealed record OrganizationServiceBillingCheckoutRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1BillingCheckoutRequest Body { get; init; }
}

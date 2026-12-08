using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateBillingDetails operation.
/// </summary>
public sealed record OrganizationServiceUpdateBillingDetailsRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateBillingDetailsRequest Body { get; init; }
}

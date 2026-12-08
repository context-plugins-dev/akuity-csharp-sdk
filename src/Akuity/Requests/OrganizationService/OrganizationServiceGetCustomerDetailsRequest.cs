namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetCustomerDetails operation.
/// </summary>
public sealed record OrganizationServiceGetCustomerDetailsRequest
{
    public required string Id { get; init; }
}

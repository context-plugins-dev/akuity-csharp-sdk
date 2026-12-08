namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListAvailablePlans operation.
/// </summary>
public sealed record OrganizationServiceListAvailablePlansRequest
{
    public string? Id { get; init; }
}

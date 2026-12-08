namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListUsersMfaStatus operation.
/// </summary>
public sealed record OrganizationServiceListUsersMfaStatusRequest
{
    public required string OrganizationId { get; init; }
}

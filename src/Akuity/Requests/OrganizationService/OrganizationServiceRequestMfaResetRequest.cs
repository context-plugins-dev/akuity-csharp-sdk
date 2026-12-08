using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceRequestMfaReset operation.
/// </summary>
public sealed record OrganizationServiceRequestMfaResetRequest
{
    public required string OrganizationId { get; init; }

    public required string Email { get; init; }

    public required AkuityOrganizationV1RequestMfaResetRequest Body { get; init; }
}

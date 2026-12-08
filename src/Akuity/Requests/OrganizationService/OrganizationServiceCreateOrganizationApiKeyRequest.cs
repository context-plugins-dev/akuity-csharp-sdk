using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateOrganizationApiKey operation.
/// </summary>
public sealed record OrganizationServiceCreateOrganizationApiKeyRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1CreateOrganizationApiKeyRequest Body { get; init; }
}

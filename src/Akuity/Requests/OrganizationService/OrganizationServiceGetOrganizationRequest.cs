using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetOrganization operation.
/// </summary>
public sealed record OrganizationServiceGetOrganizationRequest
{
    public required string Id { get; init; }

    public AkuityTypesIdV1Type? IdType { get; init; }
}

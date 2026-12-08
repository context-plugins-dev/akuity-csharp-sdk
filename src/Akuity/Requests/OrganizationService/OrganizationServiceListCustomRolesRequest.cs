namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListCustomRoles operation.
/// </summary>
public sealed record OrganizationServiceListCustomRolesRequest
{
    public required string OrganizationId { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }
}

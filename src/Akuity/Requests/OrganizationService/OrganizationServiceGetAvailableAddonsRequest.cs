namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetAvailableAddons operation.
/// </summary>
public sealed record OrganizationServiceGetAvailableAddonsRequest
{
    public required string Id { get; init; }

    public required string Plan { get; init; }
}

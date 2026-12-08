namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetWorkspace operation.
/// </summary>
public sealed record OrganizationServiceGetWorkspaceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }
}

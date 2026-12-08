namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteWorkspace operation.
/// </summary>
public sealed record OrganizationServiceDeleteWorkspaceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }
}

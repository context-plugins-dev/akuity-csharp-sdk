using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateWorkspace operation.
/// </summary>
public sealed record OrganizationServiceCreateWorkspaceRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1CreateWorkspaceRequest Body { get; init; }
}

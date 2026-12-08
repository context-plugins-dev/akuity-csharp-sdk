using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateWorkspace operation.
/// </summary>
public sealed record OrganizationServiceUpdateWorkspaceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateWorkspaceRequest Body { get; init; }
}

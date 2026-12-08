using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceClusters1 operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceClusters1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceClustersRequest Body { get; init; }
}

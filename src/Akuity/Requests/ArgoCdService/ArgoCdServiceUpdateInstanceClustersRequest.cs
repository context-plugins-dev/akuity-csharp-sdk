using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceClusters operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceClustersRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceClustersRequest Body { get; init; }
}

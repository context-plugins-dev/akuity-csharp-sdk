using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceCluster operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceClusterRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceClusterRequest Body { get; init; }
}

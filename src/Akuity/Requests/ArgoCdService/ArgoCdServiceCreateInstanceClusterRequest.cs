using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceCreateInstanceCluster operation.
/// </summary>
public sealed record ArgoCdServiceCreateInstanceClusterRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1CreateInstanceClusterRequest Body { get; init; }
}

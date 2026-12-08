using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceSetClusterMaintenanceMode operation.
/// </summary>
public sealed record ArgoCdServiceSetClusterMaintenanceModeRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1SetClusterMaintenanceModeRequest Body { get; init; }
}

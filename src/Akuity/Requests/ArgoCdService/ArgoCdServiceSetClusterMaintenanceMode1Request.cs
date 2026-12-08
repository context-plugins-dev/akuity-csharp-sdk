using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceSetClusterMaintenanceMode1 operation.
/// </summary>
public sealed record ArgoCdServiceSetClusterMaintenanceMode1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1SetClusterMaintenanceModeRequest Body { get; init; }
}

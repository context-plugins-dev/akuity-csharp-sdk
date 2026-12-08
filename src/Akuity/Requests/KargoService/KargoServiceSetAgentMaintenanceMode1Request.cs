using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceSetAgentMaintenanceMode1 operation.
/// </summary>
public sealed record KargoServiceSetAgentMaintenanceMode1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1SetAgentMaintenanceModeRequest Body { get; init; }
}

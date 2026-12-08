using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceSetAgentMaintenanceMode operation.
/// </summary>
public sealed record KargoServiceSetAgentMaintenanceModeRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1SetAgentMaintenanceModeRequest Body { get; init; }
}

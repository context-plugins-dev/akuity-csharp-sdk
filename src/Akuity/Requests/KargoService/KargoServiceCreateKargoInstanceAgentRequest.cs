using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceCreateKargoInstanceAgent operation.
/// </summary>
public sealed record KargoServiceCreateKargoInstanceAgentRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1CreateKargoInstanceAgentRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceRegenerateManifests operation.
/// </summary>
public sealed record KargoServiceRegenerateManifestsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1RegenerateManifestsRequest Body { get; init; }
}

using System.Collections.Generic;
using System.Text.Json;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServicePatchKargoInstance1 operation.
/// </summary>
public sealed record KargoServicePatchKargoInstance1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}

using System.Collections.Generic;
using System.Text.Json;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServicePatchInstance2 operation.
/// </summary>
public sealed record ArgoCdServicePatchInstance2Request
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}

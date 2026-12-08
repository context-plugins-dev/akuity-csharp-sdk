using System.Collections.Generic;
using System.Text.Json;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateIncident operation.
/// </summary>
public sealed record OrganizationServiceCreateIncidentRequest
{
    public required string OrganizationId { get; init; }

    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}

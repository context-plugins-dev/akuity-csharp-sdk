using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetSyncOperationsEvents operation.
/// </summary>
public sealed record ArgoCdServiceGetSyncOperationsEventsRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityArgocdV1GetSyncOperationsEventsRequest Body { get; init; }
}

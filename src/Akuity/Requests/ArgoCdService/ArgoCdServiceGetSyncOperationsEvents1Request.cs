using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetSyncOperationsEvents1 operation.
/// </summary>
public sealed record ArgoCdServiceGetSyncOperationsEvents1Request
{
    public required string OrganizationId { get; init; }

    public required AkuityArgocdV1GetSyncOperationsEventsRequest Body { get; init; }
}

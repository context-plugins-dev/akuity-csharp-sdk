using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetSyncOperationsStats1 operation.
/// </summary>
public sealed record ArgoCdServiceGetSyncOperationsStats1Request
{
    public required string OrganizationId { get; init; }

    public required AkuityArgocdV1GetSyncOperationsStatsRequest Body { get; init; }
}

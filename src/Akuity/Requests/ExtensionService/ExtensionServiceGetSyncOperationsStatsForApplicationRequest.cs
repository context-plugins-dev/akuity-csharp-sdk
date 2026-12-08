using Akuity.Models;

namespace Akuity.Requests.ExtensionService;

/// <summary>
/// The inputs of the ExtensionServiceGetSyncOperationsStatsForApplication operation.
/// </summary>
public sealed record ExtensionServiceGetSyncOperationsStatsForApplicationRequest
{
    public required AkuityExtensionV1GetSyncOperationsStatsForApplicationRequest Body { get; init; }
}

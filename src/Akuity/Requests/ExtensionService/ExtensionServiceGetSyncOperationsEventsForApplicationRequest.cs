using Akuity.Models;

namespace Akuity.Requests.ExtensionService;

/// <summary>
/// The inputs of the ExtensionServiceGetSyncOperationsEventsForApplication operation.
/// </summary>
public sealed record ExtensionServiceGetSyncOperationsEventsForApplicationRequest
{
    public required AkuityExtensionV1GetSyncOperationsEventsForApplicationRequest Body { get; init; }
}

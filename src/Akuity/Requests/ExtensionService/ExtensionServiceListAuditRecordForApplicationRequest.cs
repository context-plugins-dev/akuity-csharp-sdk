using Akuity.Models;

namespace Akuity.Requests.ExtensionService;

/// <summary>
/// The inputs of the ExtensionServiceListAuditRecordForApplication operation.
/// </summary>
public sealed record ExtensionServiceListAuditRecordForApplicationRequest
{
    public required AkuityExtensionV1ListAuditRecordForApplicationRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.ExtensionService;

/// <summary>
/// The inputs of the ExtensionServiceListAuditRecordForKargoProjects operation.
/// </summary>
public sealed record ExtensionServiceListAuditRecordForKargoProjectsRequest
{
    public required AkuityExtensionV1ListAuditRecordForKargoProjectsRequest Body { get; init; }
}

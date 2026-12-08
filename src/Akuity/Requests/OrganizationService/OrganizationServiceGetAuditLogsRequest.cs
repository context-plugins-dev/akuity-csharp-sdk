namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetAuditLogs operation.
/// </summary>
public sealed record OrganizationServiceGetAuditLogsRequest
{
    public required string Id { get; init; }
}

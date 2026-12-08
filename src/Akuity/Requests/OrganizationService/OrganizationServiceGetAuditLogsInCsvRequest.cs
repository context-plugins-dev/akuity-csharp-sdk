namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetAuditLogsInCsv operation.
/// </summary>
public sealed record OrganizationServiceGetAuditLogsInCsvRequest
{
    public required string Id { get; init; }
}

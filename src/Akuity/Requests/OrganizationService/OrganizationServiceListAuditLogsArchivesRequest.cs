namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListAuditLogsArchives operation.
/// </summary>
public sealed record OrganizationServiceListAuditLogsArchivesRequest
{
    public required string Id { get; init; }
}

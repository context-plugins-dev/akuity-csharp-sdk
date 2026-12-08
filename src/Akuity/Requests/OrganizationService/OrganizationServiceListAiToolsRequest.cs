namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListAiTools operation.
/// </summary>
public sealed record OrganizationServiceListAiToolsRequest
{
    public required string OrganizationId { get; init; }
}

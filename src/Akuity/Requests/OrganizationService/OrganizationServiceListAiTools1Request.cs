namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListAiTools1 operation.
/// </summary>
public sealed record OrganizationServiceListAiTools1Request
{
    public required string OrganizationId { get; init; }
}

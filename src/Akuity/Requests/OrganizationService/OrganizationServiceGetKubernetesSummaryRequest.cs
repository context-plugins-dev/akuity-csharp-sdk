namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesSummary operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesSummaryRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? KargoInstanceId { get; init; }
}

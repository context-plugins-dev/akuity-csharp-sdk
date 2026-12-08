namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesSummary1 operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesSummary1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? KargoInstanceId { get; init; }
}

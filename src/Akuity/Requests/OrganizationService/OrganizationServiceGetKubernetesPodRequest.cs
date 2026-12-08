namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesPod operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesPodRequest
{
    public required string OrganizationId { get; init; }

    public required string PodId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }
}

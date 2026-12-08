namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesResourceDiff operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesResourceDiffRequest
{
    public required string OrganizationId { get; init; }

    public required string ResourceId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }
}

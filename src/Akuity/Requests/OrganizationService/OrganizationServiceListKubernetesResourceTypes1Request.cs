namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesResourceTypes1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesResourceTypes1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }
}

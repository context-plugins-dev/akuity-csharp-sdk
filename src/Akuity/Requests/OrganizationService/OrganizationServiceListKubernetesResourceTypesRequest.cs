namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesResourceTypes operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesResourceTypesRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }
}

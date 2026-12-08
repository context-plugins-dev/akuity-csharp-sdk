namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceSpotlightSearchKubernetesResources1 operation.
/// </summary>
public sealed record OrganizationServiceSpotlightSearchKubernetesResources1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? Query { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }

    public bool? AiSearch { get; init; }

    public string? KargoInstanceId { get; init; }
}

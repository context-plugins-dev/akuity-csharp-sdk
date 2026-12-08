namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetAiModels operation.
/// </summary>
public sealed record OrganizationServiceGetAiModelsRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? KargoInstanceId { get; init; }
}

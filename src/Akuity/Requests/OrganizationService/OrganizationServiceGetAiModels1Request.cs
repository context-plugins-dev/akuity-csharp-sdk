namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetAiModels1 operation.
/// </summary>
public sealed record OrganizationServiceGetAiModels1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? KargoInstanceId { get; init; }
}

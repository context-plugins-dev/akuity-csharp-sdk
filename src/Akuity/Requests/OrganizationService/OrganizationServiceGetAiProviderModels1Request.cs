namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetAiProviderModels1 operation.
/// </summary>
public sealed record OrganizationServiceGetAiProviderModels1Request
{
    public required string OrganizationId { get; init; }

    public required string Provider { get; init; }

    public string? InstanceId { get; init; }

    public string? KargoInstanceId { get; init; }

    public string? ApiBase { get; init; }

    public string? ApiKey { get; init; }
}

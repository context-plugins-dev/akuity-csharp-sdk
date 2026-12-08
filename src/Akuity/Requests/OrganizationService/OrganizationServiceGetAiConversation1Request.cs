namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetAiConversation1 operation.
/// </summary>
public sealed record OrganizationServiceGetAiConversation1Request
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? InstanceId { get; init; }

    public string? KargoInstanceId { get; init; }
}

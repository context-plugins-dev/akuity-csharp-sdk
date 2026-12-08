namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetAiConversation operation.
/// </summary>
public sealed record OrganizationServiceGetAiConversationRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? InstanceId { get; init; }

    public string? KargoInstanceId { get; init; }
}

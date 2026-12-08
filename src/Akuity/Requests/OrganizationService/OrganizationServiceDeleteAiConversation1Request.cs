namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteAiConversation1 operation.
/// </summary>
public sealed record OrganizationServiceDeleteAiConversation1Request
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? InstanceId { get; init; }

    public string? KargoInstanceId { get; init; }
}

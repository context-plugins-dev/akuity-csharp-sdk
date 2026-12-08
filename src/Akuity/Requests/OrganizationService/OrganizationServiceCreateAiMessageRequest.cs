using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateAiMessage operation.
/// </summary>
public sealed record OrganizationServiceCreateAiMessageRequest
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required AkuityOrganizationV1CreateAiMessageRequest Body { get; init; }
}

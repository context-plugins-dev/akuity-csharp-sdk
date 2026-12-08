using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListAiConversationSuggestions operation.
/// </summary>
public sealed record OrganizationServiceListAiConversationSuggestionsRequest
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required AkuityOrganizationV1ListAiConversationSuggestionsRequest Body { get; init; }
}

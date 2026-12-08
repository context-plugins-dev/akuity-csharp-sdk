using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListAiConversationSuggestions1 operation.
/// </summary>
public sealed record OrganizationServiceListAiConversationSuggestions1Request
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required AkuityOrganizationV1ListAiConversationSuggestionsRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceShareAiConversation operation.
/// </summary>
public sealed record OrganizationServiceShareAiConversationRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1ShareAiConversationRequest Body { get; init; }
}

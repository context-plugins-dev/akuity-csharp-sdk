using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceShareAiConversation1 operation.
/// </summary>
public sealed record OrganizationServiceShareAiConversation1Request
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1ShareAiConversationRequest Body { get; init; }
}

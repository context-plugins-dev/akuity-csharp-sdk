using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUnshareAiConversation operation.
/// </summary>
public sealed record OrganizationServiceUnshareAiConversationRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1UnshareAiConversationRequest Body { get; init; }
}

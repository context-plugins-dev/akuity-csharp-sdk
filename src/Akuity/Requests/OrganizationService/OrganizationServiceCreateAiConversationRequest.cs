using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateAiConversation operation.
/// </summary>
public sealed record OrganizationServiceCreateAiConversationRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1CreateAiConversationRequest Body { get; init; }
}

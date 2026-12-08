using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateAiConversation operation.
/// </summary>
public sealed record OrganizationServiceUpdateAiConversationRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateAiConversationRequest Body { get; init; }
}

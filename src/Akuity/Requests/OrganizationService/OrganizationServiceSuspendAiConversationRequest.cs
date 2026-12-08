using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceSuspendAiConversation operation.
/// </summary>
public sealed record OrganizationServiceSuspendAiConversationRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1SuspendAiConversationRequest Body { get; init; }
}

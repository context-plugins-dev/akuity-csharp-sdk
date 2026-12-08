using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceSuspendAiConversation1 operation.
/// </summary>
public sealed record OrganizationServiceSuspendAiConversation1Request
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1SuspendAiConversationRequest Body { get; init; }
}

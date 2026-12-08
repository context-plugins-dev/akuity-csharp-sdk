using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateAiConversationFeedback1 operation.
/// </summary>
public sealed record OrganizationServiceUpdateAiConversationFeedback1Request
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required AkuityOrganizationV1UpdateAiConversationFeedbackRequest Body { get; init; }
}

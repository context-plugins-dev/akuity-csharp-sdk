using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateAiConversationFeedback operation.
/// </summary>
public sealed record OrganizationServiceUpdateAiConversationFeedbackRequest
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required AkuityOrganizationV1UpdateAiConversationFeedbackRequest Body { get; init; }
}

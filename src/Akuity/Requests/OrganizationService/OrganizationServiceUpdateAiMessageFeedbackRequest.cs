using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateAiMessageFeedback operation.
/// </summary>
public sealed record OrganizationServiceUpdateAiMessageFeedbackRequest
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required AkuityOrganizationV1UpdateAiMessageFeedbackRequest Body { get; init; }
}

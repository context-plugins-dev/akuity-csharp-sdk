using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateAiMessageFeedback1 operation.
/// </summary>
public sealed record OrganizationServiceUpdateAiMessageFeedback1Request
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required AkuityOrganizationV1UpdateAiMessageFeedbackRequest Body { get; init; }
}

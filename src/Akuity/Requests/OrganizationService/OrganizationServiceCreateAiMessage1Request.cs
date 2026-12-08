using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateAiMessage1 operation.
/// </summary>
public sealed record OrganizationServiceCreateAiMessage1Request
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required AkuityOrganizationV1CreateAiMessageRequest Body { get; init; }
}

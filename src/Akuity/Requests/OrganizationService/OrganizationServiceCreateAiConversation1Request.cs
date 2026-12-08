using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateAiConversation1 operation.
/// </summary>
public sealed record OrganizationServiceCreateAiConversation1Request
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1CreateAiConversationRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateAiConversation1 operation.
/// </summary>
public sealed record OrganizationServiceUpdateAiConversation1Request
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateAiConversationRequest Body { get; init; }
}

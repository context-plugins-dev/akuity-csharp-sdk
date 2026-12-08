using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceResolveKubernetesAssistantConversation operation.
/// </summary>
public sealed record OrganizationServiceResolveKubernetesAssistantConversationRequest
{
    public required string OrganizationId { get; init; }

    public required string ResourceId { get; init; }

    public required AkuityOrganizationV1ResolveKubernetesAssistantConversationRequest Body { get; init; }
}

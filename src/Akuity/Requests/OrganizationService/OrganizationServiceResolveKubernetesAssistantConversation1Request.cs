using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceResolveKubernetesAssistantConversation1 operation.
/// </summary>
public sealed record OrganizationServiceResolveKubernetesAssistantConversation1Request
{
    public required string OrganizationId { get; init; }

    public required string ResourceId { get; init; }

    public required AkuityOrganizationV1ResolveKubernetesAssistantConversationRequest Body { get; init; }
}

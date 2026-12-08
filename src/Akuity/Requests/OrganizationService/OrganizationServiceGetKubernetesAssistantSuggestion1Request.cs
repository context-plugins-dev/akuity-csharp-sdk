using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesAssistantSuggestion1 operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesAssistantSuggestion1Request
{
    public required string OrganizationId { get; init; }

    public required string ResourceId { get; init; }

    public required AkuityOrganizationV1GetKubernetesAssistantSuggestionRequest Body { get; init; }
}

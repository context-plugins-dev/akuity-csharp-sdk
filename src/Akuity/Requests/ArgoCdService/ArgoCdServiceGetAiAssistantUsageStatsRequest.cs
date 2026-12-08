using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetAiAssistantUsageStats operation.
/// </summary>
public sealed record ArgoCdServiceGetAiAssistantUsageStatsRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityArgocdV1GetAiAssistantUsageStatsRequest Body { get; init; }
}

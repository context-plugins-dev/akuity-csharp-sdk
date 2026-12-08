using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListAiConversations1 operation.
/// </summary>
public sealed record OrganizationServiceListAiConversations1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public bool? IncidentOnly { get; init; }

    public AkuityOrganizationV1IncidentStatus? IncidentStatus { get; init; }

    public string? Application { get; init; }

    public string? Namespace { get; init; }

    public string? TitleContains { get; init; }

    public long? Offset { get; init; }

    public long? Limit { get; init; }

    public string? ClusterId { get; init; }

    public string? KargoProject { get; init; }

    public string? KargoInstanceId { get; init; }

    public bool? ScheduledTaskOnly { get; init; }

    public AkuityOrganizationV1ScheduledTaskStatus? ScheduledTaskStatus { get; init; }

    public string? StartTime { get; init; }

    public string? EndTime { get; init; }

    public bool? HasUserInteractions { get; init; }
}

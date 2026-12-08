using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1TimelineEventSeverity>))]
public sealed class AkuityOrganizationV1TimelineEventSeverity : OpenStringEnum<AkuityOrganizationV1TimelineEventSeverity>
{
    private AkuityOrganizationV1TimelineEventSeverity(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1TimelineEventSeverity TimelineEventSeverityUnspecified = new(
        "TIMELINE_EVENT_SEVERITY_UNSPECIFIED");

    public static readonly AkuityOrganizationV1TimelineEventSeverity TimelineEventSeverityInfo = new(
        "TIMELINE_EVENT_SEVERITY_INFO");

    public static readonly AkuityOrganizationV1TimelineEventSeverity TimelineEventSeverityWarning = new(
        "TIMELINE_EVENT_SEVERITY_WARNING");

    public static readonly AkuityOrganizationV1TimelineEventSeverity TimelineEventSeverityCritical = new(
        "TIMELINE_EVENT_SEVERITY_CRITICAL");

    public TResult Match<TResult>(Func<TResult> onTimelineEventSeverityUnspecified,
        Func<TResult> onTimelineEventSeverityInfo,
        Func<TResult> onTimelineEventSeverityWarning,
        Func<TResult> onTimelineEventSeverityCritical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TimelineEventSeverityUnspecified => onTimelineEventSeverityUnspecified(),
            _ when this == TimelineEventSeverityInfo => onTimelineEventSeverityInfo(),
            _ when this == TimelineEventSeverityWarning => onTimelineEventSeverityWarning(),
            _ when this == TimelineEventSeverityCritical => onTimelineEventSeverityCritical(),
            _ => otherwise(Value)
        };

    public void Match(Action onTimelineEventSeverityUnspecified,
        Action onTimelineEventSeverityInfo,
        Action onTimelineEventSeverityWarning,
        Action onTimelineEventSeverityCritical,
        Action<string> otherwise)
    {
        if (this == TimelineEventSeverityUnspecified) onTimelineEventSeverityUnspecified();
        else if (this == TimelineEventSeverityInfo) onTimelineEventSeverityInfo();
        else if (this == TimelineEventSeverityWarning) onTimelineEventSeverityWarning();
        else if (this == TimelineEventSeverityCritical) onTimelineEventSeverityCritical();
        else otherwise(Value);
    }
}

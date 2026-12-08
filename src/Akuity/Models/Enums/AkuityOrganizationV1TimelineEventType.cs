using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1TimelineEventType>))]
public sealed class AkuityOrganizationV1TimelineEventType : OpenStringEnum<AkuityOrganizationV1TimelineEventType>
{
    private AkuityOrganizationV1TimelineEventType(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1TimelineEventType TimelineEventTypeUnspecified = new(
        "TIMELINE_EVENT_TYPE_UNSPECIFIED");

    public static readonly AkuityOrganizationV1TimelineEventType TimelineEventTypeAuditLog = new(
        "TIMELINE_EVENT_TYPE_AUDIT_LOG");

    public static readonly AkuityOrganizationV1TimelineEventType TimelineEventTypeSyncOperation = new(
        "TIMELINE_EVENT_TYPE_SYNC_OPERATION");

    public static readonly AkuityOrganizationV1TimelineEventType TimelineEventTypeHealthChanged = new(
        "TIMELINE_EVENT_TYPE_HEALTH_CHANGED");

    public static readonly AkuityOrganizationV1TimelineEventType TimelineEventTypeSpecChanged = new(
        "TIMELINE_EVENT_TYPE_SPEC_CHANGED");

    public static readonly AkuityOrganizationV1TimelineEventType TimelineEventTypeNode = new(
        "TIMELINE_EVENT_TYPE_NODE");

    public static readonly AkuityOrganizationV1TimelineEventType TimelineEventTypeKargoPromotion = new(
        "TIMELINE_EVENT_TYPE_KARGO_PROMOTION");

    public TResult Match<TResult>(Func<TResult> onTimelineEventTypeUnspecified,
        Func<TResult> onTimelineEventTypeAuditLog,
        Func<TResult> onTimelineEventTypeSyncOperation,
        Func<TResult> onTimelineEventTypeHealthChanged,
        Func<TResult> onTimelineEventTypeSpecChanged,
        Func<TResult> onTimelineEventTypeNode,
        Func<TResult> onTimelineEventTypeKargoPromotion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TimelineEventTypeUnspecified => onTimelineEventTypeUnspecified(),
            _ when this == TimelineEventTypeAuditLog => onTimelineEventTypeAuditLog(),
            _ when this == TimelineEventTypeSyncOperation => onTimelineEventTypeSyncOperation(),
            _ when this == TimelineEventTypeHealthChanged => onTimelineEventTypeHealthChanged(),
            _ when this == TimelineEventTypeSpecChanged => onTimelineEventTypeSpecChanged(),
            _ when this == TimelineEventTypeNode => onTimelineEventTypeNode(),
            _ when this == TimelineEventTypeKargoPromotion => onTimelineEventTypeKargoPromotion(),
            _ => otherwise(Value)
        };

    public void Match(Action onTimelineEventTypeUnspecified,
        Action onTimelineEventTypeAuditLog,
        Action onTimelineEventTypeSyncOperation,
        Action onTimelineEventTypeHealthChanged,
        Action onTimelineEventTypeSpecChanged,
        Action onTimelineEventTypeNode,
        Action onTimelineEventTypeKargoPromotion,
        Action<string> otherwise)
    {
        if (this == TimelineEventTypeUnspecified) onTimelineEventTypeUnspecified();
        else if (this == TimelineEventTypeAuditLog) onTimelineEventTypeAuditLog();
        else if (this == TimelineEventTypeSyncOperation) onTimelineEventTypeSyncOperation();
        else if (this == TimelineEventTypeHealthChanged) onTimelineEventTypeHealthChanged();
        else if (this == TimelineEventTypeSpecChanged) onTimelineEventTypeSpecChanged();
        else if (this == TimelineEventTypeNode) onTimelineEventTypeNode();
        else if (this == TimelineEventTypeKargoPromotion) onTimelineEventTypeKargoPromotion();
        else otherwise(Value);
    }
}

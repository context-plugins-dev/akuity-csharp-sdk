using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesEventsV1EventType>))]
public sealed class AkuityTypesEventsV1EventType : OpenStringEnum<AkuityTypesEventsV1EventType>
{
    private AkuityTypesEventsV1EventType(string value) : base(value)
    {
    }

    public static readonly AkuityTypesEventsV1EventType EventTypeUnspecified = new("EVENT_TYPE_UNSPECIFIED");

    public static readonly AkuityTypesEventsV1EventType EventTypeAdded = new("EVENT_TYPE_ADDED");

    public static readonly AkuityTypesEventsV1EventType EventTypeModified = new("EVENT_TYPE_MODIFIED");

    public static readonly AkuityTypesEventsV1EventType EventTypeDeleted = new("EVENT_TYPE_DELETED");

    public TResult Match<TResult>(Func<TResult> onEventTypeUnspecified,
        Func<TResult> onEventTypeAdded,
        Func<TResult> onEventTypeModified,
        Func<TResult> onEventTypeDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EventTypeUnspecified => onEventTypeUnspecified(),
            _ when this == EventTypeAdded => onEventTypeAdded(),
            _ when this == EventTypeModified => onEventTypeModified(),
            _ when this == EventTypeDeleted => onEventTypeDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onEventTypeUnspecified,
        Action onEventTypeAdded,
        Action onEventTypeModified,
        Action onEventTypeDeleted,
        Action<string> otherwise)
    {
        if (this == EventTypeUnspecified) onEventTypeUnspecified();
        else if (this == EventTypeAdded) onEventTypeAdded();
        else if (this == EventTypeModified) onEventTypeModified();
        else if (this == EventTypeDeleted) onEventTypeDeleted();
        else otherwise(Value);
    }
}

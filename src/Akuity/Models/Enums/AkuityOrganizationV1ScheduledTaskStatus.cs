using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1ScheduledTaskStatus>))]
public sealed class AkuityOrganizationV1ScheduledTaskStatus : OpenStringEnum<AkuityOrganizationV1ScheduledTaskStatus>
{
    private AkuityOrganizationV1ScheduledTaskStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1ScheduledTaskStatus ScheduledTaskStatusUnspecified = new(
        "SCHEDULED_TASK_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1ScheduledTaskStatus ScheduledTaskStatusActive = new(
        "SCHEDULED_TASK_STATUS_ACTIVE");

    public static readonly AkuityOrganizationV1ScheduledTaskStatus ScheduledTaskStatusSuspended = new(
        "SCHEDULED_TASK_STATUS_SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onScheduledTaskStatusUnspecified,
        Func<TResult> onScheduledTaskStatusActive,
        Func<TResult> onScheduledTaskStatusSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ScheduledTaskStatusUnspecified => onScheduledTaskStatusUnspecified(),
            _ when this == ScheduledTaskStatusActive => onScheduledTaskStatusActive(),
            _ when this == ScheduledTaskStatusSuspended => onScheduledTaskStatusSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduledTaskStatusUnspecified,
        Action onScheduledTaskStatusActive,
        Action onScheduledTaskStatusSuspended,
        Action<string> otherwise)
    {
        if (this == ScheduledTaskStatusUnspecified) onScheduledTaskStatusUnspecified();
        else if (this == ScheduledTaskStatusActive) onScheduledTaskStatusActive();
        else if (this == ScheduledTaskStatusSuspended) onScheduledTaskStatusSuspended();
        else otherwise(Value);
    }
}

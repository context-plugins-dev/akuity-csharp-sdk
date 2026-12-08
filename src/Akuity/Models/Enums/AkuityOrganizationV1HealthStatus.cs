using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1HealthStatus>))]
public sealed class AkuityOrganizationV1HealthStatus : OpenStringEnum<AkuityOrganizationV1HealthStatus>
{
    private AkuityOrganizationV1HealthStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1HealthStatus HealthStatusUnspecified = new("HEALTH_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1HealthStatus HealthStatusHealthy = new("HEALTH_STATUS_HEALTHY");

    public static readonly AkuityOrganizationV1HealthStatus HealthStatusDegraded = new("HEALTH_STATUS_DEGRADED");

    public static readonly AkuityOrganizationV1HealthStatus HealthStatusMissing = new("HEALTH_STATUS_MISSING");

    public static readonly AkuityOrganizationV1HealthStatus HealthStatusUnknown = new("HEALTH_STATUS_UNKNOWN");

    public static readonly AkuityOrganizationV1HealthStatus HealthStatusProgressing = new("HEALTH_STATUS_PROGRESSING");

    public static readonly AkuityOrganizationV1HealthStatus HealthStatusSuspended = new("HEALTH_STATUS_SUSPENDED");

    public TResult Match<TResult>(Func<TResult> onHealthStatusUnspecified,
        Func<TResult> onHealthStatusHealthy,
        Func<TResult> onHealthStatusDegraded,
        Func<TResult> onHealthStatusMissing,
        Func<TResult> onHealthStatusUnknown,
        Func<TResult> onHealthStatusProgressing,
        Func<TResult> onHealthStatusSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HealthStatusUnspecified => onHealthStatusUnspecified(),
            _ when this == HealthStatusHealthy => onHealthStatusHealthy(),
            _ when this == HealthStatusDegraded => onHealthStatusDegraded(),
            _ when this == HealthStatusMissing => onHealthStatusMissing(),
            _ when this == HealthStatusUnknown => onHealthStatusUnknown(),
            _ when this == HealthStatusProgressing => onHealthStatusProgressing(),
            _ when this == HealthStatusSuspended => onHealthStatusSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthStatusUnspecified,
        Action onHealthStatusHealthy,
        Action onHealthStatusDegraded,
        Action onHealthStatusMissing,
        Action onHealthStatusUnknown,
        Action onHealthStatusProgressing,
        Action onHealthStatusSuspended,
        Action<string> otherwise)
    {
        if (this == HealthStatusUnspecified) onHealthStatusUnspecified();
        else if (this == HealthStatusHealthy) onHealthStatusHealthy();
        else if (this == HealthStatusDegraded) onHealthStatusDegraded();
        else if (this == HealthStatusMissing) onHealthStatusMissing();
        else if (this == HealthStatusUnknown) onHealthStatusUnknown();
        else if (this == HealthStatusProgressing) onHealthStatusProgressing();
        else if (this == HealthStatusSuspended) onHealthStatusSuspended();
        else otherwise(Value);
    }
}

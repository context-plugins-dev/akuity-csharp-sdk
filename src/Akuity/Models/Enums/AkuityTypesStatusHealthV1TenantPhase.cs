using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesStatusHealthV1TenantPhase>))]
public sealed class AkuityTypesStatusHealthV1TenantPhase : OpenStringEnum<AkuityTypesStatusHealthV1TenantPhase>
{
    private AkuityTypesStatusHealthV1TenantPhase(string value) : base(value)
    {
    }

    public static readonly AkuityTypesStatusHealthV1TenantPhase TenantPhaseUnspecified = new(
        "TENANT_PHASE_UNSPECIFIED");

    public static readonly AkuityTypesStatusHealthV1TenantPhase TenantPhaseHealthy = new("TENANT_PHASE_HEALTHY");

    public static readonly AkuityTypesStatusHealthV1TenantPhase TenantPhaseProgressing = new(
        "TENANT_PHASE_PROGRESSING");

    public static readonly AkuityTypesStatusHealthV1TenantPhase TenantPhaseDegraded = new("TENANT_PHASE_DEGRADED");

    public static readonly AkuityTypesStatusHealthV1TenantPhase TenantPhaseUnknown = new("TENANT_PHASE_UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onTenantPhaseUnspecified,
        Func<TResult> onTenantPhaseHealthy,
        Func<TResult> onTenantPhaseProgressing,
        Func<TResult> onTenantPhaseDegraded,
        Func<TResult> onTenantPhaseUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TenantPhaseUnspecified => onTenantPhaseUnspecified(),
            _ when this == TenantPhaseHealthy => onTenantPhaseHealthy(),
            _ when this == TenantPhaseProgressing => onTenantPhaseProgressing(),
            _ when this == TenantPhaseDegraded => onTenantPhaseDegraded(),
            _ when this == TenantPhaseUnknown => onTenantPhaseUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onTenantPhaseUnspecified,
        Action onTenantPhaseHealthy,
        Action onTenantPhaseProgressing,
        Action onTenantPhaseDegraded,
        Action onTenantPhaseUnknown,
        Action<string> otherwise)
    {
        if (this == TenantPhaseUnspecified) onTenantPhaseUnspecified();
        else if (this == TenantPhaseHealthy) onTenantPhaseHealthy();
        else if (this == TenantPhaseProgressing) onTenantPhaseProgressing();
        else if (this == TenantPhaseDegraded) onTenantPhaseDegraded();
        else if (this == TenantPhaseUnknown) onTenantPhaseUnknown();
        else otherwise(Value);
    }
}

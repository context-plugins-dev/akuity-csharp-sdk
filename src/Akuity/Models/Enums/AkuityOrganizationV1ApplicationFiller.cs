using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1ApplicationFiller>))]
public sealed class AkuityOrganizationV1ApplicationFiller : OpenStringEnum<AkuityOrganizationV1ApplicationFiller>
{
    private AkuityOrganizationV1ApplicationFiller(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1ApplicationFiller ApplicationFillerUnspecified = new(
        "APPLICATION_FILLER_UNSPECIFIED");

    public static readonly AkuityOrganizationV1ApplicationFiller ApplicationFillerHealthStatus = new(
        "APPLICATION_FILLER_HEALTH_STATUS");

    public static readonly AkuityOrganizationV1ApplicationFiller ApplicationFillerSyncStatus = new(
        "APPLICATION_FILLER_SYNC_STATUS");

    public TResult Match<TResult>(Func<TResult> onApplicationFillerUnspecified,
        Func<TResult> onApplicationFillerHealthStatus,
        Func<TResult> onApplicationFillerSyncStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplicationFillerUnspecified => onApplicationFillerUnspecified(),
            _ when this == ApplicationFillerHealthStatus => onApplicationFillerHealthStatus(),
            _ when this == ApplicationFillerSyncStatus => onApplicationFillerSyncStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicationFillerUnspecified,
        Action onApplicationFillerHealthStatus,
        Action onApplicationFillerSyncStatus,
        Action<string> otherwise)
    {
        if (this == ApplicationFillerUnspecified) onApplicationFillerUnspecified();
        else if (this == ApplicationFillerHealthStatus) onApplicationFillerHealthStatus();
        else if (this == ApplicationFillerSyncStatus) onApplicationFillerSyncStatus();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesStatusHealthV1StatusCode>))]
public sealed class AkuityTypesStatusHealthV1StatusCode : OpenStringEnum<AkuityTypesStatusHealthV1StatusCode>
{
    private AkuityTypesStatusHealthV1StatusCode(string value) : base(value)
    {
    }

    public static readonly AkuityTypesStatusHealthV1StatusCode StatusCodeUnspecified = new("STATUS_CODE_UNSPECIFIED");

    public static readonly AkuityTypesStatusHealthV1StatusCode StatusCodeHealthy = new("STATUS_CODE_HEALTHY");

    public static readonly AkuityTypesStatusHealthV1StatusCode StatusCodeProgressing = new("STATUS_CODE_PROGRESSING");

    public static readonly AkuityTypesStatusHealthV1StatusCode StatusCodeDegraded = new("STATUS_CODE_DEGRADED");

    public static readonly AkuityTypesStatusHealthV1StatusCode StatusCodeUnknown = new("STATUS_CODE_UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onStatusCodeUnspecified,
        Func<TResult> onStatusCodeHealthy,
        Func<TResult> onStatusCodeProgressing,
        Func<TResult> onStatusCodeDegraded,
        Func<TResult> onStatusCodeUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StatusCodeUnspecified => onStatusCodeUnspecified(),
            _ when this == StatusCodeHealthy => onStatusCodeHealthy(),
            _ when this == StatusCodeProgressing => onStatusCodeProgressing(),
            _ when this == StatusCodeDegraded => onStatusCodeDegraded(),
            _ when this == StatusCodeUnknown => onStatusCodeUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatusCodeUnspecified,
        Action onStatusCodeHealthy,
        Action onStatusCodeProgressing,
        Action onStatusCodeDegraded,
        Action onStatusCodeUnknown,
        Action<string> otherwise)
    {
        if (this == StatusCodeUnspecified) onStatusCodeUnspecified();
        else if (this == StatusCodeHealthy) onStatusCodeHealthy();
        else if (this == StatusCodeProgressing) onStatusCodeProgressing();
        else if (this == StatusCodeDegraded) onStatusCodeDegraded();
        else if (this == StatusCodeUnknown) onStatusCodeUnknown();
        else otherwise(Value);
    }
}

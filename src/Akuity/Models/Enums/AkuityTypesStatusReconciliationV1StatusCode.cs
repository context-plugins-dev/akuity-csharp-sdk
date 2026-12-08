using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesStatusReconciliationV1StatusCode>))]
public sealed class AkuityTypesStatusReconciliationV1StatusCode : OpenStringEnum<AkuityTypesStatusReconciliationV1StatusCode>
{
    private AkuityTypesStatusReconciliationV1StatusCode(string value) : base(value)
    {
    }

    public static readonly AkuityTypesStatusReconciliationV1StatusCode StatusCodeUnspecified = new(
        "STATUS_CODE_UNSPECIFIED");

    public static readonly AkuityTypesStatusReconciliationV1StatusCode StatusCodeSuccessful = new(
        "STATUS_CODE_SUCCESSFUL");

    public static readonly AkuityTypesStatusReconciliationV1StatusCode StatusCodeProgressing = new(
        "STATUS_CODE_PROGRESSING");

    public static readonly AkuityTypesStatusReconciliationV1StatusCode StatusCodeFailed = new("STATUS_CODE_FAILED");

    public TResult Match<TResult>(Func<TResult> onStatusCodeUnspecified,
        Func<TResult> onStatusCodeSuccessful,
        Func<TResult> onStatusCodeProgressing,
        Func<TResult> onStatusCodeFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StatusCodeUnspecified => onStatusCodeUnspecified(),
            _ when this == StatusCodeSuccessful => onStatusCodeSuccessful(),
            _ when this == StatusCodeProgressing => onStatusCodeProgressing(),
            _ when this == StatusCodeFailed => onStatusCodeFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatusCodeUnspecified,
        Action onStatusCodeSuccessful,
        Action onStatusCodeProgressing,
        Action onStatusCodeFailed,
        Action<string> otherwise)
    {
        if (this == StatusCodeUnspecified) onStatusCodeUnspecified();
        else if (this == StatusCodeSuccessful) onStatusCodeSuccessful();
        else if (this == StatusCodeProgressing) onStatusCodeProgressing();
        else if (this == StatusCodeFailed) onStatusCodeFailed();
        else otherwise(Value);
    }
}

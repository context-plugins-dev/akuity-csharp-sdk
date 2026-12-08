using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesK8SV1DeprecatedInfoSeverity>))]
public sealed class AkuityTypesK8SV1DeprecatedInfoSeverity : OpenStringEnum<AkuityTypesK8SV1DeprecatedInfoSeverity>
{
    private AkuityTypesK8SV1DeprecatedInfoSeverity(string value) : base(value)
    {
    }

    public static readonly AkuityTypesK8SV1DeprecatedInfoSeverity DeprecatedInfoSeverityUnspecified = new(
        "DEPRECATED_INFO_SEVERITY_UNSPECIFIED");

    public static readonly AkuityTypesK8SV1DeprecatedInfoSeverity DeprecatedInfoSeverityLow = new(
        "DEPRECATED_INFO_SEVERITY_LOW");

    public static readonly AkuityTypesK8SV1DeprecatedInfoSeverity DeprecatedInfoSeverityMedium = new(
        "DEPRECATED_INFO_SEVERITY_MEDIUM");

    public static readonly AkuityTypesK8SV1DeprecatedInfoSeverity DeprecatedInfoSeverityHigh = new(
        "DEPRECATED_INFO_SEVERITY_HIGH");

    public static readonly AkuityTypesK8SV1DeprecatedInfoSeverity DeprecatedInfoSeverityCritical = new(
        "DEPRECATED_INFO_SEVERITY_CRITICAL");

    public TResult Match<TResult>(Func<TResult> onDeprecatedInfoSeverityUnspecified,
        Func<TResult> onDeprecatedInfoSeverityLow,
        Func<TResult> onDeprecatedInfoSeverityMedium,
        Func<TResult> onDeprecatedInfoSeverityHigh,
        Func<TResult> onDeprecatedInfoSeverityCritical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeprecatedInfoSeverityUnspecified => onDeprecatedInfoSeverityUnspecified(),
            _ when this == DeprecatedInfoSeverityLow => onDeprecatedInfoSeverityLow(),
            _ when this == DeprecatedInfoSeverityMedium => onDeprecatedInfoSeverityMedium(),
            _ when this == DeprecatedInfoSeverityHigh => onDeprecatedInfoSeverityHigh(),
            _ when this == DeprecatedInfoSeverityCritical => onDeprecatedInfoSeverityCritical(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeprecatedInfoSeverityUnspecified,
        Action onDeprecatedInfoSeverityLow,
        Action onDeprecatedInfoSeverityMedium,
        Action onDeprecatedInfoSeverityHigh,
        Action onDeprecatedInfoSeverityCritical,
        Action<string> otherwise)
    {
        if (this == DeprecatedInfoSeverityUnspecified) onDeprecatedInfoSeverityUnspecified();
        else if (this == DeprecatedInfoSeverityLow) onDeprecatedInfoSeverityLow();
        else if (this == DeprecatedInfoSeverityMedium) onDeprecatedInfoSeverityMedium();
        else if (this == DeprecatedInfoSeverityHigh) onDeprecatedInfoSeverityHigh();
        else if (this == DeprecatedInfoSeverityCritical) onDeprecatedInfoSeverityCritical();
        else otherwise(Value);
    }
}

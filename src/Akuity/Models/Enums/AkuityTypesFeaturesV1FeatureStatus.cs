using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesFeaturesV1FeatureStatus>))]
public sealed class AkuityTypesFeaturesV1FeatureStatus : OpenStringEnum<AkuityTypesFeaturesV1FeatureStatus>
{
    private AkuityTypesFeaturesV1FeatureStatus(string value) : base(value)
    {
    }

    public static readonly AkuityTypesFeaturesV1FeatureStatus FeatureStatusUnspecified = new(
        "FEATURE_STATUS_UNSPECIFIED");

    public static readonly AkuityTypesFeaturesV1FeatureStatus FeatureStatusNotAvailable = new(
        "FEATURE_STATUS_NOT_AVAILABLE");

    public static readonly AkuityTypesFeaturesV1FeatureStatus FeatureStatusEnabled = new("FEATURE_STATUS_ENABLED");

    public static readonly AkuityTypesFeaturesV1FeatureStatus FeatureStatusDisabled = new("FEATURE_STATUS_DISABLED");

    public TResult Match<TResult>(Func<TResult> onFeatureStatusUnspecified,
        Func<TResult> onFeatureStatusNotAvailable,
        Func<TResult> onFeatureStatusEnabled,
        Func<TResult> onFeatureStatusDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FeatureStatusUnspecified => onFeatureStatusUnspecified(),
            _ when this == FeatureStatusNotAvailable => onFeatureStatusNotAvailable(),
            _ when this == FeatureStatusEnabled => onFeatureStatusEnabled(),
            _ when this == FeatureStatusDisabled => onFeatureStatusDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onFeatureStatusUnspecified,
        Action onFeatureStatusNotAvailable,
        Action onFeatureStatusEnabled,
        Action onFeatureStatusDisabled,
        Action<string> otherwise)
    {
        if (this == FeatureStatusUnspecified) onFeatureStatusUnspecified();
        else if (this == FeatureStatusNotAvailable) onFeatureStatusNotAvailable();
        else if (this == FeatureStatusEnabled) onFeatureStatusEnabled();
        else if (this == FeatureStatusDisabled) onFeatureStatusDisabled();
        else otherwise(Value);
    }
}

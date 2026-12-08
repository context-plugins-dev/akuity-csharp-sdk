using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1FillValueUnit>))]
public sealed class AkuityOrganizationV1FillValueUnit : OpenStringEnum<AkuityOrganizationV1FillValueUnit>
{
    private AkuityOrganizationV1FillValueUnit(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1FillValueUnit FillValueUnitUnspecified = new(
        "FILL_VALUE_UNIT_UNSPECIFIED");

    public static readonly AkuityOrganizationV1FillValueUnit FillValueUnitPercentage = new(
        "FILL_VALUE_UNIT_PERCENTAGE");

    public static readonly AkuityOrganizationV1FillValueUnit FillValueUnitCount = new("FILL_VALUE_UNIT_COUNT");

    public TResult Match<TResult>(Func<TResult> onFillValueUnitUnspecified,
        Func<TResult> onFillValueUnitPercentage,
        Func<TResult> onFillValueUnitCount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FillValueUnitUnspecified => onFillValueUnitUnspecified(),
            _ when this == FillValueUnitPercentage => onFillValueUnitPercentage(),
            _ when this == FillValueUnitCount => onFillValueUnitCount(),
            _ => otherwise(Value)
        };

    public void Match(Action onFillValueUnitUnspecified,
        Action onFillValueUnitPercentage,
        Action onFillValueUnitCount,
        Action<string> otherwise)
    {
        if (this == FillValueUnitUnspecified) onFillValueUnitUnspecified();
        else if (this == FillValueUnitPercentage) onFillValueUnitPercentage();
        else if (this == FillValueUnitCount) onFillValueUnitCount();
        else otherwise(Value);
    }
}

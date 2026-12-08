using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesMiscV1GroupByInterval>))]
public sealed class AkuityTypesMiscV1GroupByInterval : OpenStringEnum<AkuityTypesMiscV1GroupByInterval>
{
    private AkuityTypesMiscV1GroupByInterval(string value) : base(value)
    {
    }

    public static readonly AkuityTypesMiscV1GroupByInterval GroupByIntervalUnspecified = new(
        "GROUP_BY_INTERVAL_UNSPECIFIED");

    public static readonly AkuityTypesMiscV1GroupByInterval GroupByIntervalMinute = new("GROUP_BY_INTERVAL_MINUTE");

    public static readonly AkuityTypesMiscV1GroupByInterval GroupByIntervalHour = new("GROUP_BY_INTERVAL_HOUR");

    public static readonly AkuityTypesMiscV1GroupByInterval GroupByIntervalDay = new("GROUP_BY_INTERVAL_DAY");

    public static readonly AkuityTypesMiscV1GroupByInterval GroupByIntervalWeek = new("GROUP_BY_INTERVAL_WEEK");

    public static readonly AkuityTypesMiscV1GroupByInterval GroupByIntervalMonth = new("GROUP_BY_INTERVAL_MONTH");

    public static readonly AkuityTypesMiscV1GroupByInterval GroupByIntervalYear = new("GROUP_BY_INTERVAL_YEAR");

    public TResult Match<TResult>(Func<TResult> onGroupByIntervalUnspecified,
        Func<TResult> onGroupByIntervalMinute,
        Func<TResult> onGroupByIntervalHour,
        Func<TResult> onGroupByIntervalDay,
        Func<TResult> onGroupByIntervalWeek,
        Func<TResult> onGroupByIntervalMonth,
        Func<TResult> onGroupByIntervalYear,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GroupByIntervalUnspecified => onGroupByIntervalUnspecified(),
            _ when this == GroupByIntervalMinute => onGroupByIntervalMinute(),
            _ when this == GroupByIntervalHour => onGroupByIntervalHour(),
            _ when this == GroupByIntervalDay => onGroupByIntervalDay(),
            _ when this == GroupByIntervalWeek => onGroupByIntervalWeek(),
            _ when this == GroupByIntervalMonth => onGroupByIntervalMonth(),
            _ when this == GroupByIntervalYear => onGroupByIntervalYear(),
            _ => otherwise(Value)
        };

    public void Match(Action onGroupByIntervalUnspecified,
        Action onGroupByIntervalMinute,
        Action onGroupByIntervalHour,
        Action onGroupByIntervalDay,
        Action onGroupByIntervalWeek,
        Action onGroupByIntervalMonth,
        Action onGroupByIntervalYear,
        Action<string> otherwise)
    {
        if (this == GroupByIntervalUnspecified) onGroupByIntervalUnspecified();
        else if (this == GroupByIntervalMinute) onGroupByIntervalMinute();
        else if (this == GroupByIntervalHour) onGroupByIntervalHour();
        else if (this == GroupByIntervalDay) onGroupByIntervalDay();
        else if (this == GroupByIntervalWeek) onGroupByIntervalWeek();
        else if (this == GroupByIntervalMonth) onGroupByIntervalMonth();
        else if (this == GroupByIntervalYear) onGroupByIntervalYear();
        else otherwise(Value);
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1SyncOperationStat
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("averageMap")]
    public IReadOnlyDictionary<string, double>? AverageMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("countMap")]
    public IReadOnlyDictionary<string, long>? CountMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intervalStart")]
    public string? IntervalStart { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1SyncOperationStat? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AverageMap.ValueEquals(other.AverageMap)
            && CountMap.ValueEquals(other.CountMap)
            && IntervalStart.ValueEquals(other.IntervalStart)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AverageMap);
        hash.AddValue(CountMap);
        hash.AddValue(IntervalStart);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

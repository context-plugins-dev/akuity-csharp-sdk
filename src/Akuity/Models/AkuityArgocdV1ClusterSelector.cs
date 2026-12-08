using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ClusterSelector
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labelFilters")]
    public IReadOnlyList<AkuityArgocdV1Selector>? LabelFilters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nameFilters")]
    public IReadOnlyList<AkuityArgocdV1Selector>? NameFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ClusterSelector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LabelFilters.ValueEquals(other.LabelFilters)
            && NameFilters.ValueEquals(other.NameFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LabelFilters);
        hash.AddValue(NameFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

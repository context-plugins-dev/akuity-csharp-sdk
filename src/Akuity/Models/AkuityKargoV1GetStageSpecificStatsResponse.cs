using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1GetStageSpecificStatsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leadTimeData")]
    public IReadOnlyList<AkuityKargoV1LeadTimeData>? LeadTimeData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recoveryTimeData")]
    public IReadOnlyList<AkuityKargoV1RecoveryTimeData>? RecoveryTimeData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1GetStageSpecificStatsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LeadTimeData.ValueEquals(other.LeadTimeData)
            && RecoveryTimeData.ValueEquals(other.RecoveryTimeData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LeadTimeData);
        hash.AddValue(RecoveryTimeData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

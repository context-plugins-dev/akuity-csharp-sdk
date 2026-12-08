using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncOperationStats")]
    public IReadOnlyList<AkuityArgocdV1SyncOperationStat>? SyncOperationStats { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SyncOperationStats.ValueEquals(other.SyncOperationStats)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SyncOperationStats);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

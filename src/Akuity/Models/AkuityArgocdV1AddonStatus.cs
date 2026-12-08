using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1AddonStatus
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterCount")]
    public long? ClusterCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterOverrides")]
    public IReadOnlyDictionary<string, AkuityArgocdV1AddonHealthStatus>? ClusterOverrides
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("envOverrides")]
    public IReadOnlyDictionary<string, AkuityArgocdV1AddonHealthStatus>? EnvOverrides
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasError")]
    public bool? HasError { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("health")]
    public AkuityArgocdV1ApplicationsHealth? Health { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSourceUpdateStatus")]
    public AkuityArgocdV1SourceUpdateResult? LastSourceUpdateStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSyncCommit")]
    public string? LastSyncCommit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSyncTime")]
    public string? LastSyncTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processedGeneration")]
    public long? ProcessedGeneration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reconciliationStatus")]
    public AkuityTypesStatusReconciliationV1Status? ReconciliationStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncStatus")]
    public AkuityArgocdV1ApplicationsSyncStatus? SyncStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1AddonStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterCount.ValueEquals(other.ClusterCount)
            && ClusterOverrides.ValueEquals(other.ClusterOverrides)
            && EnvOverrides.ValueEquals(other.EnvOverrides)
            && HasError.ValueEquals(other.HasError)
            && Health.ValueEquals(other.Health)
            && LastSourceUpdateStatus.ValueEquals(other.LastSourceUpdateStatus)
            && LastSyncCommit.ValueEquals(other.LastSyncCommit)
            && LastSyncTime.ValueEquals(other.LastSyncTime)
            && ProcessedGeneration.ValueEquals(other.ProcessedGeneration)
            && ReconciliationStatus.ValueEquals(other.ReconciliationStatus)
            && SyncStatus.ValueEquals(other.SyncStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterCount);
        hash.AddValue(ClusterOverrides);
        hash.AddValue(EnvOverrides);
        hash.AddValue(HasError);
        hash.AddValue(Health);
        hash.AddValue(LastSourceUpdateStatus);
        hash.AddValue(LastSyncCommit);
        hash.AddValue(LastSyncTime);
        hash.AddValue(ProcessedGeneration);
        hash.AddValue(ReconciliationStatus);
        hash.AddValue(SyncStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

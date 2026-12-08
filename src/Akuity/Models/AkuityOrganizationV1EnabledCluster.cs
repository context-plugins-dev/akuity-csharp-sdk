using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1EnabledCluster
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterId")]
    public string? ClusterId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceName")]
    public string? InstanceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDegraded")]
    public bool? IsDegraded { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDirectCluster")]
    public bool? IsDirectCluster { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isEnabled")]
    public bool? IsEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyDictionary<string, string>? Labels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastConnectTime")]
    public string? LastConnectTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTime")]
    public string? LastRefreshTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricServerUnavailable")]
    public bool? MetricServerUnavailable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shard")]
    public string? Shard { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1EnabledCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && ClusterName.ValueEquals(other.ClusterName)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceName.ValueEquals(other.InstanceName)
            && IsDegraded.ValueEquals(other.IsDegraded)
            && IsDirectCluster.ValueEquals(other.IsDirectCluster)
            && IsEnabled.ValueEquals(other.IsEnabled)
            && Labels.ValueEquals(other.Labels)
            && LastConnectTime.ValueEquals(other.LastConnectTime)
            && LastRefreshTime.ValueEquals(other.LastRefreshTime)
            && MetricServerUnavailable.ValueEquals(other.MetricServerUnavailable)
            && Shard.ValueEquals(other.Shard)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterId);
        hash.AddValue(ClusterName);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceName);
        hash.AddValue(IsDegraded);
        hash.AddValue(IsDirectCluster);
        hash.AddValue(IsEnabled);
        hash.AddValue(Labels);
        hash.AddValue(LastConnectTime);
        hash.AddValue(LastRefreshTime);
        hash.AddValue(MetricServerUnavailable);
        hash.AddValue(Shard);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1Instance
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterCount")]
    public long? ClusterCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public AkuityArgocdV1ArgoCdConfigMap? Config { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteTime")]
    public DateTimeOffset? DeleteTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generation")]
    public long? Generation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public AkuityTypesStatusHealthV1Status? HealthStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("info")]
    public AkuityArgocdV1InstanceInfo? Info { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notIntegrationClusterCount")]
    public long? NotIntegrationClusterCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerOrganizationName")]
    public string? OwnerOrganizationName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rbacConfig")]
    public AkuityArgocdV1ArgoCdrbacConfigMap? RbacConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recentProcessedEventId")]
    public long? RecentProcessedEventId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reconciliationStatus")]
    public AkuityTypesStatusReconciliationV1Status? ReconciliationStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secrets")]
    public IReadOnlyDictionary<string, string>? Secrets
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shard")]
    public string? Shard { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spec")]
    public AkuityArgocdV1InstanceSpec? Spec { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsupportedVersion")]
    public bool? UnsupportedVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceId")]
    public string? WorkspaceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1Instance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterCount.ValueEquals(other.ClusterCount)
            && Config.ValueEquals(other.Config)
            && DeleteTime.ValueEquals(other.DeleteTime)
            && Description.ValueEquals(other.Description)
            && Generation.ValueEquals(other.Generation)
            && HealthStatus.ValueEquals(other.HealthStatus)
            && Hostname.ValueEquals(other.Hostname)
            && Id.ValueEquals(other.Id)
            && Info.ValueEquals(other.Info)
            && Name.ValueEquals(other.Name)
            && NotIntegrationClusterCount.ValueEquals(other.NotIntegrationClusterCount)
            && OwnerOrganizationName.ValueEquals(other.OwnerOrganizationName)
            && RbacConfig.ValueEquals(other.RbacConfig)
            && RecentProcessedEventId.ValueEquals(other.RecentProcessedEventId)
            && ReconciliationStatus.ValueEquals(other.ReconciliationStatus)
            && Secrets.ValueEquals(other.Secrets)
            && Shard.ValueEquals(other.Shard)
            && Spec.ValueEquals(other.Spec)
            && UnsupportedVersion.ValueEquals(other.UnsupportedVersion)
            && Version.ValueEquals(other.Version)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterCount);
        hash.AddValue(Config);
        hash.AddValue(DeleteTime);
        hash.AddValue(Description);
        hash.AddValue(Generation);
        hash.AddValue(HealthStatus);
        hash.AddValue(Hostname);
        hash.AddValue(Id);
        hash.AddValue(Info);
        hash.AddValue(Name);
        hash.AddValue(NotIntegrationClusterCount);
        hash.AddValue(OwnerOrganizationName);
        hash.AddValue(RbacConfig);
        hash.AddValue(RecentProcessedEventId);
        hash.AddValue(ReconciliationStatus);
        hash.AddValue(Secrets);
        hash.AddValue(Shard);
        hash.AddValue(Spec);
        hash.AddValue(UnsupportedVersion);
        hash.AddValue(Version);
        hash.AddValue(WorkspaceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

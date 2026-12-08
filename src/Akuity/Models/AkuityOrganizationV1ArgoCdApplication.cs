using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityOrganizationV1ArgoCdApplication
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public AkuityOrganizationV1HealthStatus? HealthStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceName")]
    public string? InstanceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncStatus")]
    public AkuityOrganizationV1SyncStatus? SyncStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ArgoCdApplication? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterName.ValueEquals(other.ClusterName)
            && Groups.ValueEquals(other.Groups)
            && HealthStatus.ValueEquals(other.HealthStatus)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceName.ValueEquals(other.InstanceName)
            && Link.ValueEquals(other.Link)
            && Name.ValueEquals(other.Name)
            && Namespace.ValueEquals(other.Namespace)
            && SyncStatus.ValueEquals(other.SyncStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterName);
        hash.AddValue(Groups);
        hash.AddValue(HealthStatus);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceName);
        hash.AddValue(Link);
        hash.AddValue(Name);
        hash.AddValue(Namespace);
        hash.AddValue(SyncStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

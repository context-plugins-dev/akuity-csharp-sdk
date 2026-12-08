using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1SetClusterMaintenanceModeRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allClusters")]
    public bool? AllClusters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterNames")]
    public IReadOnlyList<string>? ClusterNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiry")]
    public DateTimeOffset? Expiry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maintenanceMode")]
    public bool? MaintenanceMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceId")]
    public string? WorkspaceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1SetClusterMaintenanceModeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllClusters.ValueEquals(other.AllClusters)
            && ClusterNames.ValueEquals(other.ClusterNames)
            && Expiry.ValueEquals(other.Expiry)
            && InstanceId.ValueEquals(other.InstanceId)
            && MaintenanceMode.ValueEquals(other.MaintenanceMode)
            && OrganizationId.ValueEquals(other.OrganizationId)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllClusters);
        hash.AddValue(ClusterNames);
        hash.AddValue(Expiry);
        hash.AddValue(InstanceId);
        hash.AddValue(MaintenanceMode);
        hash.AddValue(OrganizationId);
        hash.AddValue(WorkspaceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1KubernetesNode
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocatedPods")]
    public string? AllocatedPods { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cri")]
    public string? Cri { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fillValue")]
    public double? FillValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceName")]
    public string? InstanceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeletVersion")]
    public string? KubeletVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usageCpu")]
    public double? UsageCpu { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usageMemory")]
    public double? UsageMemory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1KubernetesNode? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllocatedPods.ValueEquals(other.AllocatedPods)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && ClusterName.ValueEquals(other.ClusterName)
            && Cri.ValueEquals(other.Cri)
            && FillValue.ValueEquals(other.FillValue)
            && Groups.ValueEquals(other.Groups)
            && Hostname.ValueEquals(other.Hostname)
            && Id.ValueEquals(other.Id)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceName.ValueEquals(other.InstanceName)
            && KubeletVersion.ValueEquals(other.KubeletVersion)
            && Name.ValueEquals(other.Name)
            && Platform.ValueEquals(other.Platform)
            && Region.ValueEquals(other.Region)
            && UsageCpu.ValueEquals(other.UsageCpu)
            && UsageMemory.ValueEquals(other.UsageMemory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllocatedPods);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(ClusterName);
        hash.AddValue(Cri);
        hash.AddValue(FillValue);
        hash.AddValue(Groups);
        hash.AddValue(Hostname);
        hash.AddValue(Id);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceName);
        hash.AddValue(KubeletVersion);
        hash.AddValue(Name);
        hash.AddValue(Platform);
        hash.AddValue(Region);
        hash.AddValue(UsageCpu);
        hash.AddValue(UsageMemory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

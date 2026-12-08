using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1NamespaceDetail
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterId")]
    public string? ClusterId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fillValue")]
    public double? FillValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podCount")]
    public int? PodCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestCpu")]
    public double? RequestCpu { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestMemory")]
    public double? RequestMemory { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningPodCount")]
    public int? RunningPodCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usageCpu")]
    public double? UsageCpu { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usageMemory")]
    public double? UsageMemory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1NamespaceDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && FillValue.ValueEquals(other.FillValue)
            && Groups.ValueEquals(other.Groups)
            && Id.ValueEquals(other.Id)
            && InstanceId.ValueEquals(other.InstanceId)
            && Name.ValueEquals(other.Name)
            && PodCount.ValueEquals(other.PodCount)
            && RequestCpu.ValueEquals(other.RequestCpu)
            && RequestMemory.ValueEquals(other.RequestMemory)
            && RunningPodCount.ValueEquals(other.RunningPodCount)
            && UsageCpu.ValueEquals(other.UsageCpu)
            && UsageMemory.ValueEquals(other.UsageMemory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterId);
        hash.AddValue(FillValue);
        hash.AddValue(Groups);
        hash.AddValue(Id);
        hash.AddValue(InstanceId);
        hash.AddValue(Name);
        hash.AddValue(PodCount);
        hash.AddValue(RequestCpu);
        hash.AddValue(RequestMemory);
        hash.AddValue(RunningPodCount);
        hash.AddValue(UsageCpu);
        hash.AddValue(UsageMemory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

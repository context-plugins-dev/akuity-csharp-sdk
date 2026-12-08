using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1PromotionFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiatedBy")]
    public IReadOnlyList<string>? InitiatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public IReadOnlyList<string>? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceNames")]
    public IReadOnlyList<string>? InstanceNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projects")]
    public IReadOnlyList<string>? Projects { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promotionName")]
    public IReadOnlyList<string>? PromotionName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stageName")]
    public IReadOnlyList<string>? StageName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1PromotionFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndTime.ValueEquals(other.EndTime)
            && InitiatedBy.ValueEquals(other.InitiatedBy)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceNames.ValueEquals(other.InstanceNames)
            && Projects.ValueEquals(other.Projects)
            && PromotionName.ValueEquals(other.PromotionName)
            && StageName.ValueEquals(other.StageName)
            && StartTime.ValueEquals(other.StartTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndTime);
        hash.AddValue(InitiatedBy);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceNames);
        hash.AddValue(Projects);
        hash.AddValue(PromotionName);
        hash.AddValue(StageName);
        hash.AddValue(StartTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

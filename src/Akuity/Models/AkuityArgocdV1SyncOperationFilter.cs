using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1SyncOperationFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appName")]
    public IReadOnlyList<string>? AppName { get; init; }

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
    [JsonPropertyName("labels")]
    public IReadOnlyDictionary<string, string>? Labels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projects")]
    public IReadOnlyList<string>? Projects { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repo")]
    public IReadOnlyList<string>? Repo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1SyncOperationFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppName.ValueEquals(other.AppName)
            && EndTime.ValueEquals(other.EndTime)
            && InitiatedBy.ValueEquals(other.InitiatedBy)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceNames.ValueEquals(other.InstanceNames)
            && Labels.ValueEquals(other.Labels)
            && Projects.ValueEquals(other.Projects)
            && Repo.ValueEquals(other.Repo)
            && StartTime.ValueEquals(other.StartTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppName);
        hash.AddValue(EndTime);
        hash.AddValue(InitiatedBy);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceNames);
        hash.AddValue(Labels);
        hash.AddValue(Projects);
        hash.AddValue(Repo);
        hash.AddValue(StartTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

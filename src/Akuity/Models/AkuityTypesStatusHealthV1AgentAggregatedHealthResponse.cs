using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityTypesStatusHealthV1AgentAggregatedHealthResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("degraded")]
    public IReadOnlyDictionary<string, AkuityTypesStatusHealthV1AgentHealthStatus>? Degraded
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthy")]
    public IReadOnlyDictionary<string, AkuityTypesStatusHealthV1AgentHealthStatus>? Healthy
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minObservedGeneration")]
    public string? MinObservedGeneration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorityStatus")]
    public AkuityTypesStatusHealthV1TenantPhase? PriorityStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressing")]
    public IReadOnlyDictionary<string, AkuityTypesStatusHealthV1AgentHealthStatus>? Progressing
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unknown")]
    public IReadOnlyDictionary<string, AkuityTypesStatusHealthV1AgentHealthStatus>? Unknown
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityTypesStatusHealthV1AgentAggregatedHealthResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Degraded.ValueEquals(other.Degraded)
            && Healthy.ValueEquals(other.Healthy)
            && MinObservedGeneration.ValueEquals(other.MinObservedGeneration)
            && PriorityStatus.ValueEquals(other.PriorityStatus)
            && Progressing.ValueEquals(other.Progressing)
            && Unknown.ValueEquals(other.Unknown)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Degraded);
        hash.AddValue(Healthy);
        hash.AddValue(MinObservedGeneration);
        hash.AddValue(PriorityStatus);
        hash.AddValue(Progressing);
        hash.AddValue(Unknown);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

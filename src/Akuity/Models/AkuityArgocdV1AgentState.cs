using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityArgocdV1AgentState
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentIds")]
    public IReadOnlyList<string>? AgentIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentResources")]
    public AkuityArgocdV1AgentResources? AgentResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argoCdVersion")]
    public string? ArgoCdVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUserAppliedGeneration")]
    public string? LastUserAppliedGeneration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observeTime")]
    public DateTimeOffset? ObserveTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public AkuityTypesStatusHealthV1AgentAggregatedHealthResponse? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateStatus")]
    public AkuityTypesStatusReconciliationV1AgentUpdateStatus? UpdateStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1AgentState? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentIds.ValueEquals(other.AgentIds)
            && AgentResources.ValueEquals(other.AgentResources)
            && ArgoCdVersion.ValueEquals(other.ArgoCdVersion)
            && LastUserAppliedGeneration.ValueEquals(other.LastUserAppliedGeneration)
            && ObserveTime.ValueEquals(other.ObserveTime)
            && Status.ValueEquals(other.Status)
            && UpdateStatus.ValueEquals(other.UpdateStatus)
            && Version.ValueEquals(other.Version)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentIds);
        hash.AddValue(AgentResources);
        hash.AddValue(ArgoCdVersion);
        hash.AddValue(LastUserAppliedGeneration);
        hash.AddValue(ObserveTime);
        hash.AddValue(Status);
        hash.AddValue(UpdateStatus);
        hash.AddValue(Version);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

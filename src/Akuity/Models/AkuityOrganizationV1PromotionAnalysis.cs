using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1PromotionAnalysis
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitDiffUrl")]
    public string? CommitDiffUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentFreight")]
    public string? CurrentFreight { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decision")]
    public string? Decision { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finishTime")]
    public DateTimeOffset? FinishTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("freight")]
    public string? Freight { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("freightStageStatuses")]
    public IReadOnlyList<AkuityOrganizationV1FreightStageStatus>? FreightStageStatuses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("project")]
    public string? Project { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("riskLevel")]
    public string? RiskLevel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1PromotionAnalysis? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CommitDiffUrl.ValueEquals(other.CommitDiffUrl)
            && CurrentFreight.ValueEquals(other.CurrentFreight)
            && Decision.ValueEquals(other.Decision)
            && FinishTime.ValueEquals(other.FinishTime)
            && Freight.ValueEquals(other.Freight)
            && FreightStageStatuses.ValueEquals(other.FreightStageStatuses)
            && InstanceId.ValueEquals(other.InstanceId)
            && Project.ValueEquals(other.Project)
            && RiskLevel.ValueEquals(other.RiskLevel)
            && Stage.ValueEquals(other.Stage)
            && Summary.ValueEquals(other.Summary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CommitDiffUrl);
        hash.AddValue(CurrentFreight);
        hash.AddValue(Decision);
        hash.AddValue(FinishTime);
        hash.AddValue(Freight);
        hash.AddValue(FreightStageStatuses);
        hash.AddValue(InstanceId);
        hash.AddValue(Project);
        hash.AddValue(RiskLevel);
        hash.AddValue(Stage);
        hash.AddValue(Summary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

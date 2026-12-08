using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1CreateAiConversationRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contexts")]
    public IReadOnlyList<AkuityOrganizationV1AiMessageContext>? Contexts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incident")]
    public bool? Incident { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoInstanceId")]
    public string? KargoInstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoPromotionAnalysis")]
    public AkuityOrganizationV1KargoPromotionAnalysis? KargoPromotionAnalysis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledTask")]
    public AkuityOrganizationV1ScheduledTask? ScheduledTask { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1CreateAiConversationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Contexts.ValueEquals(other.Contexts)
            && Incident.ValueEquals(other.Incident)
            && InstanceId.ValueEquals(other.InstanceId)
            && KargoInstanceId.ValueEquals(other.KargoInstanceId)
            && KargoPromotionAnalysis.ValueEquals(other.KargoPromotionAnalysis)
            && OrganizationId.ValueEquals(other.OrganizationId)
            && ScheduledTask.ValueEquals(other.ScheduledTask)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Contexts);
        hash.AddValue(Incident);
        hash.AddValue(InstanceId);
        hash.AddValue(KargoInstanceId);
        hash.AddValue(KargoPromotionAnalysis);
        hash.AddValue(OrganizationId);
        hash.AddValue(ScheduledTask);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

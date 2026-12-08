using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1UpdateAiConversationRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contexts")]
    public IReadOnlyList<AkuityOrganizationV1AiMessageContext>? Contexts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incident")]
    public AkuityOrganizationV1IncidentConfig? Incident { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoInstanceId")]
    public string? KargoInstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("public")]
    public bool? Public { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledTask")]
    public AkuityOrganizationV1ScheduledTask? ScheduledTask { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1UpdateAiConversationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Contexts.ValueEquals(other.Contexts)
            && Id.ValueEquals(other.Id)
            && Incident.ValueEquals(other.Incident)
            && InstanceId.ValueEquals(other.InstanceId)
            && KargoInstanceId.ValueEquals(other.KargoInstanceId)
            && OrganizationId.ValueEquals(other.OrganizationId)
            && Public.ValueEquals(other.Public)
            && ScheduledTask.ValueEquals(other.ScheduledTask)
            && Title.ValueEquals(other.Title)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Contexts);
        hash.AddValue(Id);
        hash.AddValue(Incident);
        hash.AddValue(InstanceId);
        hash.AddValue(KargoInstanceId);
        hash.AddValue(OrganizationId);
        hash.AddValue(Public);
        hash.AddValue(ScheduledTask);
        hash.AddValue(Title);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

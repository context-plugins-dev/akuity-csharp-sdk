using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1AiConversation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contexts")]
    public IReadOnlyList<AkuityOrganizationV1AiMessageContext>? Contexts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createTime")]
    public DateTimeOffset? CreateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feedbacks")]
    public IReadOnlyList<string>? Feedbacks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasUserInteractions")]
    public bool? HasUserInteractions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incident")]
    public AkuityOrganizationV1Incident? Incident { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoInstanceId")]
    public string? KargoInstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdateTime")]
    public DateTimeOffset? LastUpdateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messages")]
    public IReadOnlyList<AkuityOrganizationV1AiMessage>? Messages { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownedByMe")]
    public bool? OwnedByMe { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processing")]
    public bool? Processing { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processingError")]
    public string? ProcessingError { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processingErrorIsFatal")]
    public bool? ProcessingErrorIsFatal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promotionAnalysis")]
    public AkuityOrganizationV1PromotionAnalysis? PromotionAnalysis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("public")]
    public bool? Public { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runbooks")]
    public IReadOnlyList<AkuityOrganizationV1AiMessageRunbook>? Runbooks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledTask")]
    public AkuityOrganizationV1ScheduledTask? ScheduledTask { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slackInfo")]
    public AkuityOrganizationV1SlackInfo? SlackInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suspended")]
    public bool? Suspended { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1AiConversation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Contexts.ValueEquals(other.Contexts)
            && CreateTime.ValueEquals(other.CreateTime)
            && Feedbacks.ValueEquals(other.Feedbacks)
            && HasUserInteractions.ValueEquals(other.HasUserInteractions)
            && Id.ValueEquals(other.Id)
            && Incident.ValueEquals(other.Incident)
            && InstanceId.ValueEquals(other.InstanceId)
            && KargoInstanceId.ValueEquals(other.KargoInstanceId)
            && LastUpdateTime.ValueEquals(other.LastUpdateTime)
            && Messages.ValueEquals(other.Messages)
            && OwnedByMe.ValueEquals(other.OwnedByMe)
            && Processing.ValueEquals(other.Processing)
            && ProcessingError.ValueEquals(other.ProcessingError)
            && ProcessingErrorIsFatal.ValueEquals(other.ProcessingErrorIsFatal)
            && PromotionAnalysis.ValueEquals(other.PromotionAnalysis)
            && Public.ValueEquals(other.Public)
            && Runbooks.ValueEquals(other.Runbooks)
            && ScheduledTask.ValueEquals(other.ScheduledTask)
            && SlackInfo.ValueEquals(other.SlackInfo)
            && Suspended.ValueEquals(other.Suspended)
            && Title.ValueEquals(other.Title)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Contexts);
        hash.AddValue(CreateTime);
        hash.AddValue(Feedbacks);
        hash.AddValue(HasUserInteractions);
        hash.AddValue(Id);
        hash.AddValue(Incident);
        hash.AddValue(InstanceId);
        hash.AddValue(KargoInstanceId);
        hash.AddValue(LastUpdateTime);
        hash.AddValue(Messages);
        hash.AddValue(OwnedByMe);
        hash.AddValue(Processing);
        hash.AddValue(ProcessingError);
        hash.AddValue(ProcessingErrorIsFatal);
        hash.AddValue(PromotionAnalysis);
        hash.AddValue(Public);
        hash.AddValue(Runbooks);
        hash.AddValue(ScheduledTask);
        hash.AddValue(SlackInfo);
        hash.AddValue(Suspended);
        hash.AddValue(Title);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

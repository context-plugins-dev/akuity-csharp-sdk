using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1AiMessage
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalContent")]
    public IReadOnlyList<AkuityOrganizationV1AiMessageAdditionalContent>? AdditionalContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createTime")]
    public DateTimeOffset? CreateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isScheduledTaskReport")]
    public bool? IsScheduledTaskReport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isUseful")]
    public bool? IsUseful { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownedByMe")]
    public bool? OwnedByMe { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("role")]
    public string? Role { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("steps")]
    public IReadOnlyList<AkuityOrganizationV1AiConversationStep>? Steps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suggestedChanges")]
    public IReadOnlyList<AkuityOrganizationV1AiSuggestedChange>? SuggestedChanges { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thinkingProcess")]
    public string? ThinkingProcess { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1AiMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdditionalContent.ValueEquals(other.AdditionalContent)
            && Content.ValueEquals(other.Content)
            && CreateTime.ValueEquals(other.CreateTime)
            && Id.ValueEquals(other.Id)
            && IsScheduledTaskReport.ValueEquals(other.IsScheduledTaskReport)
            && IsUseful.ValueEquals(other.IsUseful)
            && OwnedByMe.ValueEquals(other.OwnedByMe)
            && Role.ValueEquals(other.Role)
            && Steps.ValueEquals(other.Steps)
            && SuggestedChanges.ValueEquals(other.SuggestedChanges)
            && ThinkingProcess.ValueEquals(other.ThinkingProcess)
            && Username.ValueEquals(other.Username)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdditionalContent);
        hash.AddValue(Content);
        hash.AddValue(CreateTime);
        hash.AddValue(Id);
        hash.AddValue(IsScheduledTaskReport);
        hash.AddValue(IsUseful);
        hash.AddValue(OwnedByMe);
        hash.AddValue(Role);
        hash.AddValue(Steps);
        hash.AddValue(SuggestedChanges);
        hash.AddValue(ThinkingProcess);
        hash.AddValue(Username);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

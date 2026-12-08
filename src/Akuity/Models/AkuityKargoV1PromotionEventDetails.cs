using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1PromotionEventDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("freightAlias")]
    public string? FreightAlias { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("freightCreationTime")]
    public string? FreightCreationTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("freightName")]
    public string? FreightName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiatedBy")]
    public AkuityKargoV1OperationInitiator? InitiatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("miscellaneous")]
    public IReadOnlyDictionary<string, JsonElement>? Miscellaneous
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("project")]
    public string? Project { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promotionStatus")]
    public string? PromotionStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationEndTime")]
    public string? VerificationEndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationStartTime")]
    public string? VerificationStartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verificationStatus")]
    public string? VerificationStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1PromotionEventDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FreightAlias.ValueEquals(other.FreightAlias)
            && FreightCreationTime.ValueEquals(other.FreightCreationTime)
            && FreightName.ValueEquals(other.FreightName)
            && InitiatedBy.ValueEquals(other.InitiatedBy)
            && Miscellaneous.ValueEquals(other.Miscellaneous)
            && Project.ValueEquals(other.Project)
            && PromotionStatus.ValueEquals(other.PromotionStatus)
            && Stage.ValueEquals(other.Stage)
            && VerificationEndTime.ValueEquals(other.VerificationEndTime)
            && VerificationStartTime.ValueEquals(other.VerificationStartTime)
            && VerificationStatus.ValueEquals(other.VerificationStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FreightAlias);
        hash.AddValue(FreightCreationTime);
        hash.AddValue(FreightName);
        hash.AddValue(InitiatedBy);
        hash.AddValue(Miscellaneous);
        hash.AddValue(Project);
        hash.AddValue(PromotionStatus);
        hash.AddValue(Stage);
        hash.AddValue(VerificationEndTime);
        hash.AddValue(VerificationStartTime);
        hash.AddValue(VerificationStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

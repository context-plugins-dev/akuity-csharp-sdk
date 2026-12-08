using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1AkuityIntelligenceExtension
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aiSupportEngineerEnabled")]
    public bool? AiSupportEngineerEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedGroups")]
    public IReadOnlyList<string>? AllowedGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedUsernames")]
    public IReadOnlyList<string>? AllowedUsernames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelVersion")]
    public string? ModelVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1AkuityIntelligenceExtension? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AiSupportEngineerEnabled.ValueEquals(other.AiSupportEngineerEnabled)
            && AllowedGroups.ValueEquals(other.AllowedGroups)
            && AllowedUsernames.ValueEquals(other.AllowedUsernames)
            && Enabled.ValueEquals(other.Enabled)
            && ModelVersion.ValueEquals(other.ModelVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AiSupportEngineerEnabled);
        hash.AddValue(AllowedGroups);
        hash.AddValue(AllowedUsernames);
        hash.AddValue(Enabled);
        hash.AddValue(ModelVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

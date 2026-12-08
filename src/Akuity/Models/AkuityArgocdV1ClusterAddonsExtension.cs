using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ClusterAddonsExtension
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedGroups")]
    public IReadOnlyList<string>? AllowedGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedUsernames")]
    public IReadOnlyList<string>? AllowedUsernames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ClusterAddonsExtension? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedGroups.ValueEquals(other.AllowedGroups)
            && AllowedUsernames.ValueEquals(other.AllowedUsernames)
            && Enabled.ValueEquals(other.Enabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedGroups);
        hash.AddValue(AllowedUsernames);
        hash.AddValue(Enabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

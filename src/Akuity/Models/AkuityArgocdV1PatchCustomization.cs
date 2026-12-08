using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1PatchCustomization
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterSelector")]
    public AkuityArgocdV1ClusterSelector? ClusterSelector { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("patch")]
    public IReadOnlyDictionary<string, JsonElement>? Patch
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1PatchCustomization? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterSelector.ValueEquals(other.ClusterSelector)
            && Description.ValueEquals(other.Description)
            && Patch.ValueEquals(other.Patch)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterSelector);
        hash.AddValue(Description);
        hash.AddValue(Patch);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

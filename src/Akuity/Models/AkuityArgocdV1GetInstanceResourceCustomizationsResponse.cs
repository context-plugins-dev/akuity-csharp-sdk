using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1GetInstanceResourceCustomizationsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignoreResourceUpdatesEnabled")]
    public bool? IgnoreResourceUpdatesEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceCustomizations")]
    public IReadOnlyList<AkuityArgocdV1ResourceCustomizationConfig>? ResourceCustomizations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1GetInstanceResourceCustomizationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IgnoreResourceUpdatesEnabled.ValueEquals(other.IgnoreResourceUpdatesEnabled)
            && ResourceCustomizations.ValueEquals(other.ResourceCustomizations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IgnoreResourceUpdatesEnabled);
        hash.AddValue(ResourceCustomizations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

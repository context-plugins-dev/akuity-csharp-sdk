using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1SourceInfo
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterOverrides")]
    public IReadOnlyDictionary<string, AkuityArgocdV1ManifestSource>? ClusterOverrides
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultManifest")]
    public AkuityArgocdV1ManifestSource? DefaultManifest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("envOverrides")]
    public IReadOnlyDictionary<string, AkuityArgocdV1ManifestSource>? EnvOverrides
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1SourceInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterOverrides.ValueEquals(other.ClusterOverrides)
            && DefaultManifest.ValueEquals(other.DefaultManifest)
            && EnvOverrides.ValueEquals(other.EnvOverrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterOverrides);
        hash.AddValue(DefaultManifest);
        hash.AddValue(EnvOverrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityArgocdV1ManagedSecret
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedClusters")]
    public IReadOnlyList<string>? AllowedClusters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterSelector")]
    public AkuityArgocdV1ObjectSelector? ClusterSelector { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyDictionary<string, string>? Labels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretKeys")]
    public IReadOnlyList<string>? SecretKeys { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public AkuityArgocdV1ManagedSecretType? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ManagedSecret? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedClusters.ValueEquals(other.AllowedClusters)
            && ClusterSelector.ValueEquals(other.ClusterSelector)
            && Labels.ValueEquals(other.Labels)
            && Name.ValueEquals(other.Name)
            && SecretKeys.ValueEquals(other.SecretKeys)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedClusters);
        hash.AddValue(ClusterSelector);
        hash.AddValue(Labels);
        hash.AddValue(Name);
        hash.AddValue(SecretKeys);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

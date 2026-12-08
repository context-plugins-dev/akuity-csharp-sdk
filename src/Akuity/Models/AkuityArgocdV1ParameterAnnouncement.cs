using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ParameterAnnouncement
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("array")]
    public IReadOnlyList<string>? Array { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collectionType")]
    public string? CollectionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("itemType")]
    public string? ItemType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("map")]
    public IReadOnlyDictionary<string, string>? Map
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("required")]
    public bool? Required { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("string")]
    public string? String { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tooltip")]
    public string? Tooltip { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ParameterAnnouncement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Array.ValueEquals(other.Array)
            && CollectionType.ValueEquals(other.CollectionType)
            && ItemType.ValueEquals(other.ItemType)
            && Map.ValueEquals(other.Map)
            && Name.ValueEquals(other.Name)
            && Required.ValueEquals(other.Required)
            && String.ValueEquals(other.String)
            && Title.ValueEquals(other.Title)
            && Tooltip.ValueEquals(other.Tooltip)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Array);
        hash.AddValue(CollectionType);
        hash.AddValue(ItemType);
        hash.AddValue(Map);
        hash.AddValue(Name);
        hash.AddValue(Required);
        hash.AddValue(String);
        hash.AddValue(Title);
        hash.AddValue(Tooltip);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

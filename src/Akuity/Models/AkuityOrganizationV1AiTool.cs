using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1AiTool
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availabilityRequirements")]
    public IReadOnlyList<string>? AvailabilityRequirements { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mutable")]
    public bool? Mutable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1AiTool? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityRequirements.ValueEquals(other.AvailabilityRequirements)
            && Description.ValueEquals(other.Description)
            && DisplayName.ValueEquals(other.DisplayName)
            && Mutable.ValueEquals(other.Mutable)
            && Name.ValueEquals(other.Name)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityRequirements);
        hash.AddValue(Description);
        hash.AddValue(DisplayName);
        hash.AddValue(Mutable);
        hash.AddValue(Name);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

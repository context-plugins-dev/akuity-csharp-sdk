using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fillValueUnit")]
    public AkuityOrganizationV1FillValueUnit? FillValueUnit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxFillValue")]
    public double? MaxFillValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minFillValue")]
    public double? MinFillValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespacesDetails")]
    public IReadOnlyList<AkuityOrganizationV1NamespaceDetail>? NamespacesDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FillValueUnit.ValueEquals(other.FillValueUnit)
            && MaxFillValue.ValueEquals(other.MaxFillValue)
            && MinFillValue.ValueEquals(other.MinFillValue)
            && NamespacesDetails.ValueEquals(other.NamespacesDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FillValueUnit);
        hash.AddValue(MaxFillValue);
        hash.AddValue(MinFillValue);
        hash.AddValue(NamespacesDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

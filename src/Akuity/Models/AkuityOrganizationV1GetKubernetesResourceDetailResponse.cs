using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1GetKubernetesResourceDetailResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("childTypes")]
    public IReadOnlyList<AkuityTypesK8SV1ResourceType>? ChildTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerInfo")]
    public IReadOnlyList<AkuityOrganizationV1ResourceReferenceInfo>? OwnerInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podInfo")]
    public IReadOnlyList<AkuityOrganizationV1PodInfo>? PodInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resource")]
    public AkuityOrganizationV1ClusterResource? Resource { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1GetKubernetesResourceDetailResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChildTypes.ValueEquals(other.ChildTypes)
            && OwnerInfo.ValueEquals(other.OwnerInfo)
            && PodInfo.ValueEquals(other.PodInfo)
            && Resource.ValueEquals(other.Resource)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChildTypes);
        hash.AddValue(OwnerInfo);
        hash.AddValue(PodInfo);
        hash.AddValue(Resource);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

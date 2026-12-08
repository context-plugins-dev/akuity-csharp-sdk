using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityTypesK8SV1ResourceType
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public AkuityTypesK8SV1ResourceCategory? Category { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterScoped")]
    public bool? ClusterScoped { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("columns")]
    public IReadOnlyList<AkuityTypesK8SV1ColumnInfo>? Columns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deprecatedInfo")]
    public AkuityTypesK8SV1DeprecatedInfo? DeprecatedInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupVersionKind")]
    public AkuityTypesK8SV1GroupVersionKind? GroupVersionKind { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityTypesK8SV1ResourceType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Category.ValueEquals(other.Category)
            && ClusterScoped.ValueEquals(other.ClusterScoped)
            && Columns.ValueEquals(other.Columns)
            && DeprecatedInfo.ValueEquals(other.DeprecatedInfo)
            && GroupVersionKind.ValueEquals(other.GroupVersionKind)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Category);
        hash.AddValue(ClusterScoped);
        hash.AddValue(Columns);
        hash.AddValue(DeprecatedInfo);
        hash.AddValue(GroupVersionKind);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

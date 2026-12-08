using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityOrganizationV1ClusterResource
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("annotations")]
    public IReadOnlyDictionary<string, string>? Annotations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdApplicationInfo")]
    public AkuityOrganizationV1ArgoCdApplicationInfo? ArgocdApplicationInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public AkuityTypesK8SV1ResourceCategory? Category { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterId")]
    public string? ClusterId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("columns")]
    public IReadOnlyDictionary<string, string>? Columns
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createTime")]
    public string? CreateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteTime")]
    public string? DeleteTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deprecatedInfo")]
    public AkuityTypesK8SV1DeprecatedInfo? DeprecatedInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasChildObjects")]
    public bool? HasChildObjects { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public string? Kind { get; init; }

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
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerId")]
    public string? OwnerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceResources")]
    public IReadOnlyList<string>? ReferenceResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uid")]
    public string? Uid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ClusterResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Annotations.ValueEquals(other.Annotations)
            && ArgocdApplicationInfo.ValueEquals(other.ArgocdApplicationInfo)
            && Category.ValueEquals(other.Category)
            && ClusterId.ValueEquals(other.ClusterId)
            && Columns.ValueEquals(other.Columns)
            && CreateTime.ValueEquals(other.CreateTime)
            && DeleteTime.ValueEquals(other.DeleteTime)
            && DeprecatedInfo.ValueEquals(other.DeprecatedInfo)
            && Group.ValueEquals(other.Group)
            && HasChildObjects.ValueEquals(other.HasChildObjects)
            && InstanceId.ValueEquals(other.InstanceId)
            && Kind.ValueEquals(other.Kind)
            && Labels.ValueEquals(other.Labels)
            && Name.ValueEquals(other.Name)
            && Namespace.ValueEquals(other.Namespace)
            && OwnerId.ValueEquals(other.OwnerId)
            && ReferenceResources.ValueEquals(other.ReferenceResources)
            && Uid.ValueEquals(other.Uid)
            && Version.ValueEquals(other.Version)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Annotations);
        hash.AddValue(ArgocdApplicationInfo);
        hash.AddValue(Category);
        hash.AddValue(ClusterId);
        hash.AddValue(Columns);
        hash.AddValue(CreateTime);
        hash.AddValue(DeleteTime);
        hash.AddValue(DeprecatedInfo);
        hash.AddValue(Group);
        hash.AddValue(HasChildObjects);
        hash.AddValue(InstanceId);
        hash.AddValue(Kind);
        hash.AddValue(Labels);
        hash.AddValue(Name);
        hash.AddValue(Namespace);
        hash.AddValue(OwnerId);
        hash.AddValue(ReferenceResources);
        hash.AddValue(Uid);
        hash.AddValue(Version);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

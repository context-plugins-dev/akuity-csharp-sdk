using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityOrganizationV1AiToolPolicyTarget
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionArgs")]
    public string? ActionArgs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionName")]
    public string? ActionName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionType")]
    public AkuityOrganizationV1AiToolPolicyActionType? ActionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdApplications")]
    public IReadOnlyList<string>? ArgocdApplications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusters")]
    public IReadOnlyList<string>? Clusters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k8sNamespaces")]
    public IReadOnlyList<string>? K8SNamespaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoProjects")]
    public IReadOnlyList<string>? KargoProjects { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runbooks")]
    public IReadOnlyList<string>? Runbooks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1AiToolPolicyTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionArgs.ValueEquals(other.ActionArgs)
            && ActionName.ValueEquals(other.ActionName)
            && ActionType.ValueEquals(other.ActionType)
            && ArgocdApplications.ValueEquals(other.ArgocdApplications)
            && Clusters.ValueEquals(other.Clusters)
            && K8SNamespaces.ValueEquals(other.K8SNamespaces)
            && KargoProjects.ValueEquals(other.KargoProjects)
            && Runbooks.ValueEquals(other.Runbooks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionArgs);
        hash.AddValue(ActionName);
        hash.AddValue(ActionType);
        hash.AddValue(ArgocdApplications);
        hash.AddValue(Clusters);
        hash.AddValue(K8SNamespaces);
        hash.AddValue(KargoProjects);
        hash.AddValue(Runbooks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

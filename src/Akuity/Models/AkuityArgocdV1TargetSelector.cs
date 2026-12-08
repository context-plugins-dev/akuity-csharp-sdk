using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1TargetSelector
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdApplications")]
    public IReadOnlyList<string>? ArgocdApplications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusters")]
    public IReadOnlyList<string>? Clusters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("degradedFor")]
    public string? DegradedFor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k8sNamespaces")]
    public IReadOnlyList<string>? K8SNamespaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1TargetSelector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ArgocdApplications.ValueEquals(other.ArgocdApplications)
            && Clusters.ValueEquals(other.Clusters)
            && DegradedFor.ValueEquals(other.DegradedFor)
            && K8SNamespaces.ValueEquals(other.K8SNamespaces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ArgocdApplications);
        hash.AddValue(Clusters);
        hash.AddValue(DegradedFor);
        hash.AddValue(K8SNamespaces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

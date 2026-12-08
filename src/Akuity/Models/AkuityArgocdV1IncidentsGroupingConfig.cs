using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1IncidentsGroupingConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdApplicationNames")]
    public IReadOnlyList<string>? ArgocdApplicationNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k8sNamespaces")]
    public IReadOnlyList<string>? K8SNamespaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1IncidentsGroupingConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ArgocdApplicationNames.ValueEquals(other.ArgocdApplicationNames)
            && K8SNamespaces.ValueEquals(other.K8SNamespaces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ArgocdApplicationNames);
        hash.AddValue(K8SNamespaces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

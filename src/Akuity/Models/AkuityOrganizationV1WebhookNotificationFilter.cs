using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1WebhookNotificationFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdClusterNames")]
    public IReadOnlyList<string>? ArgocdClusterNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdInstanceNames")]
    public IReadOnlyList<string>? ArgocdInstanceNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("events")]
    public IReadOnlyList<string>? Events { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterArgocdClusterNames")]
    public bool? FilterArgocdClusterNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterArgocdInstanceNames")]
    public bool? FilterArgocdInstanceNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterKargoAgentNames")]
    public bool? FilterKargoAgentNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterKargoInstanceNames")]
    public bool? FilterKargoInstanceNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoAgentNames")]
    public IReadOnlyList<string>? KargoAgentNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoInstanceNames")]
    public IReadOnlyList<string>? KargoInstanceNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1WebhookNotificationFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ArgocdClusterNames.ValueEquals(other.ArgocdClusterNames)
            && ArgocdInstanceNames.ValueEquals(other.ArgocdInstanceNames)
            && Events.ValueEquals(other.Events)
            && FilterArgocdClusterNames.ValueEquals(other.FilterArgocdClusterNames)
            && FilterArgocdInstanceNames.ValueEquals(other.FilterArgocdInstanceNames)
            && FilterKargoAgentNames.ValueEquals(other.FilterKargoAgentNames)
            && FilterKargoInstanceNames.ValueEquals(other.FilterKargoInstanceNames)
            && KargoAgentNames.ValueEquals(other.KargoAgentNames)
            && KargoInstanceNames.ValueEquals(other.KargoInstanceNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ArgocdClusterNames);
        hash.AddValue(ArgocdInstanceNames);
        hash.AddValue(Events);
        hash.AddValue(FilterArgocdClusterNames);
        hash.AddValue(FilterArgocdInstanceNames);
        hash.AddValue(FilterKargoAgentNames);
        hash.AddValue(FilterKargoInstanceNames);
        hash.AddValue(KargoAgentNames);
        hash.AddValue(KargoInstanceNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

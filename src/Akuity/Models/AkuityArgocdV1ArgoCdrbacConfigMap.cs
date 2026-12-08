using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ArgoCdrbacConfigMap
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultPolicy")]
    public string? DefaultPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overlayPolicies")]
    public IReadOnlyList<AkuityArgocdV1OverlayPolicy>? OverlayPolicies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyCsv")]
    public string? PolicyCsv { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopes")]
    public IReadOnlyList<string>? Scopes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ArgoCdrbacConfigMap? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultPolicy.ValueEquals(other.DefaultPolicy)
            && OverlayPolicies.ValueEquals(other.OverlayPolicies)
            && PolicyCsv.ValueEquals(other.PolicyCsv)
            && Scopes.ValueEquals(other.Scopes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultPolicy);
        hash.AddValue(OverlayPolicies);
        hash.AddValue(PolicyCsv);
        hash.AddValue(Scopes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1OktaSsoOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientSecret")]
    public string? ClientSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainAlias")]
    public string? DomainAlias { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainAliases")]
    public IReadOnlyList<string>? DomainAliases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oktaDomain")]
    public string? OktaDomain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1OktaSsoOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && ClientSecret.ValueEquals(other.ClientSecret)
            && DomainAlias.ValueEquals(other.DomainAlias)
            && DomainAliases.ValueEquals(other.DomainAliases)
            && OktaDomain.ValueEquals(other.OktaDomain)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(ClientSecret);
        hash.AddValue(DomainAlias);
        hash.AddValue(DomainAliases);
        hash.AddValue(OktaDomain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

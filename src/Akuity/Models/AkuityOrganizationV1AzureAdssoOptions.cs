using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1AzureAdssoOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("azureAdDomain")]
    public string? AzureAdDomain { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1AzureAdssoOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AzureAdDomain.ValueEquals(other.AzureAdDomain)
            && ClientId.ValueEquals(other.ClientId)
            && ClientSecret.ValueEquals(other.ClientSecret)
            && DomainAlias.ValueEquals(other.DomainAlias)
            && DomainAliases.ValueEquals(other.DomainAliases)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AzureAdDomain);
        hash.AddValue(ClientId);
        hash.AddValue(ClientSecret);
        hash.AddValue(DomainAlias);
        hash.AddValue(DomainAliases);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

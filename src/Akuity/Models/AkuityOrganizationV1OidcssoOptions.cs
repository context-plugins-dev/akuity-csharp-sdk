using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1OidcssoOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("back")]
    public AkuityOrganizationV1OidcssoBackChannel? Back { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discoveryUrl")]
    public string? DiscoveryUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainAliases")]
    public IReadOnlyList<string>? DomainAliases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("front")]
    public AkuityOrganizationV1OidcssoFrontChannel? Front { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupsScopeEnabled")]
    public bool? GroupsScopeEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopes")]
    public IReadOnlyList<string>? Scopes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1OidcssoOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Back.ValueEquals(other.Back)
            && ClientId.ValueEquals(other.ClientId)
            && DiscoveryUrl.ValueEquals(other.DiscoveryUrl)
            && Domain.ValueEquals(other.Domain)
            && DomainAliases.ValueEquals(other.DomainAliases)
            && Front.ValueEquals(other.Front)
            && GroupsScopeEnabled.ValueEquals(other.GroupsScopeEnabled)
            && Scopes.ValueEquals(other.Scopes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Back);
        hash.AddValue(ClientId);
        hash.AddValue(DiscoveryUrl);
        hash.AddValue(Domain);
        hash.AddValue(DomainAliases);
        hash.AddValue(Front);
        hash.AddValue(GroupsScopeEnabled);
        hash.AddValue(Scopes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

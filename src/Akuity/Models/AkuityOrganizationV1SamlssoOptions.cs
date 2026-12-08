using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1SamlssoOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectionDetails")]
    public AkuityOrganizationV1SamlssoConnectionDetails? ConnectionDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainAliases")]
    public IReadOnlyList<string>? DomainAliases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataXml")]
    public string? MetadataXml { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1SamlssoOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectionDetails.ValueEquals(other.ConnectionDetails)
            && Domain.ValueEquals(other.Domain)
            && DomainAliases.ValueEquals(other.DomainAliases)
            && MetadataXml.ValueEquals(other.MetadataXml)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectionDetails);
        hash.AddValue(Domain);
        hash.AddValue(DomainAliases);
        hash.AddValue(MetadataXml);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

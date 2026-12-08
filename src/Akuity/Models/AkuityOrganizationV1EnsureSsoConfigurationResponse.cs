using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1EnsureSsoConfigurationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoAddMember")]
    public bool? AutoAddMember { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("azureAd")]
    public AkuityOrganizationV1AzureAdssoOptions? AzureAd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enforceSso")]
    public bool? EnforceSso { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("googleWorkspace")]
    public AkuityOrganizationV1GoogleWorkspaceSsoOptions? GoogleWorkspace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupClaims")]
    public IReadOnlyList<string>? GroupClaims { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oidc")]
    public AkuityOrganizationV1OidcssoOptions? Oidc { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("okta")]
    public AkuityOrganizationV1OktaSsoOptions? Okta { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("saml")]
    public AkuityOrganizationV1SamlssoOptions? Saml { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1EnsureSsoConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoAddMember.ValueEquals(other.AutoAddMember)
            && AzureAd.ValueEquals(other.AzureAd)
            && EnforceSso.ValueEquals(other.EnforceSso)
            && GoogleWorkspace.ValueEquals(other.GoogleWorkspace)
            && GroupClaims.ValueEquals(other.GroupClaims)
            && Oidc.ValueEquals(other.Oidc)
            && Okta.ValueEquals(other.Okta)
            && Saml.ValueEquals(other.Saml)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoAddMember);
        hash.AddValue(AzureAd);
        hash.AddValue(EnforceSso);
        hash.AddValue(GoogleWorkspace);
        hash.AddValue(GroupClaims);
        hash.AddValue(Oidc);
        hash.AddValue(Okta);
        hash.AddValue(Saml);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

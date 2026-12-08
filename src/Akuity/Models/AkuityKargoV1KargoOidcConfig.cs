using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1KargoOidcConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalScopes")]
    public IReadOnlyList<string>? AdditionalScopes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adminAccount")]
    public AkuityKargoV1KargoPredefinedAccountData? AdminAccount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cliClientId")]
    public string? CliClientId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dexConfig")]
    public string? DexConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dexConfigSecret")]
    public IReadOnlyDictionary<string, AkuityKargoV1KargoOidcConfigValue>? DexConfigSecret
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dexEnabled")]
    public bool? DexEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerUrl")]
    public string? IssuerUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectCreatorAccount")]
    public AkuityKargoV1KargoPredefinedAccountData? ProjectCreatorAccount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAccount")]
    public AkuityKargoV1KargoPredefinedAccountData? UserAccount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("viewerAccount")]
    public AkuityKargoV1KargoPredefinedAccountData? ViewerAccount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1KargoOidcConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdditionalScopes.ValueEquals(other.AdditionalScopes)
            && AdminAccount.ValueEquals(other.AdminAccount)
            && CliClientId.ValueEquals(other.CliClientId)
            && ClientId.ValueEquals(other.ClientId)
            && DexConfig.ValueEquals(other.DexConfig)
            && DexConfigSecret.ValueEquals(other.DexConfigSecret)
            && DexEnabled.ValueEquals(other.DexEnabled)
            && Enabled.ValueEquals(other.Enabled)
            && IssuerUrl.ValueEquals(other.IssuerUrl)
            && ProjectCreatorAccount.ValueEquals(other.ProjectCreatorAccount)
            && UserAccount.ValueEquals(other.UserAccount)
            && ViewerAccount.ValueEquals(other.ViewerAccount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdditionalScopes);
        hash.AddValue(AdminAccount);
        hash.AddValue(CliClientId);
        hash.AddValue(ClientId);
        hash.AddValue(DexConfig);
        hash.AddValue(DexConfigSecret);
        hash.AddValue(DexEnabled);
        hash.AddValue(Enabled);
        hash.AddValue(IssuerUrl);
        hash.AddValue(ProjectCreatorAccount);
        hash.AddValue(UserAccount);
        hash.AddValue(ViewerAccount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

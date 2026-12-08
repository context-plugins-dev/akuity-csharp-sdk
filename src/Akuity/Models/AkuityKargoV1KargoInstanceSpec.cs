using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1KargoInstanceSpec
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentCustomizationDefaults")]
    public AkuityKargoV1KargoAgentCustomization? AgentCustomizationDefaults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("akuityIntelligence")]
    public AkuityKargoV1AkuityIntelligence? AkuityIntelligence { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backendIpAllowListEnabled")]
    public bool? BackendIpAllowListEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultShardAgent")]
    public string? DefaultShardAgent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gcConfig")]
    public AkuityKargoV1GarbageCollectorConfig? GcConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("globalCredentialsNs")]
    public IReadOnlyList<string>? GlobalCredentialsNs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("globalServiceAccountNs")]
    public IReadOnlyList<string>? GlobalServiceAccountNs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipAllowList")]
    public IReadOnlyList<AkuityKargoV1KargoIpAllowListEntry>? IpAllowList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promoControllerEnabled")]
    public bool? PromoControllerEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secrets")]
    public AkuityTypesSecretsV1SecretsManagementConfig? Secrets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1KargoInstanceSpec? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentCustomizationDefaults.ValueEquals(other.AgentCustomizationDefaults)
            && AkuityIntelligence.ValueEquals(other.AkuityIntelligence)
            && BackendIpAllowListEnabled.ValueEquals(other.BackendIpAllowListEnabled)
            && DefaultShardAgent.ValueEquals(other.DefaultShardAgent)
            && GcConfig.ValueEquals(other.GcConfig)
            && GlobalCredentialsNs.ValueEquals(other.GlobalCredentialsNs)
            && GlobalServiceAccountNs.ValueEquals(other.GlobalServiceAccountNs)
            && IpAllowList.ValueEquals(other.IpAllowList)
            && PromoControllerEnabled.ValueEquals(other.PromoControllerEnabled)
            && Secrets.ValueEquals(other.Secrets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentCustomizationDefaults);
        hash.AddValue(AkuityIntelligence);
        hash.AddValue(BackendIpAllowListEnabled);
        hash.AddValue(DefaultShardAgent);
        hash.AddValue(GcConfig);
        hash.AddValue(GlobalCredentialsNs);
        hash.AddValue(GlobalServiceAccountNs);
        hash.AddValue(IpAllowList);
        hash.AddValue(PromoControllerEnabled);
        hash.AddValue(Secrets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

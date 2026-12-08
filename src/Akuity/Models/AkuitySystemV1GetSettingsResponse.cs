using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuitySystemV1GetSettingsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingEnabled")]
    public bool? BillingEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capabilities")]
    public IReadOnlyList<string>? Capabilities { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainSuffix")]
    public string? DomainSuffix { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("env")]
    public string? Env { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceSubDomainsEnabled")]
    public bool? InstanceSubDomainsEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxInvitationEmailPerBatchCount")]
    public string? MaxInvitationEmailPerBatchCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nameConfig")]
    public AkuitySystemV1NameConfig? NameConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selfHosted")]
    public bool? SelfHosted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentryDsn")]
    public string? SentryDsn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stripeCustomerPortalUrl")]
    public string? StripeCustomerPortalUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuitySystemV1GetSettingsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BillingEnabled.ValueEquals(other.BillingEnabled)
            && Capabilities.ValueEquals(other.Capabilities)
            && DomainSuffix.ValueEquals(other.DomainSuffix)
            && Env.ValueEquals(other.Env)
            && InstanceSubDomainsEnabled.ValueEquals(other.InstanceSubDomainsEnabled)
            && MaxInvitationEmailPerBatchCount.ValueEquals(other.MaxInvitationEmailPerBatchCount)
            && NameConfig.ValueEquals(other.NameConfig)
            && SelfHosted.ValueEquals(other.SelfHosted)
            && SentryDsn.ValueEquals(other.SentryDsn)
            && StripeCustomerPortalUrl.ValueEquals(other.StripeCustomerPortalUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BillingEnabled);
        hash.AddValue(Capabilities);
        hash.AddValue(DomainSuffix);
        hash.AddValue(Env);
        hash.AddValue(InstanceSubDomainsEnabled);
        hash.AddValue(MaxInvitationEmailPerBatchCount);
        hash.AddValue(NameConfig);
        hash.AddValue(SelfHosted);
        hash.AddValue(SentryDsn);
        hash.AddValue(StripeCustomerPortalUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

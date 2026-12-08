using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1BillingCheckoutRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addons")]
    public IReadOnlyList<AkuityOrganizationV1SubscriptionAddon>? Addons { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingEmail")]
    public string? BillingEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingName")]
    public string? BillingName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("plan")]
    public string? Plan { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1BillingCheckoutRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Addons.ValueEquals(other.Addons)
            && BillingEmail.ValueEquals(other.BillingEmail)
            && BillingName.ValueEquals(other.BillingName)
            && Id.ValueEquals(other.Id)
            && Plan.ValueEquals(other.Plan)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Addons);
        hash.AddValue(BillingEmail);
        hash.AddValue(BillingName);
        hash.AddValue(Id);
        hash.AddValue(Plan);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

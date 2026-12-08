using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1KargoInstance
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiCm")]
    public AkuityKargoV1KargoApiCm? ApiCm { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiSecret")]
    public AkuityKargoV1KargoApiSecret? ApiSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateStatus")]
    public AkuityKargoV1CertificateStatus? CertificateStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controllerCm")]
    public IReadOnlyDictionary<string, JsonElement>? ControllerCm
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteTime")]
    public DateTimeOffset? DeleteTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fqdn")]
    public string? Fqdn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generation")]
    public long? Generation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public AkuityTypesStatusHealthV1Status? HealthStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("miscellaneousSecrets")]
    public AkuityKargoV1KargoMiscellaneousSecrets? MiscellaneousSecrets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oidcConfig")]
    public AkuityKargoV1KargoOidcConfig? OidcConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ownerOrganizationName")]
    public string? OwnerOrganizationName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reconciliationStatus")]
    public AkuityTypesStatusReconciliationV1Status? ReconciliationStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spec")]
    public AkuityKargoV1KargoInstanceSpec? Spec { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subdomain")]
    public string? Subdomain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsupportedVersion")]
    public bool? UnsupportedVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhookCm")]
    public IReadOnlyDictionary<string, JsonElement>? WebhookCm
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceId")]
    public string? WorkspaceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1KargoInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApiCm.ValueEquals(other.ApiCm)
            && ApiSecret.ValueEquals(other.ApiSecret)
            && CertificateStatus.ValueEquals(other.CertificateStatus)
            && ControllerCm.ValueEquals(other.ControllerCm)
            && DeleteTime.ValueEquals(other.DeleteTime)
            && Description.ValueEquals(other.Description)
            && Fqdn.ValueEquals(other.Fqdn)
            && Generation.ValueEquals(other.Generation)
            && HealthStatus.ValueEquals(other.HealthStatus)
            && Hostname.ValueEquals(other.Hostname)
            && Id.ValueEquals(other.Id)
            && MiscellaneousSecrets.ValueEquals(other.MiscellaneousSecrets)
            && Name.ValueEquals(other.Name)
            && OidcConfig.ValueEquals(other.OidcConfig)
            && OwnerOrganizationName.ValueEquals(other.OwnerOrganizationName)
            && ReconciliationStatus.ValueEquals(other.ReconciliationStatus)
            && Spec.ValueEquals(other.Spec)
            && Subdomain.ValueEquals(other.Subdomain)
            && UnsupportedVersion.ValueEquals(other.UnsupportedVersion)
            && Version.ValueEquals(other.Version)
            && WebhookCm.ValueEquals(other.WebhookCm)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApiCm);
        hash.AddValue(ApiSecret);
        hash.AddValue(CertificateStatus);
        hash.AddValue(ControllerCm);
        hash.AddValue(DeleteTime);
        hash.AddValue(Description);
        hash.AddValue(Fqdn);
        hash.AddValue(Generation);
        hash.AddValue(HealthStatus);
        hash.AddValue(Hostname);
        hash.AddValue(Id);
        hash.AddValue(MiscellaneousSecrets);
        hash.AddValue(Name);
        hash.AddValue(OidcConfig);
        hash.AddValue(OwnerOrganizationName);
        hash.AddValue(ReconciliationStatus);
        hash.AddValue(Spec);
        hash.AddValue(Subdomain);
        hash.AddValue(UnsupportedVersion);
        hash.AddValue(Version);
        hash.AddValue(WebhookCm);
        hash.AddValue(WorkspaceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

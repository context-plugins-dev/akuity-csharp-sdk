using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityKargoV1KargoAgentData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("akuityManaged")]
    public bool? AkuityManaged { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedJobSa")]
    public IReadOnlyList<string>? AllowedJobSa { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("annotations")]
    public IReadOnlyDictionary<string, string>? Annotations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdNamespace")]
    public string? ArgocdNamespace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoUpgradeDisabled")]
    public bool? AutoUpgradeDisabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kustomization")]
    public IReadOnlyDictionary<string, JsonElement>? Kustomization
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyDictionary<string, string>? Labels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maintenanceMode")]
    public bool? MaintenanceMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maintenanceModeExpiry")]
    public DateTimeOffset? MaintenanceModeExpiry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remoteArgocd")]
    public string? RemoteArgocd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selfManagedArgocdUrl")]
    public string? SelfManagedArgocdUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("size")]
    public AkuityKargoV1KargoAgentSize? Size { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetVersion")]
    public string? TargetVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1KargoAgentData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AkuityManaged.ValueEquals(other.AkuityManaged)
            && AllowedJobSa.ValueEquals(other.AllowedJobSa)
            && Annotations.ValueEquals(other.Annotations)
            && ArgocdNamespace.ValueEquals(other.ArgocdNamespace)
            && AutoUpgradeDisabled.ValueEquals(other.AutoUpgradeDisabled)
            && Kustomization.ValueEquals(other.Kustomization)
            && Labels.ValueEquals(other.Labels)
            && MaintenanceMode.ValueEquals(other.MaintenanceMode)
            && MaintenanceModeExpiry.ValueEquals(other.MaintenanceModeExpiry)
            && Namespace.ValueEquals(other.Namespace)
            && RemoteArgocd.ValueEquals(other.RemoteArgocd)
            && SelfManagedArgocdUrl.ValueEquals(other.SelfManagedArgocdUrl)
            && Size.ValueEquals(other.Size)
            && TargetVersion.ValueEquals(other.TargetVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AkuityManaged);
        hash.AddValue(AllowedJobSa);
        hash.AddValue(Annotations);
        hash.AddValue(ArgocdNamespace);
        hash.AddValue(AutoUpgradeDisabled);
        hash.AddValue(Kustomization);
        hash.AddValue(Labels);
        hash.AddValue(MaintenanceMode);
        hash.AddValue(MaintenanceModeExpiry);
        hash.AddValue(Namespace);
        hash.AddValue(RemoteArgocd);
        hash.AddValue(SelfManagedArgocdUrl);
        hash.AddValue(Size);
        hash.AddValue(TargetVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

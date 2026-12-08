using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1AddonSpec
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonType")]
    public string? AddonType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appTemplate")]
    public AkuityArgocdV1AppTemplate? AppTemplate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterOverrides")]
    public IReadOnlyDictionary<string, AkuityArgocdV1ManifestSource>? ClusterOverrides
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterSelector")]
    public AkuityArgocdV1ClusterSelector? ClusterSelector { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultManifest")]
    public AkuityArgocdV1ManifestSource? DefaultManifest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("envOverrides")]
    public IReadOnlyDictionary<string, AkuityArgocdV1ManifestSource>? EnvOverrides
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("helmValues")]
    public AkuityArgocdV1HelmValues? HelmValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("patchCustomizations")]
    public IReadOnlyList<AkuityArgocdV1PatchCustomization>? PatchCustomizations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1AddonSpec? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonType.ValueEquals(other.AddonType)
            && AppTemplate.ValueEquals(other.AppTemplate)
            && ClusterOverrides.ValueEquals(other.ClusterOverrides)
            && ClusterSelector.ValueEquals(other.ClusterSelector)
            && DefaultManifest.ValueEquals(other.DefaultManifest)
            && Enabled.ValueEquals(other.Enabled)
            && EnvOverrides.ValueEquals(other.EnvOverrides)
            && HelmValues.ValueEquals(other.HelmValues)
            && Name.ValueEquals(other.Name)
            && PatchCustomizations.ValueEquals(other.PatchCustomizations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonType);
        hash.AddValue(AppTemplate);
        hash.AddValue(ClusterOverrides);
        hash.AddValue(ClusterSelector);
        hash.AddValue(DefaultManifest);
        hash.AddValue(Enabled);
        hash.AddValue(EnvOverrides);
        hash.AddValue(HelmValues);
        hash.AddValue(Name);
        hash.AddValue(PatchCustomizations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

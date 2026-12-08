using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityArgocdV1ClusterData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("annotations")]
    public IReadOnlyDictionary<string, string>? Annotations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appReplication")]
    public bool? AppReplication { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdNotificationsSettings")]
    public AkuityArgocdV1ClusterArgoCdNotificationsSettings? ArgocdNotificationsSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoUpgradeDisabled")]
    public bool? AutoUpgradeDisabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoscalerConfig")]
    public AkuityArgocdV1AutoScalerConfig? AutoscalerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compatibility")]
    public AkuityArgocdV1ClusterCompatibility? Compatibility { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datadogAnnotationsEnabled")]
    public bool? DatadogAnnotationsEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directClusterSpec")]
    public AkuityArgocdV1DirectClusterSpec? DirectClusterSpec { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eksAddonEnabled")]
    public bool? EksAddonEnabled { get; init; }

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
    [JsonPropertyName("managedClusterConfig")]
    public AkuityArgocdV1ManagedClusterConfig? ManagedClusterConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiClusterK8sDashboardEnabled")]
    public bool? MultiClusterK8SDashboardEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceScoped")]
    public bool? NamespaceScoped { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("project")]
    public string? Project { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redisTunneling")]
    public bool? RedisTunneling { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverSideDiffEnabled")]
    public bool? ServerSideDiffEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("size")]
    public AkuityArgocdV1ClusterSize? Size { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetVersion")]
    public string? TargetVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ClusterData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Annotations.ValueEquals(other.Annotations)
            && AppReplication.ValueEquals(other.AppReplication)
            && ArgocdNotificationsSettings.ValueEquals(other.ArgocdNotificationsSettings)
            && AutoUpgradeDisabled.ValueEquals(other.AutoUpgradeDisabled)
            && AutoscalerConfig.ValueEquals(other.AutoscalerConfig)
            && Compatibility.ValueEquals(other.Compatibility)
            && DatadogAnnotationsEnabled.ValueEquals(other.DatadogAnnotationsEnabled)
            && DirectClusterSpec.ValueEquals(other.DirectClusterSpec)
            && EksAddonEnabled.ValueEquals(other.EksAddonEnabled)
            && Kustomization.ValueEquals(other.Kustomization)
            && Labels.ValueEquals(other.Labels)
            && MaintenanceMode.ValueEquals(other.MaintenanceMode)
            && MaintenanceModeExpiry.ValueEquals(other.MaintenanceModeExpiry)
            && ManagedClusterConfig.ValueEquals(other.ManagedClusterConfig)
            && MultiClusterK8SDashboardEnabled.ValueEquals(other.MultiClusterK8SDashboardEnabled)
            && Namespace.ValueEquals(other.Namespace)
            && NamespaceScoped.ValueEquals(other.NamespaceScoped)
            && Project.ValueEquals(other.Project)
            && RedisTunneling.ValueEquals(other.RedisTunneling)
            && ServerSideDiffEnabled.ValueEquals(other.ServerSideDiffEnabled)
            && Size.ValueEquals(other.Size)
            && TargetVersion.ValueEquals(other.TargetVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Annotations);
        hash.AddValue(AppReplication);
        hash.AddValue(ArgocdNotificationsSettings);
        hash.AddValue(AutoUpgradeDisabled);
        hash.AddValue(AutoscalerConfig);
        hash.AddValue(Compatibility);
        hash.AddValue(DatadogAnnotationsEnabled);
        hash.AddValue(DirectClusterSpec);
        hash.AddValue(EksAddonEnabled);
        hash.AddValue(Kustomization);
        hash.AddValue(Labels);
        hash.AddValue(MaintenanceMode);
        hash.AddValue(MaintenanceModeExpiry);
        hash.AddValue(ManagedClusterConfig);
        hash.AddValue(MultiClusterK8SDashboardEnabled);
        hash.AddValue(Namespace);
        hash.AddValue(NamespaceScoped);
        hash.AddValue(Project);
        hash.AddValue(RedisTunneling);
        hash.AddValue(ServerSideDiffEnabled);
        hash.AddValue(Size);
        hash.AddValue(TargetVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

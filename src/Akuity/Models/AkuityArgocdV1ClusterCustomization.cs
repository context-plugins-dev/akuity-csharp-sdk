using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ClusterCustomization
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appReplication")]
    public bool? AppReplication { get; init; }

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
    [JsonPropertyName("redisTunneling")]
    public bool? RedisTunneling { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverSideDiffEnabled")]
    public bool? ServerSideDiffEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ClusterCustomization? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppReplication.ValueEquals(other.AppReplication)
            && AutoUpgradeDisabled.ValueEquals(other.AutoUpgradeDisabled)
            && Kustomization.ValueEquals(other.Kustomization)
            && RedisTunneling.ValueEquals(other.RedisTunneling)
            && ServerSideDiffEnabled.ValueEquals(other.ServerSideDiffEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppReplication);
        hash.AddValue(AutoUpgradeDisabled);
        hash.AddValue(Kustomization);
        hash.AddValue(RedisTunneling);
        hash.AddValue(ServerSideDiffEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

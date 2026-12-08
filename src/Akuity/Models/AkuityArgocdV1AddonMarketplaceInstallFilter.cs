using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1AddonMarketplaceInstallFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonName")]
    public string? AddonName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chartDepOrRelation")]
    public bool? ChartDepOrRelation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dependency")]
    public IReadOnlyList<AkuityArgocdV1ChartDependency>? Dependency { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repoUrl")]
    public string? RepoUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public string? Revision { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1AddonMarketplaceInstallFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonName.ValueEquals(other.AddonName)
            && ChartDepOrRelation.ValueEquals(other.ChartDepOrRelation)
            && Dependency.ValueEquals(other.Dependency)
            && Id.ValueEquals(other.Id)
            && RepoUrl.ValueEquals(other.RepoUrl)
            && Revision.ValueEquals(other.Revision)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonName);
        hash.AddValue(ChartDepOrRelation);
        hash.AddValue(Dependency);
        hash.AddValue(Id);
        hash.AddValue(RepoUrl);
        hash.AddValue(Revision);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

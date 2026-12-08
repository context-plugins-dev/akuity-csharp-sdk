using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1AppSyncOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoHeal")]
    public bool? AutoHeal { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoSync")]
    public bool? AutoSync { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pruneResources")]
    public bool? PruneResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncOptionsList")]
    public IReadOnlyList<string>? SyncOptionsList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1AppSyncOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoHeal.ValueEquals(other.AutoHeal)
            && AutoSync.ValueEquals(other.AutoSync)
            && PruneResources.ValueEquals(other.PruneResources)
            && SyncOptionsList.ValueEquals(other.SyncOptionsList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoHeal);
        hash.AddValue(AutoSync);
        hash.AddValue(PruneResources);
        hash.AddValue(SyncOptionsList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

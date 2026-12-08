using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ListAddonMarketplaceInstallsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addonInstalls")]
    public IReadOnlyList<AkuityArgocdV1AddonMarketplaceInstall>? AddonInstalls { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalCount")]
    public long? TotalCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ListAddonMarketplaceInstallsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddonInstalls.ValueEquals(other.AddonInstalls)
            && TotalCount.ValueEquals(other.TotalCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AddonInstalls);
        hash.AddValue(TotalCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1ImageCveScanResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cveCount")]
    public long? CveCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cveLastScanTime")]
    public DateTimeOffset? CveLastScanTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cves")]
    public IReadOnlyList<AkuityOrganizationV1ImageCve>? Cves { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ImageCveScanResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CveCount.ValueEquals(other.CveCount)
            && CveLastScanTime.ValueEquals(other.CveLastScanTime)
            && Cves.ValueEquals(other.Cves)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CveCount);
        hash.AddValue(CveLastScanTime);
        hash.AddValue(Cves);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

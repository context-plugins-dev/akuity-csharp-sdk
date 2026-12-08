using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1KubeVisionConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAttributes")]
    public IReadOnlyList<AkuityArgocdV1AdditionalAttributeRule>? AdditionalAttributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aiConfig")]
    public AkuityArgocdV1AiConfig? AiConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cveScanConfig")]
    public AkuityArgocdV1CveScanConfig? CveScanConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1KubeVisionConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
            && AiConfig.ValueEquals(other.AiConfig)
            && CveScanConfig.ValueEquals(other.CveScanConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(AiConfig);
        hash.AddValue(CveScanConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

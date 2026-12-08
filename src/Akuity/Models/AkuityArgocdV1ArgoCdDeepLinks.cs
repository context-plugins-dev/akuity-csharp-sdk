using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ArgoCdDeepLinks
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationLinks")]
    public IReadOnlyList<AkuityArgocdV1DeepLink>? ApplicationLinks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectLinks")]
    public IReadOnlyList<AkuityArgocdV1DeepLink>? ProjectLinks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceLinks")]
    public IReadOnlyList<AkuityArgocdV1DeepLink>? ResourceLinks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ArgoCdDeepLinks? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationLinks.ValueEquals(other.ApplicationLinks)
            && ProjectLinks.ValueEquals(other.ProjectLinks)
            && ResourceLinks.ValueEquals(other.ResourceLinks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationLinks);
        hash.AddValue(ProjectLinks);
        hash.AddValue(ResourceLinks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

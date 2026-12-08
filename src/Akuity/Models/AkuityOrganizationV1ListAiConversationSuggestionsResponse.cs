using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1ListAiConversationSuggestionsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suggestions")]
    public IReadOnlyList<AkuityOrganizationV1AiConversationSuggestion>? Suggestions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ListAiConversationSuggestionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Suggestions.ValueEquals(other.Suggestions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Suggestions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

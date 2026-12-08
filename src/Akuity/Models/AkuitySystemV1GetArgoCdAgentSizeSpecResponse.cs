using System.Text.Json.Serialization;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuitySystemV1GetArgoCdAgentSizeSpecResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("large")]
    public AkuitySystemV1GetArgoCdAgentSizeSpecResponseSpec? Large { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("medium")]
    public AkuitySystemV1GetArgoCdAgentSizeSpecResponseSpec? Medium { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("small")]
    public AkuitySystemV1GetArgoCdAgentSizeSpecResponseSpec? Small { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

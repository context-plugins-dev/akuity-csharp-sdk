using System.Text.Json.Serialization;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityArgocdV1AppCreationOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onConflict")]
    public AkuityArgocdV1OnConflictAction? OnConflict { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1KargoMiscellaneousSecrets
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datadogRolloutsSecret")]
    public AkuityKargoV1DataDogRolloutsSecret? DatadogRolloutsSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("influxdbRolloutsSecret")]
    public AkuityKargoV1InfluxDbRolloutsSecret? InfluxdbRolloutsSecret { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newrelicRolloutsSecret")]
    public AkuityKargoV1NewRelicRolloutsSecret? NewrelicRolloutsSecret { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

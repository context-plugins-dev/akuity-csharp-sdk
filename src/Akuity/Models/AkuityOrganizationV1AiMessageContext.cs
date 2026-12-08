using System.Text.Json.Serialization;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1AiMessageContext
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argoCdApp")]
    public AkuityOrganizationV1ArgoCdAppContext? ArgoCdApp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argoCdCluster")]
    public AkuityOrganizationV1ArgoCdClusterContext? ArgoCdCluster { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argoCdInstance")]
    public AkuityOrganizationV1ArgoCdInstanceContext? ArgoCdInstance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k8sNamespace")]
    public AkuityOrganizationV1K8SNamespaceContext? K8SNamespace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoProject")]
    public AkuityOrganizationV1KargoProjectContext? KargoProject { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

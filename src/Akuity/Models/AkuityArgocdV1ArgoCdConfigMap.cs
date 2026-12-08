using System.Text.Json.Serialization;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ArgoCdConfigMap
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adminEnabled")]
    public bool? AdminEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowAnonymousUser")]
    public bool? AllowAnonymousUser { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("banner")]
    public AkuityArgocdV1ArgoCdBannerConfig? Banner { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chat")]
    public AkuityArgocdV1ArgoCdAlertConfig? Chat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deepLinks")]
    public AkuityArgocdV1ArgoCdDeepLinks? DeepLinks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dexConfig")]
    public string? DexConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("googleAnalytics")]
    public AkuityArgocdV1ArgoCdGoogleAnalyticsConfig? GoogleAnalytics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("helmSettings")]
    public AkuityArgocdV1ArgoCdHelmSettings? HelmSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceLabelKey")]
    public string? InstanceLabelKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kustomizeSettings")]
    public AkuityArgocdV1ArgoCdKustomizeSettings? KustomizeSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logsRbacEnabled")]
    public bool? LogsRbacEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oidcConfig")]
    public string? OidcConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceSettings")]
    public AkuityArgocdV1ArgoCdResourceSettings? ResourceSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusBadge")]
    public AkuityArgocdV1ArgoCdStatusBadgeConfig? StatusBadge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usersSessionDuration")]
    public string? UsersSessionDuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webTerminal")]
    public AkuityArgocdV1ArgoCdWebTerminalConfig? WebTerminal { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

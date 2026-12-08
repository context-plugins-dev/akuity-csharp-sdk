using System.Text.Json.Serialization;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityOrganizationV1SamlssoConnectionDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("base64EncodedSigningCert")]
    public string? Base64EncodedSigningCert { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("digestAlgorithm")]
    public AkuityOrganizationV1SamlDigestAlgorithm? DigestAlgorithm { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disableSignOut")]
    public bool? DisableSignOut { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocolBinding")]
    public AkuityOrganizationV1SamlProtocolBinding? ProtocolBinding { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signInEndpoint")]
    public string? SignInEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signOutEndpoint")]
    public string? SignOutEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signRequest")]
    public bool? SignRequest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signatureAlgorithm")]
    public AkuityOrganizationV1SamlSignatureAlgorithm? SignatureAlgorithm { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

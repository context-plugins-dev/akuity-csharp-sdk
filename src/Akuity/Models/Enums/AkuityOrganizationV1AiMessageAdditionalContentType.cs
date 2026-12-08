using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1AiMessageAdditionalContentType>))]
public sealed class AkuityOrganizationV1AiMessageAdditionalContentType : OpenStringEnum<AkuityOrganizationV1AiMessageAdditionalContentType>
{
    private AkuityOrganizationV1AiMessageAdditionalContentType(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1AiMessageAdditionalContentType AiMessageAdditionalContentTypeUnspecified = new(
        "AI_MESSAGE_ADDITIONAL_CONTENT_TYPE_UNSPECIFIED");

    public static readonly AkuityOrganizationV1AiMessageAdditionalContentType AiMessageAdditionalContentTypeDiff = new(
        "AI_MESSAGE_ADDITIONAL_CONTENT_TYPE_DIFF");

    public static readonly AkuityOrganizationV1AiMessageAdditionalContentType AiMessageAdditionalContentTypeMarkdown = new(
        "AI_MESSAGE_ADDITIONAL_CONTENT_TYPE_MARKDOWN");

    public TResult Match<TResult>(Func<TResult> onAiMessageAdditionalContentTypeUnspecified,
        Func<TResult> onAiMessageAdditionalContentTypeDiff,
        Func<TResult> onAiMessageAdditionalContentTypeMarkdown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AiMessageAdditionalContentTypeUnspecified => onAiMessageAdditionalContentTypeUnspecified(),
            _ when this == AiMessageAdditionalContentTypeDiff => onAiMessageAdditionalContentTypeDiff(),
            _ when this == AiMessageAdditionalContentTypeMarkdown => onAiMessageAdditionalContentTypeMarkdown(),
            _ => otherwise(Value)
        };

    public void Match(Action onAiMessageAdditionalContentTypeUnspecified,
        Action onAiMessageAdditionalContentTypeDiff,
        Action onAiMessageAdditionalContentTypeMarkdown,
        Action<string> otherwise)
    {
        if (this == AiMessageAdditionalContentTypeUnspecified) onAiMessageAdditionalContentTypeUnspecified();
        else if (this == AiMessageAdditionalContentTypeDiff) onAiMessageAdditionalContentTypeDiff();
        else if (this == AiMessageAdditionalContentTypeMarkdown) onAiMessageAdditionalContentTypeMarkdown();
        else otherwise(Value);
    }
}

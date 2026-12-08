using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1ManagedSecretType>))]
public sealed class AkuityArgocdV1ManagedSecretType : OpenStringEnum<AkuityArgocdV1ManagedSecretType>
{
    private AkuityArgocdV1ManagedSecretType(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1ManagedSecretType ManagedSecretTypeUnspecified = new(
        "MANAGED_SECRET_TYPE_UNSPECIFIED");

    public static readonly AkuityArgocdV1ManagedSecretType ManagedSecretTypeRepoCreds = new(
        "MANAGED_SECRET_TYPE_REPO_CREDS");

    public static readonly AkuityArgocdV1ManagedSecretType ManagedSecretTypeRepository = new(
        "MANAGED_SECRET_TYPE_REPOSITORY");

    public TResult Match<TResult>(Func<TResult> onManagedSecretTypeUnspecified,
        Func<TResult> onManagedSecretTypeRepoCreds,
        Func<TResult> onManagedSecretTypeRepository,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ManagedSecretTypeUnspecified => onManagedSecretTypeUnspecified(),
            _ when this == ManagedSecretTypeRepoCreds => onManagedSecretTypeRepoCreds(),
            _ when this == ManagedSecretTypeRepository => onManagedSecretTypeRepository(),
            _ => otherwise(Value)
        };

    public void Match(Action onManagedSecretTypeUnspecified,
        Action onManagedSecretTypeRepoCreds,
        Action onManagedSecretTypeRepository,
        Action<string> otherwise)
    {
        if (this == ManagedSecretTypeUnspecified) onManagedSecretTypeUnspecified();
        else if (this == ManagedSecretTypeRepoCreds) onManagedSecretTypeRepoCreds();
        else if (this == ManagedSecretTypeRepository) onManagedSecretTypeRepository();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1SyncOperationField>))]
public sealed class AkuityArgocdV1SyncOperationField : OpenStringEnum<AkuityArgocdV1SyncOperationField>
{
    private AkuityArgocdV1SyncOperationField(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1SyncOperationField SyncOperationFieldUnspecified = new(
        "SYNC_OPERATION_FIELD_UNSPECIFIED");

    public static readonly AkuityArgocdV1SyncOperationField SyncOperationFieldApps = new("SYNC_OPERATION_FIELD_APPS");

    public static readonly AkuityArgocdV1SyncOperationField SyncOperationFieldProjects = new(
        "SYNC_OPERATION_FIELD_PROJECTS");

    public static readonly AkuityArgocdV1SyncOperationField SyncOperationFieldInitiators = new(
        "SYNC_OPERATION_FIELD_INITIATORS");

    public static readonly AkuityArgocdV1SyncOperationField SyncOperationFieldRepos = new("SYNC_OPERATION_FIELD_REPOS");

    public static readonly AkuityArgocdV1SyncOperationField SyncOperationFieldInstanceNames = new(
        "SYNC_OPERATION_FIELD_INSTANCE_NAMES");

    public TResult Match<TResult>(Func<TResult> onSyncOperationFieldUnspecified,
        Func<TResult> onSyncOperationFieldApps,
        Func<TResult> onSyncOperationFieldProjects,
        Func<TResult> onSyncOperationFieldInitiators,
        Func<TResult> onSyncOperationFieldRepos,
        Func<TResult> onSyncOperationFieldInstanceNames,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SyncOperationFieldUnspecified => onSyncOperationFieldUnspecified(),
            _ when this == SyncOperationFieldApps => onSyncOperationFieldApps(),
            _ when this == SyncOperationFieldProjects => onSyncOperationFieldProjects(),
            _ when this == SyncOperationFieldInitiators => onSyncOperationFieldInitiators(),
            _ when this == SyncOperationFieldRepos => onSyncOperationFieldRepos(),
            _ when this == SyncOperationFieldInstanceNames => onSyncOperationFieldInstanceNames(),
            _ => otherwise(Value)
        };

    public void Match(Action onSyncOperationFieldUnspecified,
        Action onSyncOperationFieldApps,
        Action onSyncOperationFieldProjects,
        Action onSyncOperationFieldInitiators,
        Action onSyncOperationFieldRepos,
        Action onSyncOperationFieldInstanceNames,
        Action<string> otherwise)
    {
        if (this == SyncOperationFieldUnspecified) onSyncOperationFieldUnspecified();
        else if (this == SyncOperationFieldApps) onSyncOperationFieldApps();
        else if (this == SyncOperationFieldProjects) onSyncOperationFieldProjects();
        else if (this == SyncOperationFieldInitiators) onSyncOperationFieldInitiators();
        else if (this == SyncOperationFieldRepos) onSyncOperationFieldRepos();
        else if (this == SyncOperationFieldInstanceNames) onSyncOperationFieldInstanceNames();
        else otherwise(Value);
    }
}

<!-- Generated file — do not edit; regenerated with the SDK. -->

# ExtensionService — operations

Accessor: `client.ExtensionService` · Source: `src/Akuity/Api/ExtensionService.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExtensionServiceGetExtensionSettings

- **Auth**: `options.BasicAuth`
- **Signature**: `ExtensionServiceGetExtensionSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuityExtensionV1GetExtensionSettingsResponse`
- **Error**: `ApiException<ExtensionServiceGetExtensionSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuityExtensionV1GetExtensionSettingsResponse` | `src/Akuity/Models/AkuityExtensionV1GetExtensionSettingsResponse.cs` |
| `ExtensionServiceGetExtensionSettingsError` | `src/Akuity/Errors/ExtensionServiceGetExtensionSettingsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ExtensionServiceGetKargoAnalysisLogs

- **Auth**: `options.BasicAuth`
- **Signature**: `ExtensionServiceGetKargoAnalysisLogs(ExtensionServiceGetKargoAnalysisLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectName`, `AnalysisRun`, `Shard`, `JobNamespace`, `JobName`, `ContainerName`
- **Returns**: `string`
- **Error**: `ApiException<ExtensionServiceGetKargoAnalysisLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExtensionServiceGetKargoAnalysisLogsRequest` | `src/Akuity/Requests/ExtensionService/ExtensionServiceGetKargoAnalysisLogsRequest.cs` |
| `ExtensionServiceGetKargoAnalysisLogsError` | `src/Akuity/Errors/ExtensionServiceGetKargoAnalysisLogsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ExtensionServiceGetSyncOperationsEventsForApplication

- **Auth**: `options.BasicAuth`
- **Signature**: `ExtensionServiceGetSyncOperationsEventsForApplication(ExtensionServiceGetSyncOperationsEventsForApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse`
- **Error**: `ApiException<ExtensionServiceGetSyncOperationsEventsForApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExtensionServiceGetSyncOperationsEventsForApplicationRequest` | `src/Akuity/Requests/ExtensionService/ExtensionServiceGetSyncOperationsEventsForApplicationRequest.cs` |
| `AkuityExtensionV1GetSyncOperationsEventsForApplicationRequest` | `src/Akuity/Models/AkuityExtensionV1GetSyncOperationsEventsForApplicationRequest.cs` |
| `AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse` | `src/Akuity/Models/AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse.cs` |
| `ExtensionServiceGetSyncOperationsEventsForApplicationError` | `src/Akuity/Errors/ExtensionServiceGetSyncOperationsEventsForApplicationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ExtensionServiceGetSyncOperationsStatsForApplication

- **Auth**: `options.BasicAuth`
- **Signature**: `ExtensionServiceGetSyncOperationsStatsForApplication(ExtensionServiceGetSyncOperationsStatsForApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse`
- **Error**: `ApiException<ExtensionServiceGetSyncOperationsStatsForApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExtensionServiceGetSyncOperationsStatsForApplicationRequest` | `src/Akuity/Requests/ExtensionService/ExtensionServiceGetSyncOperationsStatsForApplicationRequest.cs` |
| `AkuityExtensionV1GetSyncOperationsStatsForApplicationRequest` | `src/Akuity/Models/AkuityExtensionV1GetSyncOperationsStatsForApplicationRequest.cs` |
| `AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse` | `src/Akuity/Models/AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse.cs` |
| `ExtensionServiceGetSyncOperationsStatsForApplicationError` | `src/Akuity/Errors/ExtensionServiceGetSyncOperationsStatsForApplicationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ExtensionServiceListAuditRecordForApplication

- **Auth**: `options.BasicAuth`
- **Signature**: `ExtensionServiceListAuditRecordForApplication(ExtensionServiceListAuditRecordForApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AkuityExtensionV1ListAuditRecordForApplicationResponse`
- **Error**: `ApiException<ExtensionServiceListAuditRecordForApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExtensionServiceListAuditRecordForApplicationRequest` | `src/Akuity/Requests/ExtensionService/ExtensionServiceListAuditRecordForApplicationRequest.cs` |
| `AkuityExtensionV1ListAuditRecordForApplicationRequest` | `src/Akuity/Models/AkuityExtensionV1ListAuditRecordForApplicationRequest.cs` |
| `AkuityExtensionV1ListAuditRecordForApplicationResponse` | `src/Akuity/Models/AkuityExtensionV1ListAuditRecordForApplicationResponse.cs` |
| `ExtensionServiceListAuditRecordForApplicationError` | `src/Akuity/Errors/ExtensionServiceListAuditRecordForApplicationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ExtensionServiceListAuditRecordForKargoProjects

- **Auth**: `options.BasicAuth`
- **Signature**: `ExtensionServiceListAuditRecordForKargoProjects(ExtensionServiceListAuditRecordForKargoProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AkuityExtensionV1ListAuditRecordForKargoProjectsResponse`
- **Error**: `ApiException<ExtensionServiceListAuditRecordForKargoProjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExtensionServiceListAuditRecordForKargoProjectsRequest` | `src/Akuity/Requests/ExtensionService/ExtensionServiceListAuditRecordForKargoProjectsRequest.cs` |
| `AkuityExtensionV1ListAuditRecordForKargoProjectsRequest` | `src/Akuity/Models/AkuityExtensionV1ListAuditRecordForKargoProjectsRequest.cs` |
| `AkuityExtensionV1ListAuditRecordForKargoProjectsResponse` | `src/Akuity/Models/AkuityExtensionV1ListAuditRecordForKargoProjectsResponse.cs` |
| `ExtensionServiceListAuditRecordForKargoProjectsError` | `src/Akuity/Errors/ExtensionServiceListAuditRecordForKargoProjectsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |


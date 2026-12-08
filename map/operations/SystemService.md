<!-- Generated file — do not edit; regenerated with the SDK. -->

# SystemService — operations

Accessor: `client.SystemService` · Source: `src/Akuity/Api/SystemService.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SystemServiceGetAgentVersion

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceGetAgentVersion(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1GetAgentVersionResponse`
- **Error**: `ApiException<SystemServiceGetAgentVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1GetAgentVersionResponse` | `src/Akuity/Models/AkuitySystemV1GetAgentVersionResponse.cs` |
| `SystemServiceGetAgentVersionError` | `src/Akuity/Errors/SystemServiceGetAgentVersionError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceGetAnnouncement

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceGetAnnouncement(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1GetAnnouncementResponse`
- **Error**: `ApiException<SystemServiceGetAnnouncementError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1GetAnnouncementResponse` | `src/Akuity/Models/AkuitySystemV1GetAnnouncementResponse.cs` |
| `SystemServiceGetAnnouncementError` | `src/Akuity/Errors/SystemServiceGetAnnouncementError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceGetArgoCdAgentSizeSpec

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceGetArgoCdAgentSizeSpec(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1GetArgoCdAgentSizeSpecResponse`
- **Error**: `ApiException<SystemServiceGetArgoCdAgentSizeSpecError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1GetArgoCdAgentSizeSpecResponse` | `src/Akuity/Models/AkuitySystemV1GetArgoCdAgentSizeSpecResponse.cs` |
| `SystemServiceGetArgoCdAgentSizeSpecError` | `src/Akuity/Errors/SystemServiceGetArgoCdAgentSizeSpecError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceGetKargoAgentSizeSpec

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceGetKargoAgentSizeSpec(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1GetKargoAgentSizeSpecResponse`
- **Error**: `ApiException<SystemServiceGetKargoAgentSizeSpecError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1GetKargoAgentSizeSpecResponse` | `src/Akuity/Models/AkuitySystemV1GetKargoAgentSizeSpecResponse.cs` |
| `SystemServiceGetKargoAgentSizeSpecError` | `src/Akuity/Errors/SystemServiceGetKargoAgentSizeSpecError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceGetSettings

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceGetSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1GetSettingsResponse`
- **Error**: `ApiException<SystemServiceGetSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1GetSettingsResponse` | `src/Akuity/Models/AkuitySystemV1GetSettingsResponse.cs` |
| `SystemServiceGetSettingsError` | `src/Akuity/Errors/SystemServiceGetSettingsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceGetStatus

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceGetStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1GetStatusResponse`
- **Error**: `ApiException<SystemServiceGetStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1GetStatusResponse` | `src/Akuity/Models/AkuitySystemV1GetStatusResponse.cs` |
| `SystemServiceGetStatusError` | `src/Akuity/Errors/SystemServiceGetStatusError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceGetVersion

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceGetVersion(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1GetVersionResponse`
- **Error**: `ApiException<SystemServiceGetVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1GetVersionResponse` | `src/Akuity/Models/AkuitySystemV1GetVersionResponse.cs` |
| `SystemServiceGetVersionError` | `src/Akuity/Errors/SystemServiceGetVersionError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceListAgentVersions

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceListAgentVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1ListAgentVersionsResponse`
- **Error**: `ApiException<SystemServiceListAgentVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1ListAgentVersionsResponse` | `src/Akuity/Models/AkuitySystemV1ListAgentVersionsResponse.cs` |
| `SystemServiceListAgentVersionsError` | `src/Akuity/Errors/SystemServiceListAgentVersionsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceListArgoCdExtensions

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceListArgoCdExtensions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1ListArgoCdExtensionsResponse`
- **Error**: `ApiException<SystemServiceListArgoCdExtensionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1ListArgoCdExtensionsResponse` | `src/Akuity/Models/AkuitySystemV1ListArgoCdExtensionsResponse.cs` |
| `SystemServiceListArgoCdExtensionsError` | `src/Akuity/Errors/SystemServiceListArgoCdExtensionsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceListArgoCdImageUpadterVersions

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceListArgoCdImageUpadterVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1ListArgoCdImageUpadterVersionsResponse`
- **Error**: `ApiException<SystemServiceListArgoCdImageUpadterVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1ListArgoCdImageUpadterVersionsResponse` | `src/Akuity/Models/AkuitySystemV1ListArgoCdImageUpadterVersionsResponse.cs` |
| `SystemServiceListArgoCdImageUpadterVersionsError` | `src/Akuity/Errors/SystemServiceListArgoCdImageUpadterVersionsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceListArgoCdVersions

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceListArgoCdVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1ListArgoCdVersionsResponse`
- **Error**: `ApiException<SystemServiceListArgoCdVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1ListArgoCdVersionsResponse` | `src/Akuity/Models/AkuitySystemV1ListArgoCdVersionsResponse.cs` |
| `SystemServiceListArgoCdVersionsError` | `src/Akuity/Errors/SystemServiceListArgoCdVersionsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceListKargoVersions

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceListKargoVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1ListKargoVersionsResponse`
- **Error**: `ApiException<SystemServiceListKargoVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1ListKargoVersionsResponse` | `src/Akuity/Models/AkuitySystemV1ListKargoVersionsResponse.cs` |
| `SystemServiceListKargoVersionsError` | `src/Akuity/Errors/SystemServiceListKargoVersionsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceListValidEmailEvents

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceListValidEmailEvents(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1ListValidEmailEventsResponse`
- **Error**: `ApiException<SystemServiceListValidEmailEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1ListValidEmailEventsResponse` | `src/Akuity/Models/AkuitySystemV1ListValidEmailEventsResponse.cs` |
| `SystemServiceListValidEmailEventsError` | `src/Akuity/Errors/SystemServiceListValidEmailEventsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### SystemServiceListValidWebhookEvents

- **Auth**: `options.BasicAuth`
- **Signature**: `SystemServiceListValidWebhookEvents(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuitySystemV1ListValidWebhookEventsResponse`
- **Error**: `ApiException<SystemServiceListValidWebhookEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuitySystemV1ListValidWebhookEventsResponse` | `src/Akuity/Models/AkuitySystemV1ListValidWebhookEventsResponse.cs` |
| `SystemServiceListValidWebhookEventsError` | `src/Akuity/Errors/SystemServiceListValidWebhookEventsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |


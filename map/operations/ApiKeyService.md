<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApiKeyService — operations

Accessor: `client.ApiKeyService` · Source: `src/Akuity/Api/ApiKeyService.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ApiKeyServiceDeleteApiKey

- **Auth**: `options.BasicAuth`
- **Signature**: `ApiKeyServiceDeleteApiKey(ApiKeyServiceDeleteApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ApiKeyServiceDeleteApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiKeyServiceDeleteApiKeyRequest` | `src/Akuity/Requests/ApiKeyService/ApiKeyServiceDeleteApiKeyRequest.cs` |
| `ApiKeyServiceDeleteApiKeyError` | `src/Akuity/Errors/ApiKeyServiceDeleteApiKeyError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ApiKeyServiceDeleteWorkspaceApiKey

- **Auth**: `options.BasicAuth`
- **Signature**: `ApiKeyServiceDeleteWorkspaceApiKey(ApiKeyServiceDeleteWorkspaceApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ApiKeyServiceDeleteWorkspaceApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiKeyServiceDeleteWorkspaceApiKeyRequest` | `src/Akuity/Requests/ApiKeyService/ApiKeyServiceDeleteWorkspaceApiKeyRequest.cs` |
| `ApiKeyServiceDeleteWorkspaceApiKeyError` | `src/Akuity/Errors/ApiKeyServiceDeleteWorkspaceApiKeyError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ApiKeyServiceGetApiKey

- **Auth**: `options.BasicAuth`
- **Signature**: `ApiKeyServiceGetApiKey(ApiKeyServiceGetApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityApikeyV1GetApiKeyResponse`
- **Error**: `ApiException<ApiKeyServiceGetApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiKeyServiceGetApiKeyRequest` | `src/Akuity/Requests/ApiKeyService/ApiKeyServiceGetApiKeyRequest.cs` |
| `AkuityApikeyV1GetApiKeyResponse` | `src/Akuity/Models/AkuityApikeyV1GetApiKeyResponse.cs` |
| `ApiKeyServiceGetApiKeyError` | `src/Akuity/Errors/ApiKeyServiceGetApiKeyError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ApiKeyServiceGetWorkspaceApiKey

- **Auth**: `options.BasicAuth`
- **Signature**: `ApiKeyServiceGetWorkspaceApiKey(ApiKeyServiceGetWorkspaceApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityApikeyV1GetWorkspaceApiKeyResponse`
- **Error**: `ApiException<ApiKeyServiceGetWorkspaceApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiKeyServiceGetWorkspaceApiKeyRequest` | `src/Akuity/Requests/ApiKeyService/ApiKeyServiceGetWorkspaceApiKeyRequest.cs` |
| `AkuityApikeyV1GetWorkspaceApiKeyResponse` | `src/Akuity/Models/AkuityApikeyV1GetWorkspaceApiKeyResponse.cs` |
| `ApiKeyServiceGetWorkspaceApiKeyError` | `src/Akuity/Errors/ApiKeyServiceGetWorkspaceApiKeyError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ApiKeyServiceRegenerateApiKeySecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ApiKeyServiceRegenerateApiKeySecret(ApiKeyServiceRegenerateApiKeySecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `AkuityApikeyV1RegenerateApiKeySecretResponse`
- **Error**: `ApiException<ApiKeyServiceRegenerateApiKeySecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiKeyServiceRegenerateApiKeySecretRequest` | `src/Akuity/Requests/ApiKeyService/ApiKeyServiceRegenerateApiKeySecretRequest.cs` |
| `AkuityApikeyV1RegenerateApiKeySecretRequest` | `src/Akuity/Models/AkuityApikeyV1RegenerateApiKeySecretRequest.cs` |
| `AkuityApikeyV1RegenerateApiKeySecretResponse` | `src/Akuity/Models/AkuityApikeyV1RegenerateApiKeySecretResponse.cs` |
| `ApiKeyServiceRegenerateApiKeySecretError` | `src/Akuity/Errors/ApiKeyServiceRegenerateApiKeySecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ApiKeyServiceRegenerateWorkspaceApiKeySecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ApiKeyServiceRegenerateWorkspaceApiKeySecret(ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse`
- **Error**: `ApiException<ApiKeyServiceRegenerateWorkspaceApiKeySecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest` | `src/Akuity/Requests/ApiKeyService/ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest.cs` |
| `AkuityApikeyV1RegenerateWorkspaceApiKeySecretRequest` | `src/Akuity/Models/AkuityApikeyV1RegenerateWorkspaceApiKeySecretRequest.cs` |
| `AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse` | `src/Akuity/Models/AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse.cs` |
| `ApiKeyServiceRegenerateWorkspaceApiKeySecretError` | `src/Akuity/Errors/ApiKeyServiceRegenerateWorkspaceApiKeySecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |


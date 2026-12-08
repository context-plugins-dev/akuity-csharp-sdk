<!-- Generated file — do not edit; regenerated with the SDK. -->

# AuthService — operations

Accessor: `client.AuthService` · Source: `src/Akuity/Api/AuthService.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AuthServiceGetDeviceCode

- **Auth**: `options.BasicAuth`
- **Signature**: `AuthServiceGetDeviceCode(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuityAuthV1GetDeviceCodeResponse`
- **Error**: `ApiException<AuthServiceGetDeviceCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuityAuthV1GetDeviceCodeResponse` | `src/Akuity/Models/AkuityAuthV1GetDeviceCodeResponse.cs` |
| `AuthServiceGetDeviceCodeError` | `src/Akuity/Errors/AuthServiceGetDeviceCodeError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### AuthServiceGetDeviceToken

- **Auth**: `options.BasicAuth`
- **Signature**: `AuthServiceGetDeviceToken(AuthServiceGetDeviceTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AkuityAuthV1GetDeviceTokenResponse`
- **Error**: `ApiException<AuthServiceGetDeviceTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AuthServiceGetDeviceTokenRequest` | `src/Akuity/Requests/AuthService/AuthServiceGetDeviceTokenRequest.cs` |
| `AkuityAuthV1GetDeviceTokenRequest` | `src/Akuity/Models/AkuityAuthV1GetDeviceTokenRequest.cs` |
| `AkuityAuthV1GetDeviceTokenResponse` | `src/Akuity/Models/AkuityAuthV1GetDeviceTokenResponse.cs` |
| `AuthServiceGetDeviceTokenError` | `src/Akuity/Errors/AuthServiceGetDeviceTokenError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### AuthServiceGetOidcProviderDetails

- **Auth**: `options.BasicAuth`
- **Signature**: `AuthServiceGetOidcProviderDetails(AuthServiceGetOidcProviderDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `discoveryUrl` ← `DiscoveryUrl`
- **Returns**: `AkuityAuthV1GetOidcProviderDetailsResponse`
- **Error**: `ApiException<AuthServiceGetOidcProviderDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AuthServiceGetOidcProviderDetailsRequest` | `src/Akuity/Requests/AuthService/AuthServiceGetOidcProviderDetailsRequest.cs` |
| `AkuityAuthV1GetOidcProviderDetailsResponse` | `src/Akuity/Models/AkuityAuthV1GetOidcProviderDetailsResponse.cs` |
| `AuthServiceGetOidcProviderDetailsError` | `src/Akuity/Errors/AuthServiceGetOidcProviderDetailsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### AuthServiceRefreshAccessToken

- **Auth**: `options.BasicAuth`
- **Signature**: `AuthServiceRefreshAccessToken(AuthServiceRefreshAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<AuthServiceRefreshAccessTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AuthServiceRefreshAccessTokenRequest` | `src/Akuity/Requests/AuthService/AuthServiceRefreshAccessTokenRequest.cs` |
| `AuthServiceRefreshAccessTokenError` | `src/Akuity/Errors/AuthServiceRefreshAccessTokenError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |


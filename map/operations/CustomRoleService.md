<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomRoleService — operations

Accessor: `client.CustomRoleService` · Source: `src/Akuity/Api/CustomRoleService.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CustomRoleServiceCreateCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `CustomRoleServiceCreateCustomRole(CustomRoleServiceCreateCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AkuityCustomroleV1CreateCustomRoleResponse`
- **Error**: `ApiException<CustomRoleServiceCreateCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomRoleServiceCreateCustomRoleRequest` | `src/Akuity/Requests/CustomRoleService/CustomRoleServiceCreateCustomRoleRequest.cs` |
| `AkuityCustomroleV1CreateCustomRoleRequest` | `src/Akuity/Models/AkuityCustomroleV1CreateCustomRoleRequest.cs` |
| `AkuityCustomroleV1CreateCustomRoleResponse` | `src/Akuity/Models/AkuityCustomroleV1CreateCustomRoleResponse.cs` |
| `CustomRoleServiceCreateCustomRoleError` | `src/Akuity/Errors/CustomRoleServiceCreateCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### CustomRoleServiceDeleteCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `CustomRoleServiceDeleteCustomRole(CustomRoleServiceDeleteCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CustomRoleServiceDeleteCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomRoleServiceDeleteCustomRoleRequest` | `src/Akuity/Requests/CustomRoleService/CustomRoleServiceDeleteCustomRoleRequest.cs` |
| `CustomRoleServiceDeleteCustomRoleError` | `src/Akuity/Errors/CustomRoleServiceDeleteCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### CustomRoleServiceGetCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `CustomRoleServiceGetCustomRole(CustomRoleServiceGetCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityCustomroleV1GetCustomRoleResponse`
- **Error**: `ApiException<CustomRoleServiceGetCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomRoleServiceGetCustomRoleRequest` | `src/Akuity/Requests/CustomRoleService/CustomRoleServiceGetCustomRoleRequest.cs` |
| `AkuityCustomroleV1GetCustomRoleResponse` | `src/Akuity/Models/AkuityCustomroleV1GetCustomRoleResponse.cs` |
| `CustomRoleServiceGetCustomRoleError` | `src/Akuity/Errors/CustomRoleServiceGetCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### CustomRoleServiceListCustomRoles

- **Auth**: `options.BasicAuth`
- **Signature**: `CustomRoleServiceListCustomRoles(CustomRoleServiceListCustomRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `organizationId` ← `OrganizationId`
- **Returns**: `AkuityCustomroleV1ListCustomRolesResponse`
- **Error**: `ApiException<CustomRoleServiceListCustomRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomRoleServiceListCustomRolesRequest` | `src/Akuity/Requests/CustomRoleService/CustomRoleServiceListCustomRolesRequest.cs` |
| `AkuityCustomroleV1ListCustomRolesResponse` | `src/Akuity/Models/AkuityCustomroleV1ListCustomRolesResponse.cs` |
| `CustomRoleServiceListCustomRolesError` | `src/Akuity/Errors/CustomRoleServiceListCustomRolesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### CustomRoleServiceUpdateCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `CustomRoleServiceUpdateCustomRole(CustomRoleServiceUpdateCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `AkuityCustomroleV1UpdateCustomRoleResponse`
- **Error**: `ApiException<CustomRoleServiceUpdateCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomRoleServiceUpdateCustomRoleRequest` | `src/Akuity/Requests/CustomRoleService/CustomRoleServiceUpdateCustomRoleRequest.cs` |
| `AkuityCustomroleV1UpdateCustomRoleRequest` | `src/Akuity/Models/AkuityCustomroleV1UpdateCustomRoleRequest.cs` |
| `AkuityCustomroleV1UpdateCustomRoleResponse` | `src/Akuity/Models/AkuityCustomroleV1UpdateCustomRoleResponse.cs` |
| `CustomRoleServiceUpdateCustomRoleError` | `src/Akuity/Errors/CustomRoleServiceUpdateCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |


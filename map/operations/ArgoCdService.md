<!-- Generated file — do not edit; regenerated with the SDK. -->

# ArgoCdService — operations

Accessor: `client.ArgoCdService` · Source: `src/Akuity/Api/ArgoCdService.cs` · 155 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ArgoCdServiceAddonMarketplaceInstall

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceAddonMarketplaceInstall(ArgoCdServiceAddonMarketplaceInstallRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1AddonMarketplaceInstallResponse`
- **Error**: `ApiException<ArgoCdServiceAddonMarketplaceInstallError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceAddonMarketplaceInstallRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceAddonMarketplaceInstallRequest.cs` |
| `AkuityArgocdV1AddonMarketplaceInstallRequest` | `src/Akuity/Models/AkuityArgocdV1AddonMarketplaceInstallRequest.cs` |
| `AkuityArgocdV1AddonMarketplaceInstallResponse` | `src/Akuity/Models/AkuityArgocdV1AddonMarketplaceInstallResponse.cs` |
| `ArgoCdServiceAddonMarketplaceInstallError` | `src/Akuity/Errors/ArgoCdServiceAddonMarketplaceInstallError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceAddonMarketplaceInstall1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceAddonMarketplaceInstall1(ArgoCdServiceAddonMarketplaceInstall1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1AddonMarketplaceInstallResponse`
- **Error**: `ApiException<ArgoCdServiceAddonMarketplaceInstall1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceAddonMarketplaceInstall1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceAddonMarketplaceInstall1Request.cs` |
| `AkuityArgocdV1AddonMarketplaceInstallRequest` | `src/Akuity/Models/AkuityArgocdV1AddonMarketplaceInstallRequest.cs` |
| `AkuityArgocdV1AddonMarketplaceInstallResponse` | `src/Akuity/Models/AkuityArgocdV1AddonMarketplaceInstallResponse.cs` |
| `ArgoCdServiceAddonMarketplaceInstall1Error` | `src/Akuity/Errors/ArgoCdServiceAddonMarketplaceInstall1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceApplyInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceApplyInstance(ArgoCdServiceApplyInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceApplyInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceApplyInstanceRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceApplyInstanceRequest.cs` |
| `AkuityArgocdV1ApplyInstanceRequest` | `src/Akuity/Models/AkuityArgocdV1ApplyInstanceRequest.cs` |
| `ArgoCdServiceApplyInstanceError` | `src/Akuity/Errors/ArgoCdServiceApplyInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceApplyInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceApplyInstance1(ArgoCdServiceApplyInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceApplyInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceApplyInstance1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceApplyInstance1Request.cs` |
| `AkuityArgocdV1ApplyInstanceRequest` | `src/Akuity/Models/AkuityArgocdV1ApplyInstanceRequest.cs` |
| `ArgoCdServiceApplyInstance1Error` | `src/Akuity/Errors/ArgoCdServiceApplyInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceClearAddonStatusSourceHistory

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceClearAddonStatusSourceHistory(ArgoCdServiceClearAddonStatusSourceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1ClearAddonStatusSourceHistoryResponse`
- **Error**: `ApiException<ArgoCdServiceClearAddonStatusSourceHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceClearAddonStatusSourceHistoryRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceClearAddonStatusSourceHistoryRequest.cs` |
| `AkuityArgocdV1ClearAddonStatusSourceHistoryRequest` | `src/Akuity/Models/AkuityArgocdV1ClearAddonStatusSourceHistoryRequest.cs` |
| `AkuityArgocdV1ClearAddonStatusSourceHistoryResponse` | `src/Akuity/Models/AkuityArgocdV1ClearAddonStatusSourceHistoryResponse.cs` |
| `ArgoCdServiceClearAddonStatusSourceHistoryError` | `src/Akuity/Errors/ArgoCdServiceClearAddonStatusSourceHistoryError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceClearAddonStatusSourceHistory1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceClearAddonStatusSourceHistory1(ArgoCdServiceClearAddonStatusSourceHistory1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1ClearAddonStatusSourceHistoryResponse`
- **Error**: `ApiException<ArgoCdServiceClearAddonStatusSourceHistory1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceClearAddonStatusSourceHistory1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceClearAddonStatusSourceHistory1Request.cs` |
| `AkuityArgocdV1ClearAddonStatusSourceHistoryRequest` | `src/Akuity/Models/AkuityArgocdV1ClearAddonStatusSourceHistoryRequest.cs` |
| `AkuityArgocdV1ClearAddonStatusSourceHistoryResponse` | `src/Akuity/Models/AkuityArgocdV1ClearAddonStatusSourceHistoryResponse.cs` |
| `ArgoCdServiceClearAddonStatusSourceHistory1Error` | `src/Akuity/Errors/ArgoCdServiceClearAddonStatusSourceHistory1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceCreateInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceCreateInstance(ArgoCdServiceCreateInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityArgocdV1CreateInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceCreateInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceCreateInstanceRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceRequest.cs` |
| `AkuityArgocdV1CreateInstanceRequest` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceRequest.cs` |
| `AkuityArgocdV1CreateInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceResponse.cs` |
| `ArgoCdServiceCreateInstanceError` | `src/Akuity/Errors/ArgoCdServiceCreateInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceCreateInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceCreateInstance1(ArgoCdServiceCreateInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Body`
- **Returns**: `AkuityArgocdV1CreateInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceCreateInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceCreateInstance1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstance1Request.cs` |
| `AkuityArgocdV1CreateInstanceRequest` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceRequest.cs` |
| `AkuityArgocdV1CreateInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceResponse.cs` |
| `ArgoCdServiceCreateInstance1Error` | `src/Akuity/Errors/ArgoCdServiceCreateInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceCreateInstanceAddonRepo

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceCreateInstanceAddonRepo(ArgoCdServiceCreateInstanceAddonRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1CreateInstanceAddonRepoResponse`
- **Error**: `ApiException<ArgoCdServiceCreateInstanceAddonRepoError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceCreateInstanceAddonRepoRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceAddonRepoRequest.cs` |
| `AkuityArgocdV1CreateInstanceAddonRepoRequest` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceAddonRepoRequest.cs` |
| `AkuityArgocdV1CreateInstanceAddonRepoResponse` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceAddonRepoResponse.cs` |
| `ArgoCdServiceCreateInstanceAddonRepoError` | `src/Akuity/Errors/ArgoCdServiceCreateInstanceAddonRepoError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceCreateInstanceAddonRepo1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceCreateInstanceAddonRepo1(ArgoCdServiceCreateInstanceAddonRepo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1CreateInstanceAddonRepoResponse`
- **Error**: `ApiException<ArgoCdServiceCreateInstanceAddonRepo1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceCreateInstanceAddonRepo1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceAddonRepo1Request.cs` |
| `AkuityArgocdV1CreateInstanceAddonRepoRequest` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceAddonRepoRequest.cs` |
| `AkuityArgocdV1CreateInstanceAddonRepoResponse` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceAddonRepoResponse.cs` |
| `ArgoCdServiceCreateInstanceAddonRepo1Error` | `src/Akuity/Errors/ArgoCdServiceCreateInstanceAddonRepo1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceCreateInstanceCluster

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceCreateInstanceCluster(ArgoCdServiceCreateInstanceClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1CreateInstanceClusterResponse`
- **Error**: `ApiException<ArgoCdServiceCreateInstanceClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceCreateInstanceClusterRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceClusterRequest.cs` |
| `AkuityArgocdV1CreateInstanceClusterRequest` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceClusterRequest.cs` |
| `AkuityArgocdV1CreateInstanceClusterResponse` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceClusterResponse.cs` |
| `ArgoCdServiceCreateInstanceClusterError` | `src/Akuity/Errors/ArgoCdServiceCreateInstanceClusterError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceCreateInstanceCluster1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceCreateInstanceCluster1(ArgoCdServiceCreateInstanceCluster1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1CreateInstanceClusterResponse`
- **Error**: `ApiException<ArgoCdServiceCreateInstanceCluster1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceCreateInstanceCluster1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceCluster1Request.cs` |
| `AkuityArgocdV1CreateInstanceClusterRequest` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceClusterRequest.cs` |
| `AkuityArgocdV1CreateInstanceClusterResponse` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceClusterResponse.cs` |
| `ArgoCdServiceCreateInstanceCluster1Error` | `src/Akuity/Errors/ArgoCdServiceCreateInstanceCluster1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceCreateInstanceRepo

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceCreateInstanceRepo(ArgoCdServiceCreateInstanceRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1CreateInstanceRepoResponse`
- **Error**: `ApiException<ArgoCdServiceCreateInstanceRepoError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceCreateInstanceRepoRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceRepoRequest.cs` |
| `AkuityArgocdV1CreateInstanceRepoRequest` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceRepoRequest.cs` |
| `AkuityArgocdV1CreateInstanceRepoResponse` | `src/Akuity/Models/AkuityArgocdV1CreateInstanceRepoResponse.cs` |
| `ArgoCdServiceCreateInstanceRepoError` | `src/Akuity/Errors/ArgoCdServiceCreateInstanceRepoError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceCreateManagedSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceCreateManagedSecret(ArgoCdServiceCreateManagedSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceCreateManagedSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceCreateManagedSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateManagedSecretRequest.cs` |
| `AkuityArgocdV1CreateManagedSecretRequest` | `src/Akuity/Models/AkuityArgocdV1CreateManagedSecretRequest.cs` |
| `ArgoCdServiceCreateManagedSecretError` | `src/Akuity/Errors/ArgoCdServiceCreateManagedSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteAddonMarketplaceInstall

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteAddonMarketplaceInstall(ArgoCdServiceDeleteAddonMarketplaceInstallRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteAddonMarketplaceInstallError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteAddonMarketplaceInstallRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteAddonMarketplaceInstallRequest.cs` |
| `ArgoCdServiceDeleteAddonMarketplaceInstallError` | `src/Akuity/Errors/ArgoCdServiceDeleteAddonMarketplaceInstallError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteAddonMarketplaceInstall1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteAddonMarketplaceInstall1(ArgoCdServiceDeleteAddonMarketplaceInstall1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteAddonMarketplaceInstall1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteAddonMarketplaceInstall1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteAddonMarketplaceInstall1Request.cs` |
| `ArgoCdServiceDeleteAddonMarketplaceInstall1Error` | `src/Akuity/Errors/ArgoCdServiceDeleteAddonMarketplaceInstall1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstance(ArgoCdServiceDeleteInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceRequest.cs` |
| `ArgoCdServiceDeleteInstanceError` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstance1(ArgoCdServiceDeleteInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstance1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstance1Request.cs` |
| `ArgoCdServiceDeleteInstance1Error` | `src/Akuity/Errors/ArgoCdServiceDeleteInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceAccount

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceAccount(ArgoCdServiceDeleteInstanceAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Name`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceAccountRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAccountRequest.cs` |
| `ArgoCdServiceDeleteInstanceAccountError` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceAccountError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceAccount1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceAccount1(ArgoCdServiceDeleteInstanceAccount1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceAccount1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceAccount1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAccount1Request.cs` |
| `ArgoCdServiceDeleteInstanceAccount1Error` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceAccount1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceAddon

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceAddon(ArgoCdServiceDeleteInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `instanceName` ← `InstanceName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceAddonRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddonRequest.cs` |
| `ArgoCdServiceDeleteInstanceAddonError` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddonError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceAddon1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceAddon1(ArgoCdServiceDeleteInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceName`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `instanceId` ← `InstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceAddon1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceAddon1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddon1Request.cs` |
| `ArgoCdServiceDeleteInstanceAddon1Error` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddon1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceAddon2

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceAddon2(ArgoCdServiceDeleteInstanceAddon2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `instanceName` ← `InstanceName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceAddon2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceAddon2Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddon2Request.cs` |
| `ArgoCdServiceDeleteInstanceAddon2Error` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddon2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceAddonRepo

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceAddonRepo(ArgoCdServiceDeleteInstanceAddonRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceAddonRepoError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceAddonRepoRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddonRepoRequest.cs` |
| `ArgoCdServiceDeleteInstanceAddonRepoError` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddonRepoError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceAddonRepo1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceAddonRepo1(ArgoCdServiceDeleteInstanceAddonRepo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceAddonRepo1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceAddonRepo1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddonRepo1Request.cs` |
| `ArgoCdServiceDeleteInstanceAddonRepo1Error` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddonRepo1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceCluster

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceCluster(ArgoCdServiceDeleteInstanceClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceClusterRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceClusterRequest.cs` |
| `ArgoCdServiceDeleteInstanceClusterError` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceClusterError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteInstanceCluster1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteInstanceCluster1(ArgoCdServiceDeleteInstanceCluster1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteInstanceCluster1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteInstanceCluster1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceCluster1Request.cs` |
| `ArgoCdServiceDeleteInstanceCluster1Error` | `src/Akuity/Errors/ArgoCdServiceDeleteInstanceCluster1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceDeleteManagedSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceDeleteManagedSecret(ArgoCdServiceDeleteManagedSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceDeleteManagedSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceDeleteManagedSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteManagedSecretRequest.cs` |
| `ArgoCdServiceDeleteManagedSecretError` | `src/Akuity/Errors/ArgoCdServiceDeleteManagedSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceExportInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceExportInstance(ArgoCdServiceExportInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1ExportInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceExportInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceExportInstanceRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceExportInstanceRequest.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1ExportInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1ExportInstanceResponse.cs` |
| `ArgoCdServiceExportInstanceError` | `src/Akuity/Errors/ArgoCdServiceExportInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceExportInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceExportInstance1(ArgoCdServiceExportInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`
- **Returns**: `AkuityArgocdV1ExportInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceExportInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceExportInstance1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceExportInstance1Request.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1ExportInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1ExportInstanceResponse.cs` |
| `ArgoCdServiceExportInstance1Error` | `src/Akuity/Errors/ArgoCdServiceExportInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetAiAssistantUsageStats

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetAiAssistantUsageStats(ArgoCdServiceGetAiAssistantUsageStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityArgocdV1GetAiAssistantUsageStatsResponse`
- **Error**: `ApiException<ArgoCdServiceGetAiAssistantUsageStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetAiAssistantUsageStatsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetAiAssistantUsageStatsRequest.cs` |
| `AkuityArgocdV1GetAiAssistantUsageStatsRequest` | `src/Akuity/Models/AkuityArgocdV1GetAiAssistantUsageStatsRequest.cs` |
| `AkuityArgocdV1GetAiAssistantUsageStatsResponse` | `src/Akuity/Models/AkuityArgocdV1GetAiAssistantUsageStatsResponse.cs` |
| `ArgoCdServiceGetAiAssistantUsageStatsError` | `src/Akuity/Errors/ArgoCdServiceGetAiAssistantUsageStatsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetClusterApiServerCaData

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetClusterApiServerCaData(ArgoCdServiceGetClusterApiServerCaDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterName` ← `ClusterName`, `server` ← `Server`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetClusterApiServerCaDataResponse`
- **Error**: `ApiException<ArgoCdServiceGetClusterApiServerCaDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetClusterApiServerCaDataRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetClusterApiServerCaDataRequest.cs` |
| `AkuityArgocdV1GetClusterApiServerCaDataResponse` | `src/Akuity/Models/AkuityArgocdV1GetClusterApiServerCaDataResponse.cs` |
| `ArgoCdServiceGetClusterApiServerCaDataError` | `src/Akuity/Errors/ArgoCdServiceGetClusterApiServerCaDataError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetClusterApiServerCaData1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetClusterApiServerCaData1(ArgoCdServiceGetClusterApiServerCaData1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterName` ← `ClusterName`, `server` ← `Server`
- **Returns**: `AkuityArgocdV1GetClusterApiServerCaDataResponse`
- **Error**: `ApiException<ArgoCdServiceGetClusterApiServerCaData1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetClusterApiServerCaData1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetClusterApiServerCaData1Request.cs` |
| `AkuityArgocdV1GetClusterApiServerCaDataResponse` | `src/Akuity/Models/AkuityArgocdV1GetClusterApiServerCaDataResponse.cs` |
| `ArgoCdServiceGetClusterApiServerCaData1Error` | `src/Akuity/Errors/ArgoCdServiceGetClusterApiServerCaData1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstance(ArgoCdServiceGetInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceRequest.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1GetInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceResponse.cs` |
| `ArgoCdServiceGetInstanceError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstance1(ArgoCdServiceGetInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`
- **Returns**: `AkuityArgocdV1GetInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstance1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstance1Request.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1GetInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceResponse.cs` |
| `ArgoCdServiceGetInstance1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstance2

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstance2(ArgoCdServiceGetInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstance2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstance2Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstance2Request.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1GetInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceResponse.cs` |
| `ArgoCdServiceGetInstance2Error` | `src/Akuity/Errors/ArgoCdServiceGetInstance2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceAddon

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceAddon(ArgoCdServiceGetInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `instanceName` ← `InstanceName`
- **Returns**: `AkuityArgocdV1GetInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceAddonRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddonRequest.cs` |
| `AkuityArgocdV1GetInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceAddonResponse.cs` |
| `ArgoCdServiceGetInstanceAddonError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceAddonError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceAddon1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceAddon1(ArgoCdServiceGetInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceName`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `instanceId` ← `InstanceId`
- **Returns**: `AkuityArgocdV1GetInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceAddon1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceAddon1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddon1Request.cs` |
| `AkuityArgocdV1GetInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceAddonResponse.cs` |
| `ArgoCdServiceGetInstanceAddon1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceAddon1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceAddon2

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceAddon2(ArgoCdServiceGetInstanceAddon2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `instanceName` ← `InstanceName`
- **Returns**: `AkuityArgocdV1GetInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceAddon2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceAddon2Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddon2Request.cs` |
| `AkuityArgocdV1GetInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceAddonResponse.cs` |
| `ArgoCdServiceGetInstanceAddon2Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceAddon2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceAddonRepo

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceAddonRepo(ArgoCdServiceGetInstanceAddonRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Returns**: `AkuityArgocdV1GetInstanceAddonRepoResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceAddonRepoError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceAddonRepoRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddonRepoRequest.cs` |
| `AkuityArgocdV1GetInstanceAddonRepoResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceAddonRepoResponse.cs` |
| `ArgoCdServiceGetInstanceAddonRepoError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceAddonRepoError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceAddonRepo1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceAddonRepo1(ArgoCdServiceGetInstanceAddonRepo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceAddonRepoResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceAddonRepo1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceAddonRepo1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddonRepo1Request.cs` |
| `AkuityArgocdV1GetInstanceAddonRepoResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceAddonRepoResponse.cs` |
| `ArgoCdServiceGetInstanceAddonRepo1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceAddonRepo1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceAppsetSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceAppsetSecret(ArgoCdServiceGetInstanceAppsetSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceAppsetSecretResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceAppsetSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceAppsetSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAppsetSecretRequest.cs` |
| `AkuityArgocdV1GetInstanceAppsetSecretResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceAppsetSecretResponse.cs` |
| `ArgoCdServiceGetInstanceAppsetSecretError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceAppsetSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceAppsetSecret1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceAppsetSecret1(ArgoCdServiceGetInstanceAppsetSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityArgocdV1GetInstanceAppsetSecretResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceAppsetSecret1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceAppsetSecret1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAppsetSecret1Request.cs` |
| `AkuityArgocdV1GetInstanceAppsetSecretResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceAppsetSecretResponse.cs` |
| `ArgoCdServiceGetInstanceAppsetSecret1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceAppsetSecret1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceCluster

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceCluster(ArgoCdServiceGetInstanceClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceClusterResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceClusterRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterRequest.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1GetInstanceClusterResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceClusterResponse.cs` |
| `ArgoCdServiceGetInstanceClusterError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceClusterError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceCluster1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceCluster1(ArgoCdServiceGetInstanceCluster1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`
- **Returns**: `AkuityArgocdV1GetInstanceClusterResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceCluster1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceCluster1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceCluster1Request.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1GetInstanceClusterResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceClusterResponse.cs` |
| `ArgoCdServiceGetInstanceCluster1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceCluster1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceClusterCommand

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceClusterCommand(ArgoCdServiceGetInstanceClusterCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `locationOrigin` ← `LocationOrigin`, `offline` ← `Offline`, `type` ← `Type`, `skipNamespace` ← `SkipNamespace`, `commandFor` ← `CommandFor`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceClusterCommandResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceClusterCommandError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceClusterCommandRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterCommandRequest.cs` |
| `AkuityArgocdV1ClusterCommandFor` | `src/Akuity/Models/Enums/AkuityArgocdV1ClusterCommandFor.cs` |
| `AkuityArgocdV1GetInstanceClusterCommandResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceClusterCommandResponse.cs` |
| `ArgoCdServiceGetInstanceClusterCommandError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceClusterCommandError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceClusterCommand1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceClusterCommand1(ArgoCdServiceGetInstanceClusterCommand1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `locationOrigin` ← `LocationOrigin`, `offline` ← `Offline`, `type` ← `Type`, `skipNamespace` ← `SkipNamespace`, `commandFor` ← `CommandFor`
- **Returns**: `AkuityArgocdV1GetInstanceClusterCommandResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceClusterCommand1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceClusterCommand1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterCommand1Request.cs` |
| `AkuityArgocdV1ClusterCommandFor` | `src/Akuity/Models/Enums/AkuityArgocdV1ClusterCommandFor.cs` |
| `AkuityArgocdV1GetInstanceClusterCommandResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceClusterCommandResponse.cs` |
| `ArgoCdServiceGetInstanceClusterCommand1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceClusterCommand1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceClusterInfo

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceClusterInfo(ArgoCdServiceGetInstanceClusterInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceClusterInfoResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceClusterInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceClusterInfoRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterInfoRequest.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1GetInstanceClusterInfoResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceClusterInfoResponse.cs` |
| `ArgoCdServiceGetInstanceClusterInfoError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceClusterInfoError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceClusterInfo1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceClusterInfo1(ArgoCdServiceGetInstanceClusterInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`
- **Returns**: `AkuityArgocdV1GetInstanceClusterInfoResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceClusterInfo1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceClusterInfo1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterInfo1Request.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityArgocdV1GetInstanceClusterInfoResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceClusterInfoResponse.cs` |
| `ArgoCdServiceGetInstanceClusterInfo1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceClusterInfo1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceClusterManifests

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceClusterManifests(ArgoCdServiceGetInstanceClusterManifestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `offlineInstallation` ← `OfflineInstallation`, `skipNamespace` ← `SkipNamespace`, `workspaceId` ← `WorkspaceId`
- **Returns**: `string`
- **Error**: `ApiException<ArgoCdServiceGetInstanceClusterManifestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceClusterManifestsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterManifestsRequest.cs` |
| `ArgoCdServiceGetInstanceClusterManifestsError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceClusterManifestsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceClusterManifests1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceClusterManifests1(ArgoCdServiceGetInstanceClusterManifests1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `offlineInstallation` ← `OfflineInstallation`, `skipNamespace` ← `SkipNamespace`
- **Returns**: `string`
- **Error**: `ApiException<ArgoCdServiceGetInstanceClusterManifests1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceClusterManifests1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterManifests1Request.cs` |
| `ArgoCdServiceGetInstanceClusterManifests1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceClusterManifests1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceConfigManagementPlugins

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceConfigManagementPlugins(ArgoCdServiceGetInstanceConfigManagementPluginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceConfigManagementPluginsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceConfigManagementPluginsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceConfigManagementPluginsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceConfigManagementPluginsRequest.cs` |
| `AkuityArgocdV1GetInstanceConfigManagementPluginsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceConfigManagementPluginsResponse.cs` |
| `ArgoCdServiceGetInstanceConfigManagementPluginsError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceConfigManagementPluginsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceConfigManagementPlugins1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceConfigManagementPlugins1(ArgoCdServiceGetInstanceConfigManagementPlugins1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityArgocdV1GetInstanceConfigManagementPluginsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceConfigManagementPlugins1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceConfigManagementPlugins1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceConfigManagementPlugins1Request.cs` |
| `AkuityArgocdV1GetInstanceConfigManagementPluginsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceConfigManagementPluginsResponse.cs` |
| `ArgoCdServiceGetInstanceConfigManagementPlugins1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceConfigManagementPlugins1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceCss

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceCss(ArgoCdServiceGetInstanceCssRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceCssResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceCssError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceCssRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceCssRequest.cs` |
| `AkuityArgocdV1GetInstanceCssResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceCssResponse.cs` |
| `ArgoCdServiceGetInstanceCssError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceCssError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceCss1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceCss1(ArgoCdServiceGetInstanceCss1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityArgocdV1GetInstanceCssResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceCss1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceCss1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceCss1Request.cs` |
| `AkuityArgocdV1GetInstanceCssResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceCssResponse.cs` |
| `ArgoCdServiceGetInstanceCss1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceCss1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceImageUpdaterSettings

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceImageUpdaterSettings(ArgoCdServiceGetInstanceImageUpdaterSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceImageUpdaterSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceImageUpdaterSettingsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceImageUpdaterSettingsRequest.cs` |
| `AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse.cs` |
| `ArgoCdServiceGetInstanceImageUpdaterSettingsError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceImageUpdaterSettingsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceImageUpdaterSettings1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceImageUpdaterSettings1(ArgoCdServiceGetInstanceImageUpdaterSettings1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceImageUpdaterSettings1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceImageUpdaterSettings1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceImageUpdaterSettings1Request.cs` |
| `AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse.cs` |
| `ArgoCdServiceGetInstanceImageUpdaterSettings1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceImageUpdaterSettings1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceNotificationCatalog

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceNotificationCatalog(ArgoCdServiceGetInstanceNotificationCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceNotificationCatalogResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceNotificationCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceNotificationCatalogRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationCatalogRequest.cs` |
| `AkuityArgocdV1GetInstanceNotificationCatalogResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationCatalogResponse.cs` |
| `ArgoCdServiceGetInstanceNotificationCatalogError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationCatalogError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceNotificationCatalog1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceNotificationCatalog1(ArgoCdServiceGetInstanceNotificationCatalog1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityArgocdV1GetInstanceNotificationCatalogResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceNotificationCatalog1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceNotificationCatalog1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationCatalog1Request.cs` |
| `AkuityArgocdV1GetInstanceNotificationCatalogResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationCatalogResponse.cs` |
| `ArgoCdServiceGetInstanceNotificationCatalog1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationCatalog1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceNotificationSettings

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceNotificationSettings(ArgoCdServiceGetInstanceNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceNotificationSettingsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceNotificationSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceNotificationSettingsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationSettingsRequest.cs` |
| `AkuityArgocdV1GetInstanceNotificationSettingsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationSettingsResponse.cs` |
| `ArgoCdServiceGetInstanceNotificationSettingsError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationSettingsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceNotificationSettings1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceNotificationSettings1(ArgoCdServiceGetInstanceNotificationSettings1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityArgocdV1GetInstanceNotificationSettingsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceNotificationSettings1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceNotificationSettings1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationSettings1Request.cs` |
| `AkuityArgocdV1GetInstanceNotificationSettingsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationSettingsResponse.cs` |
| `ArgoCdServiceGetInstanceNotificationSettings1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationSettings1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceNotificationSettings2

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceNotificationSettings2(ArgoCdServiceGetInstanceNotificationSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceNotificationSettingsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceNotificationSettings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceNotificationSettings2Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationSettings2Request.cs` |
| `AkuityArgocdV1GetInstanceNotificationSettingsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationSettingsResponse.cs` |
| `ArgoCdServiceGetInstanceNotificationSettings2Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationSettings2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceResourceCustomizations

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceResourceCustomizations(ArgoCdServiceGetInstanceResourceCustomizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1GetInstanceResourceCustomizationsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceResourceCustomizationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceResourceCustomizationsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceResourceCustomizationsRequest.cs` |
| `AkuityArgocdV1GetInstanceResourceCustomizationsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceResourceCustomizationsResponse.cs` |
| `ArgoCdServiceGetInstanceResourceCustomizationsError` | `src/Akuity/Errors/ArgoCdServiceGetInstanceResourceCustomizationsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetInstanceResourceCustomizations1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetInstanceResourceCustomizations1(ArgoCdServiceGetInstanceResourceCustomizations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityArgocdV1GetInstanceResourceCustomizationsResponse`
- **Error**: `ApiException<ArgoCdServiceGetInstanceResourceCustomizations1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetInstanceResourceCustomizations1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceResourceCustomizations1Request.cs` |
| `AkuityArgocdV1GetInstanceResourceCustomizationsResponse` | `src/Akuity/Models/AkuityArgocdV1GetInstanceResourceCustomizationsResponse.cs` |
| `ArgoCdServiceGetInstanceResourceCustomizations1Error` | `src/Akuity/Errors/ArgoCdServiceGetInstanceResourceCustomizations1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetSyncOperationsEvents

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetSyncOperationsEvents(ArgoCdServiceGetSyncOperationsEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityArgocdV1GetSyncOperationsEventsResponse`
- **Error**: `ApiException<ArgoCdServiceGetSyncOperationsEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetSyncOperationsEventsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetSyncOperationsEventsRequest.cs` |
| `AkuityArgocdV1GetSyncOperationsEventsRequest` | `src/Akuity/Models/AkuityArgocdV1GetSyncOperationsEventsRequest.cs` |
| `AkuityArgocdV1GetSyncOperationsEventsResponse` | `src/Akuity/Models/AkuityArgocdV1GetSyncOperationsEventsResponse.cs` |
| `ArgoCdServiceGetSyncOperationsEventsError` | `src/Akuity/Errors/ArgoCdServiceGetSyncOperationsEventsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetSyncOperationsEvents1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetSyncOperationsEvents1(ArgoCdServiceGetSyncOperationsEvents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityArgocdV1GetSyncOperationsEventsResponse`
- **Error**: `ApiException<ArgoCdServiceGetSyncOperationsEvents1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetSyncOperationsEvents1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetSyncOperationsEvents1Request.cs` |
| `AkuityArgocdV1GetSyncOperationsEventsRequest` | `src/Akuity/Models/AkuityArgocdV1GetSyncOperationsEventsRequest.cs` |
| `AkuityArgocdV1GetSyncOperationsEventsResponse` | `src/Akuity/Models/AkuityArgocdV1GetSyncOperationsEventsResponse.cs` |
| `ArgoCdServiceGetSyncOperationsEvents1Error` | `src/Akuity/Errors/ArgoCdServiceGetSyncOperationsEvents1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetSyncOperationsStats

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetSyncOperationsStats(ArgoCdServiceGetSyncOperationsStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityArgocdV1GetSyncOperationsStatsResponse`
- **Error**: `ApiException<ArgoCdServiceGetSyncOperationsStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetSyncOperationsStatsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetSyncOperationsStatsRequest.cs` |
| `AkuityArgocdV1GetSyncOperationsStatsRequest` | `src/Akuity/Models/AkuityArgocdV1GetSyncOperationsStatsRequest.cs` |
| `AkuityArgocdV1GetSyncOperationsStatsResponse` | `src/Akuity/Models/AkuityArgocdV1GetSyncOperationsStatsResponse.cs` |
| `ArgoCdServiceGetSyncOperationsStatsError` | `src/Akuity/Errors/ArgoCdServiceGetSyncOperationsStatsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceGetSyncOperationsStats1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceGetSyncOperationsStats1(ArgoCdServiceGetSyncOperationsStats1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityArgocdV1GetSyncOperationsStatsResponse`
- **Error**: `ApiException<ArgoCdServiceGetSyncOperationsStats1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceGetSyncOperationsStats1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetSyncOperationsStats1Request.cs` |
| `AkuityArgocdV1GetSyncOperationsStatsRequest` | `src/Akuity/Models/AkuityArgocdV1GetSyncOperationsStatsRequest.cs` |
| `AkuityArgocdV1GetSyncOperationsStatsResponse` | `src/Akuity/Models/AkuityArgocdV1GetSyncOperationsStatsResponse.cs` |
| `ArgoCdServiceGetSyncOperationsStats1Error` | `src/Akuity/Errors/ArgoCdServiceGetSyncOperationsStats1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListAddonMarketplaceInstalls

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListAddonMarketplaceInstalls(ArgoCdServiceListAddonMarketplaceInstallsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1ListAddonMarketplaceInstallsResponse`
- **Error**: `ApiException<ArgoCdServiceListAddonMarketplaceInstallsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListAddonMarketplaceInstallsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListAddonMarketplaceInstallsRequest.cs` |
| `AkuityArgocdV1ListAddonMarketplaceInstallsRequest` | `src/Akuity/Models/AkuityArgocdV1ListAddonMarketplaceInstallsRequest.cs` |
| `AkuityArgocdV1ListAddonMarketplaceInstallsResponse` | `src/Akuity/Models/AkuityArgocdV1ListAddonMarketplaceInstallsResponse.cs` |
| `ArgoCdServiceListAddonMarketplaceInstallsError` | `src/Akuity/Errors/ArgoCdServiceListAddonMarketplaceInstallsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListAddonMarketplaceInstalls1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListAddonMarketplaceInstalls1(ArgoCdServiceListAddonMarketplaceInstalls1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1ListAddonMarketplaceInstallsResponse`
- **Error**: `ApiException<ArgoCdServiceListAddonMarketplaceInstalls1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListAddonMarketplaceInstalls1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListAddonMarketplaceInstalls1Request.cs` |
| `AkuityArgocdV1ListAddonMarketplaceInstallsRequest` | `src/Akuity/Models/AkuityArgocdV1ListAddonMarketplaceInstallsRequest.cs` |
| `AkuityArgocdV1ListAddonMarketplaceInstallsResponse` | `src/Akuity/Models/AkuityArgocdV1ListAddonMarketplaceInstallsResponse.cs` |
| `ArgoCdServiceListAddonMarketplaceInstalls1Error` | `src/Akuity/Errors/ArgoCdServiceListAddonMarketplaceInstalls1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceAccounts

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceAccounts(ArgoCdServiceListInstanceAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1ListInstanceAccountsResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceAccountsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAccountsRequest.cs` |
| `AkuityArgocdV1ListInstanceAccountsResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceAccountsResponse.cs` |
| `ArgoCdServiceListInstanceAccountsError` | `src/Akuity/Errors/ArgoCdServiceListInstanceAccountsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceAccounts1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceAccounts1(ArgoCdServiceListInstanceAccounts1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Returns**: `AkuityArgocdV1ListInstanceAccountsResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceAccounts1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceAccounts1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAccounts1Request.cs` |
| `AkuityArgocdV1ListInstanceAccountsResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceAccountsResponse.cs` |
| `ArgoCdServiceListInstanceAccounts1Error` | `src/Akuity/Errors/ArgoCdServiceListInstanceAccounts1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceAddonErrors

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceAddonErrors(ArgoCdServiceListInstanceAddonErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityArgocdV1ListInstanceAddonErrorsResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceAddonErrorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceAddonErrorsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonErrorsRequest.cs` |
| `AkuityArgocdV1ListInstanceAddonErrorsResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceAddonErrorsResponse.cs` |
| `ArgoCdServiceListInstanceAddonErrorsError` | `src/Akuity/Errors/ArgoCdServiceListInstanceAddonErrorsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceAddonErrors1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceAddonErrors1(ArgoCdServiceListInstanceAddonErrors1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityArgocdV1ListInstanceAddonErrorsResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceAddonErrors1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceAddonErrors1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonErrors1Request.cs` |
| `AkuityArgocdV1ListInstanceAddonErrorsResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceAddonErrorsResponse.cs` |
| `ArgoCdServiceListInstanceAddonErrors1Error` | `src/Akuity/Errors/ArgoCdServiceListInstanceAddonErrors1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceAddonRepos

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceAddonRepos(ArgoCdServiceListInstanceAddonReposRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityArgocdV1ListInstanceAddonReposResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceAddonReposError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceAddonReposRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonReposRequest.cs` |
| `AkuityArgocdV1ListInstanceAddonReposResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceAddonReposResponse.cs` |
| `ArgoCdServiceListInstanceAddonReposError` | `src/Akuity/Errors/ArgoCdServiceListInstanceAddonReposError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceAddonRepos1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceAddonRepos1(ArgoCdServiceListInstanceAddonRepos1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityArgocdV1ListInstanceAddonReposResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceAddonRepos1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceAddonRepos1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonRepos1Request.cs` |
| `AkuityArgocdV1ListInstanceAddonReposResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceAddonReposResponse.cs` |
| `ArgoCdServiceListInstanceAddonRepos1Error` | `src/Akuity/Errors/ArgoCdServiceListInstanceAddonRepos1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceAddons

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceAddons(ArgoCdServiceListInstanceAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityArgocdV1ListInstanceAddonsResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceAddonsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceAddonsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonsRequest.cs` |
| `AkuityArgocdV1ListInstanceAddonsResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceAddonsResponse.cs` |
| `ArgoCdServiceListInstanceAddonsError` | `src/Akuity/Errors/ArgoCdServiceListInstanceAddonsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceAddons1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceAddons1(ArgoCdServiceListInstanceAddons1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityArgocdV1ListInstanceAddonsResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceAddons1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceAddons1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddons1Request.cs` |
| `AkuityArgocdV1ListInstanceAddonsResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceAddonsResponse.cs` |
| `ArgoCdServiceListInstanceAddons1Error` | `src/Akuity/Errors/ArgoCdServiceListInstanceAddons1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceClusters

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceClusters(ArgoCdServiceListInstanceClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1ListInstanceClustersResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceClustersRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceClustersRequest.cs` |
| `AkuityArgocdV1ListInstanceClustersResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceClustersResponse.cs` |
| `ArgoCdServiceListInstanceClustersError` | `src/Akuity/Errors/ArgoCdServiceListInstanceClustersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceClusters1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceClusters1(ArgoCdServiceListInstanceClusters1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Returns**: `AkuityArgocdV1ListInstanceClustersResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceClusters1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceClusters1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceClusters1Request.cs` |
| `AkuityArgocdV1ListInstanceClustersResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceClustersResponse.cs` |
| `ArgoCdServiceListInstanceClusters1Error` | `src/Akuity/Errors/ArgoCdServiceListInstanceClusters1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceManagedSecrets

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceManagedSecrets(ArgoCdServiceListInstanceManagedSecretsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Returns**: `AkuityArgocdV1ListInstanceManagedSecretsResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceManagedSecretsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceManagedSecretsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceManagedSecretsRequest.cs` |
| `AkuityArgocdV1ListInstanceManagedSecretsResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceManagedSecretsResponse.cs` |
| `ArgoCdServiceListInstanceManagedSecretsError` | `src/Akuity/Errors/ArgoCdServiceListInstanceManagedSecretsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceRepos

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceRepos(ArgoCdServiceListInstanceReposRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Returns**: `AkuityArgocdV1ListInstanceReposResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceReposError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstanceReposRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceReposRequest.cs` |
| `AkuityArgocdV1ListInstanceReposResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceReposResponse.cs` |
| `ArgoCdServiceListInstanceReposError` | `src/Akuity/Errors/ArgoCdServiceListInstanceReposError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstanceVersions

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstanceVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuityArgocdV1ListInstanceVersionsResponse`
- **Error**: `ApiException<ArgoCdServiceListInstanceVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuityArgocdV1ListInstanceVersionsResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstanceVersionsResponse.cs` |
| `ArgoCdServiceListInstanceVersionsError` | `src/Akuity/Errors/ArgoCdServiceListInstanceVersionsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstances

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstances(ArgoCdServiceListInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1ListInstancesResponse`
- **Error**: `ApiException<ArgoCdServiceListInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstancesRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstancesRequest.cs` |
| `AkuityArgocdV1ListInstancesResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstancesResponse.cs` |
| `ArgoCdServiceListInstancesError` | `src/Akuity/Errors/ArgoCdServiceListInstancesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstances1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstances1(ArgoCdServiceListInstances1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`
- **Returns**: `AkuityArgocdV1ListInstancesResponse`
- **Error**: `ApiException<ArgoCdServiceListInstances1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstances1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstances1Request.cs` |
| `AkuityArgocdV1ListInstancesResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstancesResponse.cs` |
| `ArgoCdServiceListInstances1Error` | `src/Akuity/Errors/ArgoCdServiceListInstances1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceListInstances2

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceListInstances2(ArgoCdServiceListInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1ListInstancesResponse`
- **Error**: `ApiException<ArgoCdServiceListInstances2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceListInstances2Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstances2Request.cs` |
| `AkuityArgocdV1ListInstancesResponse` | `src/Akuity/Models/AkuityArgocdV1ListInstancesResponse.cs` |
| `ArgoCdServiceListInstances2Error` | `src/Akuity/Errors/ArgoCdServiceListInstances2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstance(ArgoCdServicePatchInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1PatchInstanceResponse`
- **Error**: `ApiException<ArgoCdServicePatchInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceRequest.cs` |
| `AkuityArgocdV1PatchInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceResponse.cs` |
| `ArgoCdServicePatchInstanceError` | `src/Akuity/Errors/ArgoCdServicePatchInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstance1(ArgoCdServicePatchInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1PatchInstanceResponse`
- **Error**: `ApiException<ArgoCdServicePatchInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstance1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstance1Request.cs` |
| `AkuityArgocdV1PatchInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceResponse.cs` |
| `ArgoCdServicePatchInstance1Error` | `src/Akuity/Errors/ArgoCdServicePatchInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstance2

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstance2(ArgoCdServicePatchInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1PatchInstanceResponse`
- **Error**: `ApiException<ArgoCdServicePatchInstance2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstance2Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstance2Request.cs` |
| `AkuityArgocdV1PatchInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceResponse.cs` |
| `ArgoCdServicePatchInstance2Error` | `src/Akuity/Errors/ArgoCdServicePatchInstance2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceAddon

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceAddon(ArgoCdServicePatchInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1PatchInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServicePatchInstanceAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceAddonRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceAddonRequest.cs` |
| `AkuityArgocdV1PatchInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceAddonResponse.cs` |
| `ArgoCdServicePatchInstanceAddonError` | `src/Akuity/Errors/ArgoCdServicePatchInstanceAddonError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceAddon1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceAddon1(ArgoCdServicePatchInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1PatchInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServicePatchInstanceAddon1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceAddon1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceAddon1Request.cs` |
| `AkuityArgocdV1PatchInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceAddonResponse.cs` |
| `ArgoCdServicePatchInstanceAddon1Error` | `src/Akuity/Errors/ArgoCdServicePatchInstanceAddon1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceAppsetSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceAppsetSecret(ArgoCdServicePatchInstanceAppsetSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchInstanceAppsetSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceAppsetSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceAppsetSecretRequest.cs` |
| `AkuityArgocdV1PatchInstanceAppsetSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceAppsetSecretRequest.cs` |
| `ArgoCdServicePatchInstanceAppsetSecretError` | `src/Akuity/Errors/ArgoCdServicePatchInstanceAppsetSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceAppsetSecret1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceAppsetSecret1(ArgoCdServicePatchInstanceAppsetSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchInstanceAppsetSecret1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceAppsetSecret1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceAppsetSecret1Request.cs` |
| `AkuityArgocdV1PatchInstanceAppsetSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceAppsetSecretRequest.cs` |
| `ArgoCdServicePatchInstanceAppsetSecret1Error` | `src/Akuity/Errors/ArgoCdServicePatchInstanceAppsetSecret1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceImageUpdaterSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceImageUpdaterSecret(ArgoCdServicePatchInstanceImageUpdaterSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchInstanceImageUpdaterSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceImageUpdaterSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceImageUpdaterSecretRequest.cs` |
| `AkuityArgocdV1PatchInstanceImageUpdaterSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceImageUpdaterSecretRequest.cs` |
| `ArgoCdServicePatchInstanceImageUpdaterSecretError` | `src/Akuity/Errors/ArgoCdServicePatchInstanceImageUpdaterSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceImageUpdaterSecret1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceImageUpdaterSecret1(ArgoCdServicePatchInstanceImageUpdaterSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchInstanceImageUpdaterSecret1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceImageUpdaterSecret1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceImageUpdaterSecret1Request.cs` |
| `AkuityArgocdV1PatchInstanceImageUpdaterSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceImageUpdaterSecretRequest.cs` |
| `ArgoCdServicePatchInstanceImageUpdaterSecret1Error` | `src/Akuity/Errors/ArgoCdServicePatchInstanceImageUpdaterSecret1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceNotificationSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceNotificationSecret(ArgoCdServicePatchInstanceNotificationSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchInstanceNotificationSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceNotificationSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceNotificationSecretRequest.cs` |
| `AkuityArgocdV1PatchInstanceNotificationSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceNotificationSecretRequest.cs` |
| `ArgoCdServicePatchInstanceNotificationSecretError` | `src/Akuity/Errors/ArgoCdServicePatchInstanceNotificationSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceNotificationSecret1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceNotificationSecret1(ArgoCdServicePatchInstanceNotificationSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchInstanceNotificationSecret1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceNotificationSecret1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceNotificationSecret1Request.cs` |
| `AkuityArgocdV1PatchInstanceNotificationSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceNotificationSecretRequest.cs` |
| `ArgoCdServicePatchInstanceNotificationSecret1Error` | `src/Akuity/Errors/ArgoCdServicePatchInstanceNotificationSecret1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceSecret(ArgoCdServicePatchInstanceSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchInstanceSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceSecretRequest.cs` |
| `AkuityArgocdV1PatchInstanceSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceSecretRequest.cs` |
| `ArgoCdServicePatchInstanceSecretError` | `src/Akuity/Errors/ArgoCdServicePatchInstanceSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchInstanceSecret1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchInstanceSecret1(ArgoCdServicePatchInstanceSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchInstanceSecret1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchInstanceSecret1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceSecret1Request.cs` |
| `AkuityArgocdV1PatchInstanceSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchInstanceSecretRequest.cs` |
| `ArgoCdServicePatchInstanceSecret1Error` | `src/Akuity/Errors/ArgoCdServicePatchInstanceSecret1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServicePatchManagedSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServicePatchManagedSecret(ArgoCdServicePatchManagedSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Name`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServicePatchManagedSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServicePatchManagedSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchManagedSecretRequest.cs` |
| `AkuityArgocdV1PatchManagedSecretRequest` | `src/Akuity/Models/AkuityArgocdV1PatchManagedSecretRequest.cs` |
| `ArgoCdServicePatchManagedSecretError` | `src/Akuity/Errors/ArgoCdServicePatchManagedSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRefreshInstanceAddon

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRefreshInstanceAddon(ArgoCdServiceRefreshInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1RefreshInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServiceRefreshInstanceAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRefreshInstanceAddonRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRefreshInstanceAddonRequest.cs` |
| `AkuityArgocdV1RefreshInstanceAddonRequest` | `src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonRequest.cs` |
| `AkuityArgocdV1RefreshInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonResponse.cs` |
| `ArgoCdServiceRefreshInstanceAddonError` | `src/Akuity/Errors/ArgoCdServiceRefreshInstanceAddonError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRefreshInstanceAddon1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRefreshInstanceAddon1(ArgoCdServiceRefreshInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1RefreshInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServiceRefreshInstanceAddon1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRefreshInstanceAddon1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRefreshInstanceAddon1Request.cs` |
| `AkuityArgocdV1RefreshInstanceAddonRequest` | `src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonRequest.cs` |
| `AkuityArgocdV1RefreshInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonResponse.cs` |
| `ArgoCdServiceRefreshInstanceAddon1Error` | `src/Akuity/Errors/ArgoCdServiceRefreshInstanceAddon1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRefreshInstanceAddonRepo

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRefreshInstanceAddonRepo(ArgoCdServiceRefreshInstanceAddonRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1RefreshInstanceAddonRepoResponse`
- **Error**: `ApiException<ArgoCdServiceRefreshInstanceAddonRepoError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRefreshInstanceAddonRepoRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRefreshInstanceAddonRepoRequest.cs` |
| `AkuityArgocdV1RefreshInstanceAddonRepoRequest` | `src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonRepoRequest.cs` |
| `AkuityArgocdV1RefreshInstanceAddonRepoResponse` | `src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonRepoResponse.cs` |
| `ArgoCdServiceRefreshInstanceAddonRepoError` | `src/Akuity/Errors/ArgoCdServiceRefreshInstanceAddonRepoError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRefreshInstanceAddonRepo1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRefreshInstanceAddonRepo1(ArgoCdServiceRefreshInstanceAddonRepo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1RefreshInstanceAddonRepoResponse`
- **Error**: `ApiException<ArgoCdServiceRefreshInstanceAddonRepo1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRefreshInstanceAddonRepo1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRefreshInstanceAddonRepo1Request.cs` |
| `AkuityArgocdV1RefreshInstanceAddonRepoRequest` | `src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonRepoRequest.cs` |
| `AkuityArgocdV1RefreshInstanceAddonRepoResponse` | `src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonRepoResponse.cs` |
| `ArgoCdServiceRefreshInstanceAddonRepo1Error` | `src/Akuity/Errors/ArgoCdServiceRefreshInstanceAddonRepo1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRegenerateInstanceAccountPassword

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRegenerateInstanceAccountPassword(ArgoCdServiceRegenerateInstanceAccountPasswordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Name`, `Body`
- **Returns**: `AkuityArgocdV1RegenerateInstanceAccountPasswordResponse`
- **Error**: `ApiException<ArgoCdServiceRegenerateInstanceAccountPasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRegenerateInstanceAccountPasswordRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRegenerateInstanceAccountPasswordRequest.cs` |
| `AkuityArgocdV1RegenerateInstanceAccountPasswordRequest` | `src/Akuity/Models/AkuityArgocdV1RegenerateInstanceAccountPasswordRequest.cs` |
| `AkuityArgocdV1RegenerateInstanceAccountPasswordResponse` | `src/Akuity/Models/AkuityArgocdV1RegenerateInstanceAccountPasswordResponse.cs` |
| `ArgoCdServiceRegenerateInstanceAccountPasswordError` | `src/Akuity/Errors/ArgoCdServiceRegenerateInstanceAccountPasswordError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRegenerateInstanceAccountPassword1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRegenerateInstanceAccountPassword1(ArgoCdServiceRegenerateInstanceAccountPassword1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Name`, `Body`
- **Returns**: `AkuityArgocdV1RegenerateInstanceAccountPasswordResponse`
- **Error**: `ApiException<ArgoCdServiceRegenerateInstanceAccountPassword1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRegenerateInstanceAccountPassword1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRegenerateInstanceAccountPassword1Request.cs` |
| `AkuityArgocdV1RegenerateInstanceAccountPasswordRequest` | `src/Akuity/Models/AkuityArgocdV1RegenerateInstanceAccountPasswordRequest.cs` |
| `AkuityArgocdV1RegenerateInstanceAccountPasswordResponse` | `src/Akuity/Models/AkuityArgocdV1RegenerateInstanceAccountPasswordResponse.cs` |
| `ArgoCdServiceRegenerateInstanceAccountPassword1Error` | `src/Akuity/Errors/ArgoCdServiceRegenerateInstanceAccountPassword1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRegenerateManifests

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRegenerateManifests(ArgoCdServiceRegenerateManifestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1RegenerateManifestsResponse`
- **Error**: `ApiException<ArgoCdServiceRegenerateManifestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRegenerateManifestsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRegenerateManifestsRequest.cs` |
| `AkuityArgocdV1RegenerateManifestsRequest` | `src/Akuity/Models/AkuityArgocdV1RegenerateManifestsRequest.cs` |
| `AkuityArgocdV1RegenerateManifestsResponse` | `src/Akuity/Models/AkuityArgocdV1RegenerateManifestsResponse.cs` |
| `ArgoCdServiceRegenerateManifestsError` | `src/Akuity/Errors/ArgoCdServiceRegenerateManifestsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRegenerateManifests1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRegenerateManifests1(ArgoCdServiceRegenerateManifests1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1RegenerateManifestsResponse`
- **Error**: `ApiException<ArgoCdServiceRegenerateManifests1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRegenerateManifests1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRegenerateManifests1Request.cs` |
| `AkuityArgocdV1RegenerateManifestsRequest` | `src/Akuity/Models/AkuityArgocdV1RegenerateManifestsRequest.cs` |
| `AkuityArgocdV1RegenerateManifestsResponse` | `src/Akuity/Models/AkuityArgocdV1RegenerateManifestsResponse.cs` |
| `ArgoCdServiceRegenerateManifests1Error` | `src/Akuity/Errors/ArgoCdServiceRegenerateManifests1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRotateInstanceClusterCredentials

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRotateInstanceClusterCredentials(ArgoCdServiceRotateInstanceClusterCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1RotateInstanceClusterCredentialsResponse`
- **Error**: `ApiException<ArgoCdServiceRotateInstanceClusterCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRotateInstanceClusterCredentialsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRotateInstanceClusterCredentialsRequest.cs` |
| `AkuityArgocdV1RotateInstanceClusterCredentialsRequest` | `src/Akuity/Models/AkuityArgocdV1RotateInstanceClusterCredentialsRequest.cs` |
| `AkuityArgocdV1RotateInstanceClusterCredentialsResponse` | `src/Akuity/Models/AkuityArgocdV1RotateInstanceClusterCredentialsResponse.cs` |
| `ArgoCdServiceRotateInstanceClusterCredentialsError` | `src/Akuity/Errors/ArgoCdServiceRotateInstanceClusterCredentialsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceRotateInstanceClusterCredentials1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceRotateInstanceClusterCredentials1(ArgoCdServiceRotateInstanceClusterCredentials1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityArgocdV1RotateInstanceClusterCredentialsResponse`
- **Error**: `ApiException<ArgoCdServiceRotateInstanceClusterCredentials1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceRotateInstanceClusterCredentials1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceRotateInstanceClusterCredentials1Request.cs` |
| `AkuityArgocdV1RotateInstanceClusterCredentialsRequest` | `src/Akuity/Models/AkuityArgocdV1RotateInstanceClusterCredentialsRequest.cs` |
| `AkuityArgocdV1RotateInstanceClusterCredentialsResponse` | `src/Akuity/Models/AkuityArgocdV1RotateInstanceClusterCredentialsResponse.cs` |
| `ArgoCdServiceRotateInstanceClusterCredentials1Error` | `src/Akuity/Errors/ArgoCdServiceRotateInstanceClusterCredentials1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceSetClusterMaintenanceMode

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceSetClusterMaintenanceMode(ArgoCdServiceSetClusterMaintenanceModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceSetClusterMaintenanceModeError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceSetClusterMaintenanceModeRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceSetClusterMaintenanceModeRequest.cs` |
| `AkuityArgocdV1SetClusterMaintenanceModeRequest` | `src/Akuity/Models/AkuityArgocdV1SetClusterMaintenanceModeRequest.cs` |
| `ArgoCdServiceSetClusterMaintenanceModeError` | `src/Akuity/Errors/ArgoCdServiceSetClusterMaintenanceModeError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceSetClusterMaintenanceMode1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceSetClusterMaintenanceMode1(ArgoCdServiceSetClusterMaintenanceMode1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceSetClusterMaintenanceMode1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceSetClusterMaintenanceMode1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceSetClusterMaintenanceMode1Request.cs` |
| `AkuityArgocdV1SetClusterMaintenanceModeRequest` | `src/Akuity/Models/AkuityArgocdV1SetClusterMaintenanceModeRequest.cs` |
| `ArgoCdServiceSetClusterMaintenanceMode1Error` | `src/Akuity/Errors/ArgoCdServiceSetClusterMaintenanceMode1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateAddonMarketplaceInstall

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateAddonMarketplaceInstall(ArgoCdServiceUpdateAddonMarketplaceInstallRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateAddonMarketplaceInstallResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateAddonMarketplaceInstallError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateAddonMarketplaceInstallRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateAddonMarketplaceInstallRequest.cs` |
| `AkuityArgocdV1UpdateAddonMarketplaceInstallRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateAddonMarketplaceInstallRequest.cs` |
| `AkuityArgocdV1UpdateAddonMarketplaceInstallResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateAddonMarketplaceInstallResponse.cs` |
| `ArgoCdServiceUpdateAddonMarketplaceInstallError` | `src/Akuity/Errors/ArgoCdServiceUpdateAddonMarketplaceInstallError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateAddonMarketplaceInstall1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateAddonMarketplaceInstall1(ArgoCdServiceUpdateAddonMarketplaceInstall1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateAddonMarketplaceInstallResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateAddonMarketplaceInstall1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateAddonMarketplaceInstall1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateAddonMarketplaceInstall1Request.cs` |
| `AkuityArgocdV1UpdateAddonMarketplaceInstallRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateAddonMarketplaceInstallRequest.cs` |
| `AkuityArgocdV1UpdateAddonMarketplaceInstallResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateAddonMarketplaceInstallResponse.cs` |
| `ArgoCdServiceUpdateAddonMarketplaceInstall1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateAddonMarketplaceInstall1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstance(ArgoCdServiceUpdateInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceRequest.cs` |
| `AkuityArgocdV1UpdateInstanceRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceRequest.cs` |
| `AkuityArgocdV1UpdateInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceResponse.cs` |
| `ArgoCdServiceUpdateInstanceError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstance1(ArgoCdServiceUpdateInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstance1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstance1Request.cs` |
| `AkuityArgocdV1UpdateInstanceRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceRequest.cs` |
| `AkuityArgocdV1UpdateInstanceResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceResponse.cs` |
| `ArgoCdServiceUpdateInstance1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceAccountPassword

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceAccountPassword(ArgoCdServiceUpdateInstanceAccountPasswordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Name`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceAccountPasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceAccountPasswordRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceAccountPasswordRequest.cs` |
| `AkuityArgocdV1UpdateInstanceAccountPasswordRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceAccountPasswordRequest.cs` |
| `ArgoCdServiceUpdateInstanceAccountPasswordError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceAccountPasswordError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceAccountPassword1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceAccountPassword1(ArgoCdServiceUpdateInstanceAccountPassword1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Name`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceAccountPassword1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceAccountPassword1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceAccountPassword1Request.cs` |
| `AkuityArgocdV1UpdateInstanceAccountPasswordRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceAccountPasswordRequest.cs` |
| `ArgoCdServiceUpdateInstanceAccountPassword1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceAccountPassword1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceAddon

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceAddon(ArgoCdServiceUpdateInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceAddonError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceAddonRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceAddonRequest.cs` |
| `AkuityArgocdV1UpdateInstanceAddonRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceAddonRequest.cs` |
| `AkuityArgocdV1UpdateInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceAddonResponse.cs` |
| `ArgoCdServiceUpdateInstanceAddonError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceAddonError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceAddon1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceAddon1(ArgoCdServiceUpdateInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceAddonResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceAddon1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceAddon1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceAddon1Request.cs` |
| `AkuityArgocdV1UpdateInstanceAddonRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceAddonRequest.cs` |
| `AkuityArgocdV1UpdateInstanceAddonResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceAddonResponse.cs` |
| `ArgoCdServiceUpdateInstanceAddon1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceAddon1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceCluster

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceCluster(ArgoCdServiceUpdateInstanceClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceClusterResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceClusterRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClusterRequest.cs` |
| `AkuityArgocdV1UpdateInstanceClusterRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClusterRequest.cs` |
| `AkuityArgocdV1UpdateInstanceClusterResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClusterResponse.cs` |
| `ArgoCdServiceUpdateInstanceClusterError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceClusterError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceCluster1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceCluster1(ArgoCdServiceUpdateInstanceCluster1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceClusterResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceCluster1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceCluster1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceCluster1Request.cs` |
| `AkuityArgocdV1UpdateInstanceClusterRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClusterRequest.cs` |
| `AkuityArgocdV1UpdateInstanceClusterResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClusterResponse.cs` |
| `ArgoCdServiceUpdateInstanceCluster1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceCluster1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceClusterSupportAccess

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceClusterSupportAccess(ArgoCdServiceUpdateInstanceClusterSupportAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceClusterSupportAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceClusterSupportAccessRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClusterSupportAccessRequest.cs` |
| `AkuityArgocdV1UpdateInstanceClusterSupportAccessRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClusterSupportAccessRequest.cs` |
| `ArgoCdServiceUpdateInstanceClusterSupportAccessError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceClusterSupportAccessError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceClusterSupportAccess1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceClusterSupportAccess1(ArgoCdServiceUpdateInstanceClusterSupportAccess1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceClusterSupportAccess1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceClusterSupportAccess1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClusterSupportAccess1Request.cs` |
| `AkuityArgocdV1UpdateInstanceClusterSupportAccessRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClusterSupportAccessRequest.cs` |
| `ArgoCdServiceUpdateInstanceClusterSupportAccess1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceClusterSupportAccess1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceClusters

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceClusters(ArgoCdServiceUpdateInstanceClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceClustersResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceClustersRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClustersRequest.cs` |
| `AkuityArgocdV1UpdateInstanceClustersRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClustersRequest.cs` |
| `AkuityArgocdV1UpdateInstanceClustersResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClustersResponse.cs` |
| `ArgoCdServiceUpdateInstanceClustersError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceClustersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceClusters1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceClusters1(ArgoCdServiceUpdateInstanceClusters1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceClustersResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceClusters1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceClusters1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClusters1Request.cs` |
| `AkuityArgocdV1UpdateInstanceClustersRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClustersRequest.cs` |
| `AkuityArgocdV1UpdateInstanceClustersResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClustersResponse.cs` |
| `ArgoCdServiceUpdateInstanceClusters1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceClusters1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceClustersAgentVersion

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceClustersAgentVersion(ArgoCdServiceUpdateInstanceClustersAgentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceClustersAgentVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceClustersAgentVersionRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClustersAgentVersionRequest.cs` |
| `AkuityArgocdV1UpdateInstanceClustersAgentVersionRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClustersAgentVersionRequest.cs` |
| `ArgoCdServiceUpdateInstanceClustersAgentVersionError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceClustersAgentVersionError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceClustersAgentVersion1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceClustersAgentVersion1(ArgoCdServiceUpdateInstanceClustersAgentVersion1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceClustersAgentVersion1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceClustersAgentVersion1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClustersAgentVersion1Request.cs` |
| `AkuityArgocdV1UpdateInstanceClustersAgentVersionRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceClustersAgentVersionRequest.cs` |
| `ArgoCdServiceUpdateInstanceClustersAgentVersion1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceClustersAgentVersion1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceConfigManagementPlugins

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceConfigManagementPlugins(ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceConfigManagementPluginsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest.cs` |
| `AkuityArgocdV1UpdateInstanceConfigManagementPluginsRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceConfigManagementPluginsRequest.cs` |
| `ArgoCdServiceUpdateInstanceConfigManagementPluginsError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceConfigManagementPluginsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceConfigManagementPlugins1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceConfigManagementPlugins1(ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceConfigManagementPlugins1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request.cs` |
| `AkuityArgocdV1UpdateInstanceConfigManagementPluginsRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceConfigManagementPluginsRequest.cs` |
| `ArgoCdServiceUpdateInstanceConfigManagementPlugins1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceConfigManagementPlugins1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceCss

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceCss(ArgoCdServiceUpdateInstanceCssRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceCssResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceCssError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceCssRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceCssRequest.cs` |
| `AkuityArgocdV1UpdateInstanceCssRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceCssRequest.cs` |
| `AkuityArgocdV1UpdateInstanceCssResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceCssResponse.cs` |
| `ArgoCdServiceUpdateInstanceCssError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceCssError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceCss1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceCss1(ArgoCdServiceUpdateInstanceCss1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityArgocdV1UpdateInstanceCssResponse`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceCss1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceCss1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceCss1Request.cs` |
| `AkuityArgocdV1UpdateInstanceCssRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceCssRequest.cs` |
| `AkuityArgocdV1UpdateInstanceCssResponse` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceCssResponse.cs` |
| `ArgoCdServiceUpdateInstanceCss1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceCss1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceImageUpdaterConfig

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceImageUpdaterConfig(ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceImageUpdaterConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest.cs` |
| `AkuityArgocdV1UpdateInstanceImageUpdaterConfigRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceImageUpdaterConfigRequest.cs` |
| `ArgoCdServiceUpdateInstanceImageUpdaterConfigError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceImageUpdaterConfigError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceImageUpdaterConfig1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceImageUpdaterConfig1(ArgoCdServiceUpdateInstanceImageUpdaterConfig1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceImageUpdaterConfig1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceImageUpdaterConfig1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceImageUpdaterConfig1Request.cs` |
| `AkuityArgocdV1UpdateInstanceImageUpdaterConfigRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceImageUpdaterConfigRequest.cs` |
| `ArgoCdServiceUpdateInstanceImageUpdaterConfig1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceImageUpdaterConfig1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceImageUpdaterSshConfig

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceImageUpdaterSshConfig(ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceImageUpdaterSshConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest.cs` |
| `AkuityArgocdV1UpdateInstanceImageUpdaterSshConfigRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceImageUpdaterSshConfigRequest.cs` |
| `ArgoCdServiceUpdateInstanceImageUpdaterSshConfigError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceImageUpdaterSshConfigError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1(ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Request.cs` |
| `AkuityArgocdV1UpdateInstanceImageUpdaterSshConfigRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceImageUpdaterSshConfigRequest.cs` |
| `ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceNotificationConfig

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceNotificationConfig(ArgoCdServiceUpdateInstanceNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceNotificationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceNotificationConfigRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceNotificationConfigRequest.cs` |
| `AkuityArgocdV1UpdateInstanceNotificationConfigRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceNotificationConfigRequest.cs` |
| `ArgoCdServiceUpdateInstanceNotificationConfigError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceNotificationConfigError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceNotificationConfig1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceNotificationConfig1(ArgoCdServiceUpdateInstanceNotificationConfig1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceNotificationConfig1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceNotificationConfig1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceNotificationConfig1Request.cs` |
| `AkuityArgocdV1UpdateInstanceNotificationConfigRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceNotificationConfigRequest.cs` |
| `ArgoCdServiceUpdateInstanceNotificationConfig1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceNotificationConfig1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceResourceCustomizations

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceResourceCustomizations(ArgoCdServiceUpdateInstanceResourceCustomizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceResourceCustomizationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceResourceCustomizationsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceResourceCustomizationsRequest.cs` |
| `AkuityArgocdV1UpdateInstanceResourceCustomizationsRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceResourceCustomizationsRequest.cs` |
| `ArgoCdServiceUpdateInstanceResourceCustomizationsError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceResourceCustomizationsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceResourceCustomizations1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceResourceCustomizations1(ArgoCdServiceUpdateInstanceResourceCustomizations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceResourceCustomizations1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceResourceCustomizations1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceResourceCustomizations1Request.cs` |
| `AkuityArgocdV1UpdateInstanceResourceCustomizationsRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceResourceCustomizationsRequest.cs` |
| `ArgoCdServiceUpdateInstanceResourceCustomizations1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceResourceCustomizations1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceWorkspace

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceWorkspace(ArgoCdServiceUpdateInstanceWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceWorkspaceRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceWorkspaceRequest.cs` |
| `AkuityArgocdV1UpdateInstanceWorkspaceRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceWorkspaceRequest.cs` |
| `ArgoCdServiceUpdateInstanceWorkspaceError` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceWorkspaceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateInstanceWorkspace1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateInstanceWorkspace1(ArgoCdServiceUpdateInstanceWorkspace1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateInstanceWorkspace1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateInstanceWorkspace1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceWorkspace1Request.cs` |
| `AkuityArgocdV1UpdateInstanceWorkspaceRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateInstanceWorkspaceRequest.cs` |
| `ArgoCdServiceUpdateInstanceWorkspace1Error` | `src/Akuity/Errors/ArgoCdServiceUpdateInstanceWorkspace1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpdateManagedSecret

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpdateManagedSecret(ArgoCdServiceUpdateManagedSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Name`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ArgoCdServiceUpdateManagedSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpdateManagedSecretRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateManagedSecretRequest.cs` |
| `AkuityArgocdV1UpdateManagedSecretRequest` | `src/Akuity/Models/AkuityArgocdV1UpdateManagedSecretRequest.cs` |
| `ArgoCdServiceUpdateManagedSecretError` | `src/Akuity/Errors/ArgoCdServiceUpdateManagedSecretError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpsertInstanceAccount

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpsertInstanceAccount(ArgoCdServiceUpsertInstanceAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Name`, `Body`
- **Returns**: `AkuityArgocdV1UpsertInstanceAccountResponse`
- **Error**: `ApiException<ArgoCdServiceUpsertInstanceAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpsertInstanceAccountRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpsertInstanceAccountRequest.cs` |
| `AkuityArgocdV1UpsertInstanceAccountRequest` | `src/Akuity/Models/AkuityArgocdV1UpsertInstanceAccountRequest.cs` |
| `AkuityArgocdV1UpsertInstanceAccountResponse` | `src/Akuity/Models/AkuityArgocdV1UpsertInstanceAccountResponse.cs` |
| `ArgoCdServiceUpsertInstanceAccountError` | `src/Akuity/Errors/ArgoCdServiceUpsertInstanceAccountError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceUpsertInstanceAccount1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceUpsertInstanceAccount1(ArgoCdServiceUpsertInstanceAccount1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Name`, `Body`
- **Returns**: `AkuityArgocdV1UpsertInstanceAccountResponse`
- **Error**: `ApiException<ArgoCdServiceUpsertInstanceAccount1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceUpsertInstanceAccount1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpsertInstanceAccount1Request.cs` |
| `AkuityArgocdV1UpsertInstanceAccountRequest` | `src/Akuity/Models/AkuityArgocdV1UpsertInstanceAccountRequest.cs` |
| `AkuityArgocdV1UpsertInstanceAccountResponse` | `src/Akuity/Models/AkuityArgocdV1UpsertInstanceAccountResponse.cs` |
| `ArgoCdServiceUpsertInstanceAccount1Error` | `src/Akuity/Errors/ArgoCdServiceUpsertInstanceAccount1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchAddonMarketplaceInstalls

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchAddonMarketplaceInstalls(ArgoCdServiceWatchAddonMarketplaceInstallsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Returns**: `AkuityArgocdV1WatchAddonMarketplaceInstallsResponse`
- **Error**: `ApiException<ArgoCdServiceWatchAddonMarketplaceInstallsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchAddonMarketplaceInstallsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchAddonMarketplaceInstallsRequest.cs` |
| `AkuityArgocdV1WatchAddonMarketplaceInstallsResponse` | `src/Akuity/Models/AkuityArgocdV1WatchAddonMarketplaceInstallsResponse.cs` |
| `ArgoCdServiceWatchAddonMarketplaceInstallsError` | `src/Akuity/Errors/ArgoCdServiceWatchAddonMarketplaceInstallsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchAddonMarketplaceInstalls1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchAddonMarketplaceInstalls1(ArgoCdServiceWatchAddonMarketplaceInstalls1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1WatchAddonMarketplaceInstallsResponse`
- **Error**: `ApiException<ArgoCdServiceWatchAddonMarketplaceInstalls1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchAddonMarketplaceInstalls1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchAddonMarketplaceInstalls1Request.cs` |
| `AkuityArgocdV1WatchAddonMarketplaceInstallsResponse` | `src/Akuity/Models/AkuityArgocdV1WatchAddonMarketplaceInstallsResponse.cs` |
| `ArgoCdServiceWatchAddonMarketplaceInstalls1Error` | `src/Akuity/Errors/ArgoCdServiceWatchAddonMarketplaceInstalls1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchInstanceAddonRepos

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchInstanceAddonRepos(ArgoCdServiceWatchInstanceAddonReposRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Query params (wire ← C#)**: `addonRepoId` ← `AddonRepoId`
- **Returns**: `AkuityArgocdV1WatchInstanceAddonReposResponse`
- **Error**: `ApiException<ArgoCdServiceWatchInstanceAddonReposError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchInstanceAddonReposRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceAddonReposRequest.cs` |
| `AkuityArgocdV1WatchInstanceAddonReposResponse` | `src/Akuity/Models/AkuityArgocdV1WatchInstanceAddonReposResponse.cs` |
| `ArgoCdServiceWatchInstanceAddonReposError` | `src/Akuity/Errors/ArgoCdServiceWatchInstanceAddonReposError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchInstanceAddonRepos1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchInstanceAddonRepos1(ArgoCdServiceWatchInstanceAddonRepos1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `addonRepoId` ← `AddonRepoId`
- **Returns**: `AkuityArgocdV1WatchInstanceAddonReposResponse`
- **Error**: `ApiException<ArgoCdServiceWatchInstanceAddonRepos1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchInstanceAddonRepos1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceAddonRepos1Request.cs` |
| `AkuityArgocdV1WatchInstanceAddonReposResponse` | `src/Akuity/Models/AkuityArgocdV1WatchInstanceAddonReposResponse.cs` |
| `ArgoCdServiceWatchInstanceAddonRepos1Error` | `src/Akuity/Errors/ArgoCdServiceWatchInstanceAddonRepos1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchInstanceAddons

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchInstanceAddons(ArgoCdServiceWatchInstanceAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Query params (wire ← C#)**: `addonId` ← `AddonId`
- **Returns**: `AkuityArgocdV1WatchInstanceAddonsResponse`
- **Error**: `ApiException<ArgoCdServiceWatchInstanceAddonsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchInstanceAddonsRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceAddonsRequest.cs` |
| `AkuityArgocdV1WatchInstanceAddonsResponse` | `src/Akuity/Models/AkuityArgocdV1WatchInstanceAddonsResponse.cs` |
| `ArgoCdServiceWatchInstanceAddonsError` | `src/Akuity/Errors/ArgoCdServiceWatchInstanceAddonsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchInstanceAddons1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchInstanceAddons1(ArgoCdServiceWatchInstanceAddons1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `addonId` ← `AddonId`
- **Returns**: `AkuityArgocdV1WatchInstanceAddonsResponse`
- **Error**: `ApiException<ArgoCdServiceWatchInstanceAddons1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchInstanceAddons1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceAddons1Request.cs` |
| `AkuityArgocdV1WatchInstanceAddonsResponse` | `src/Akuity/Models/AkuityArgocdV1WatchInstanceAddonsResponse.cs` |
| `ArgoCdServiceWatchInstanceAddons1Error` | `src/Akuity/Errors/ArgoCdServiceWatchInstanceAddons1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchInstanceClusters

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchInstanceClusters(ArgoCdServiceWatchInstanceClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `clusterId` ← `ClusterId`, `minClusterName` ← `MinClusterName`, `maxClusterName` ← `MaxClusterName`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1WatchInstanceClustersResponse`
- **Error**: `ApiException<ArgoCdServiceWatchInstanceClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchInstanceClustersRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceClustersRequest.cs` |
| `AkuityArgocdV1WatchInstanceClustersResponse` | `src/Akuity/Models/AkuityArgocdV1WatchInstanceClustersResponse.cs` |
| `ArgoCdServiceWatchInstanceClustersError` | `src/Akuity/Errors/ArgoCdServiceWatchInstanceClustersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchInstanceClusters1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchInstanceClusters1(ArgoCdServiceWatchInstanceClusters1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Query params (wire ← C#)**: `clusterId` ← `ClusterId`, `minClusterName` ← `MinClusterName`, `maxClusterName` ← `MaxClusterName`
- **Returns**: `AkuityArgocdV1WatchInstanceClustersResponse`
- **Error**: `ApiException<ArgoCdServiceWatchInstanceClusters1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchInstanceClusters1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceClusters1Request.cs` |
| `AkuityArgocdV1WatchInstanceClustersResponse` | `src/Akuity/Models/AkuityArgocdV1WatchInstanceClustersResponse.cs` |
| `ArgoCdServiceWatchInstanceClusters1Error` | `src/Akuity/Errors/ArgoCdServiceWatchInstanceClusters1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchInstances

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchInstances(ArgoCdServiceWatchInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityArgocdV1WatchInstancesResponse`
- **Error**: `ApiException<ArgoCdServiceWatchInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchInstancesRequest` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstancesRequest.cs` |
| `AkuityArgocdV1WatchInstancesResponse` | `src/Akuity/Models/AkuityArgocdV1WatchInstancesResponse.cs` |
| `ArgoCdServiceWatchInstancesError` | `src/Akuity/Errors/ArgoCdServiceWatchInstancesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### ArgoCdServiceWatchInstances1

- **Auth**: `options.BasicAuth`
- **Signature**: `ArgoCdServiceWatchInstances1(ArgoCdServiceWatchInstances1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`
- **Returns**: `AkuityArgocdV1WatchInstancesResponse`
- **Error**: `ApiException<ArgoCdServiceWatchInstances1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ArgoCdServiceWatchInstances1Request` | `src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstances1Request.cs` |
| `AkuityArgocdV1WatchInstancesResponse` | `src/Akuity/Models/AkuityArgocdV1WatchInstancesResponse.cs` |
| `ArgoCdServiceWatchInstances1Error` | `src/Akuity/Errors/ArgoCdServiceWatchInstances1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |


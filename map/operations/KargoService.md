<!-- Generated file — do not edit; regenerated with the SDK. -->

# KargoService — operations

Accessor: `client.KargoService` · Source: `src/Akuity/Api/KargoService.cs` · 51 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### KargoServiceApplyKargoInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceApplyKargoInstance(KargoServiceApplyKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceApplyKargoInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceApplyKargoInstanceRequest` | `src/Akuity/Requests/KargoService/KargoServiceApplyKargoInstanceRequest.cs` |
| `AkuityKargoV1ApplyKargoInstanceRequest` | `src/Akuity/Models/AkuityKargoV1ApplyKargoInstanceRequest.cs` |
| `KargoServiceApplyKargoInstanceError` | `src/Akuity/Errors/KargoServiceApplyKargoInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceCreateKargoInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceCreateKargoInstance(KargoServiceCreateKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityKargoV1CreateKargoInstanceResponse`
- **Error**: `ApiException<KargoServiceCreateKargoInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceCreateKargoInstanceRequest` | `src/Akuity/Requests/KargoService/KargoServiceCreateKargoInstanceRequest.cs` |
| `AkuityKargoV1CreateKargoInstanceRequest` | `src/Akuity/Models/AkuityKargoV1CreateKargoInstanceRequest.cs` |
| `AkuityKargoV1CreateKargoInstanceResponse` | `src/Akuity/Models/AkuityKargoV1CreateKargoInstanceResponse.cs` |
| `KargoServiceCreateKargoInstanceError` | `src/Akuity/Errors/KargoServiceCreateKargoInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceCreateKargoInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceCreateKargoInstance1(KargoServiceCreateKargoInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Body`
- **Returns**: `AkuityKargoV1CreateKargoInstanceResponse`
- **Error**: `ApiException<KargoServiceCreateKargoInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceCreateKargoInstance1Request` | `src/Akuity/Requests/KargoService/KargoServiceCreateKargoInstance1Request.cs` |
| `AkuityKargoV1CreateKargoInstanceRequest` | `src/Akuity/Models/AkuityKargoV1CreateKargoInstanceRequest.cs` |
| `AkuityKargoV1CreateKargoInstanceResponse` | `src/Akuity/Models/AkuityKargoV1CreateKargoInstanceResponse.cs` |
| `KargoServiceCreateKargoInstance1Error` | `src/Akuity/Errors/KargoServiceCreateKargoInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceCreateKargoInstanceAgent

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceCreateKargoInstanceAgent(KargoServiceCreateKargoInstanceAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityKargoV1CreateKargoInstanceAgentResponse`
- **Error**: `ApiException<KargoServiceCreateKargoInstanceAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceCreateKargoInstanceAgentRequest` | `src/Akuity/Requests/KargoService/KargoServiceCreateKargoInstanceAgentRequest.cs` |
| `AkuityKargoV1CreateKargoInstanceAgentRequest` | `src/Akuity/Models/AkuityKargoV1CreateKargoInstanceAgentRequest.cs` |
| `AkuityKargoV1CreateKargoInstanceAgentResponse` | `src/Akuity/Models/AkuityKargoV1CreateKargoInstanceAgentResponse.cs` |
| `KargoServiceCreateKargoInstanceAgentError` | `src/Akuity/Errors/KargoServiceCreateKargoInstanceAgentError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceCreateKargoInstanceAgent1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceCreateKargoInstanceAgent1(KargoServiceCreateKargoInstanceAgent1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityKargoV1CreateKargoInstanceAgentResponse`
- **Error**: `ApiException<KargoServiceCreateKargoInstanceAgent1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceCreateKargoInstanceAgent1Request` | `src/Akuity/Requests/KargoService/KargoServiceCreateKargoInstanceAgent1Request.cs` |
| `AkuityKargoV1CreateKargoInstanceAgentRequest` | `src/Akuity/Models/AkuityKargoV1CreateKargoInstanceAgentRequest.cs` |
| `AkuityKargoV1CreateKargoInstanceAgentResponse` | `src/Akuity/Models/AkuityKargoV1CreateKargoInstanceAgentResponse.cs` |
| `KargoServiceCreateKargoInstanceAgent1Error` | `src/Akuity/Errors/KargoServiceCreateKargoInstanceAgent1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceDeleteInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceDeleteInstance(KargoServiceDeleteInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceDeleteInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceDeleteInstanceRequest` | `src/Akuity/Requests/KargoService/KargoServiceDeleteInstanceRequest.cs` |
| `KargoServiceDeleteInstanceError` | `src/Akuity/Errors/KargoServiceDeleteInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceDeleteInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceDeleteInstance1(KargoServiceDeleteInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceDeleteInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceDeleteInstance1Request` | `src/Akuity/Requests/KargoService/KargoServiceDeleteInstance1Request.cs` |
| `KargoServiceDeleteInstance1Error` | `src/Akuity/Errors/KargoServiceDeleteInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceDeleteInstanceAgent

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceDeleteInstanceAgent(KargoServiceDeleteInstanceAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceDeleteInstanceAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceDeleteInstanceAgentRequest` | `src/Akuity/Requests/KargoService/KargoServiceDeleteInstanceAgentRequest.cs` |
| `KargoServiceDeleteInstanceAgentError` | `src/Akuity/Errors/KargoServiceDeleteInstanceAgentError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceDeleteInstanceAgent1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceDeleteInstanceAgent1(KargoServiceDeleteInstanceAgent1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceDeleteInstanceAgent1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceDeleteInstanceAgent1Request` | `src/Akuity/Requests/KargoService/KargoServiceDeleteInstanceAgent1Request.cs` |
| `KargoServiceDeleteInstanceAgent1Error` | `src/Akuity/Errors/KargoServiceDeleteInstanceAgent1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceExportKargoInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceExportKargoInstance(KargoServiceExportKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityKargoV1ExportKargoInstanceResponse`
- **Error**: `ApiException<KargoServiceExportKargoInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceExportKargoInstanceRequest` | `src/Akuity/Requests/KargoService/KargoServiceExportKargoInstanceRequest.cs` |
| `AkuityKargoV1ExportKargoInstanceResponse` | `src/Akuity/Models/AkuityKargoV1ExportKargoInstanceResponse.cs` |
| `KargoServiceExportKargoInstanceError` | `src/Akuity/Errors/KargoServiceExportKargoInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetInstanceAgentCommand

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetInstanceAgentCommand(KargoServiceGetInstanceAgentCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `locationOrigin` ← `LocationOrigin`, `type` ← `Type`, `skipNamespace` ← `SkipNamespace`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityKargoV1GetInstanceAgentCommandResponse`
- **Error**: `ApiException<KargoServiceGetInstanceAgentCommandError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetInstanceAgentCommandRequest` | `src/Akuity/Requests/KargoService/KargoServiceGetInstanceAgentCommandRequest.cs` |
| `AkuityKargoV1GetInstanceAgentCommandResponse` | `src/Akuity/Models/AkuityKargoV1GetInstanceAgentCommandResponse.cs` |
| `KargoServiceGetInstanceAgentCommandError` | `src/Akuity/Errors/KargoServiceGetInstanceAgentCommandError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetInstanceAgentCommand1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetInstanceAgentCommand1(KargoServiceGetInstanceAgentCommand1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `locationOrigin` ← `LocationOrigin`, `type` ← `Type`, `skipNamespace` ← `SkipNamespace`
- **Returns**: `AkuityKargoV1GetInstanceAgentCommandResponse`
- **Error**: `ApiException<KargoServiceGetInstanceAgentCommand1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetInstanceAgentCommand1Request` | `src/Akuity/Requests/KargoService/KargoServiceGetInstanceAgentCommand1Request.cs` |
| `AkuityKargoV1GetInstanceAgentCommandResponse` | `src/Akuity/Models/AkuityKargoV1GetInstanceAgentCommandResponse.cs` |
| `KargoServiceGetInstanceAgentCommand1Error` | `src/Akuity/Errors/KargoServiceGetInstanceAgentCommand1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetKargoInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetKargoInstance(KargoServiceGetKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Name`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityKargoV1GetKargoInstanceResponse`
- **Error**: `ApiException<KargoServiceGetKargoInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetKargoInstanceRequest` | `src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceRequest.cs` |
| `AkuityKargoV1GetKargoInstanceResponse` | `src/Akuity/Models/AkuityKargoV1GetKargoInstanceResponse.cs` |
| `KargoServiceGetKargoInstanceError` | `src/Akuity/Errors/KargoServiceGetKargoInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetKargoInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetKargoInstance1(KargoServiceGetKargoInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Name`
- **Returns**: `AkuityKargoV1GetKargoInstanceResponse`
- **Error**: `ApiException<KargoServiceGetKargoInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetKargoInstance1Request` | `src/Akuity/Requests/KargoService/KargoServiceGetKargoInstance1Request.cs` |
| `AkuityKargoV1GetKargoInstanceResponse` | `src/Akuity/Models/AkuityKargoV1GetKargoInstanceResponse.cs` |
| `KargoServiceGetKargoInstance1Error` | `src/Akuity/Errors/KargoServiceGetKargoInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetKargoInstanceAgent

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetKargoInstanceAgent(KargoServiceGetKargoInstanceAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityKargoV1GetKargoInstanceAgentResponse`
- **Error**: `ApiException<KargoServiceGetKargoInstanceAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetKargoInstanceAgentRequest` | `src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceAgentRequest.cs` |
| `AkuityKargoV1GetKargoInstanceAgentResponse` | `src/Akuity/Models/AkuityKargoV1GetKargoInstanceAgentResponse.cs` |
| `KargoServiceGetKargoInstanceAgentError` | `src/Akuity/Errors/KargoServiceGetKargoInstanceAgentError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetKargoInstanceAgent1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetKargoInstanceAgent1(KargoServiceGetKargoInstanceAgent1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Returns**: `AkuityKargoV1GetKargoInstanceAgentResponse`
- **Error**: `ApiException<KargoServiceGetKargoInstanceAgent1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetKargoInstanceAgent1Request` | `src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceAgent1Request.cs` |
| `AkuityKargoV1GetKargoInstanceAgentResponse` | `src/Akuity/Models/AkuityKargoV1GetKargoInstanceAgentResponse.cs` |
| `KargoServiceGetKargoInstanceAgent1Error` | `src/Akuity/Errors/KargoServiceGetKargoInstanceAgent1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetKargoInstanceAgentManifests

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetKargoInstanceAgentManifests(KargoServiceGetKargoInstanceAgentManifestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `skipNamespace` ← `SkipNamespace`, `workspaceId` ← `WorkspaceId`
- **Returns**: `string`
- **Error**: `ApiException<KargoServiceGetKargoInstanceAgentManifestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetKargoInstanceAgentManifestsRequest` | `src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceAgentManifestsRequest.cs` |
| `KargoServiceGetKargoInstanceAgentManifestsError` | `src/Akuity/Errors/KargoServiceGetKargoInstanceAgentManifestsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetKargoInstanceAgentManifests1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetKargoInstanceAgentManifests1(KargoServiceGetKargoInstanceAgentManifests1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`
- **Query params (wire ← C#)**: `skipNamespace` ← `SkipNamespace`
- **Returns**: `string`
- **Error**: `ApiException<KargoServiceGetKargoInstanceAgentManifests1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetKargoInstanceAgentManifests1Request` | `src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceAgentManifests1Request.cs` |
| `KargoServiceGetKargoInstanceAgentManifests1Error` | `src/Akuity/Errors/KargoServiceGetKargoInstanceAgentManifests1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetPromotionEvents

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetPromotionEvents(KargoServiceGetPromotionEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityKargoV1GetPromotionEventsResponse`
- **Error**: `ApiException<KargoServiceGetPromotionEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetPromotionEventsRequest` | `src/Akuity/Requests/KargoService/KargoServiceGetPromotionEventsRequest.cs` |
| `AkuityKargoV1GetPromotionEventsRequest` | `src/Akuity/Models/AkuityKargoV1GetPromotionEventsRequest.cs` |
| `AkuityKargoV1GetPromotionEventsResponse` | `src/Akuity/Models/AkuityKargoV1GetPromotionEventsResponse.cs` |
| `KargoServiceGetPromotionEventsError` | `src/Akuity/Errors/KargoServiceGetPromotionEventsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetPromotionEvents1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetPromotionEvents1(KargoServiceGetPromotionEvents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Body`
- **Returns**: `AkuityKargoV1GetPromotionEventsResponse`
- **Error**: `ApiException<KargoServiceGetPromotionEvents1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetPromotionEvents1Request` | `src/Akuity/Requests/KargoService/KargoServiceGetPromotionEvents1Request.cs` |
| `AkuityKargoV1GetPromotionEventsRequest` | `src/Akuity/Models/AkuityKargoV1GetPromotionEventsRequest.cs` |
| `AkuityKargoV1GetPromotionEventsResponse` | `src/Akuity/Models/AkuityKargoV1GetPromotionEventsResponse.cs` |
| `KargoServiceGetPromotionEvents1Error` | `src/Akuity/Errors/KargoServiceGetPromotionEvents1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetPromotionEvents2

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetPromotionEvents2(KargoServiceGetPromotionEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityKargoV1GetPromotionEventsResponse`
- **Error**: `ApiException<KargoServiceGetPromotionEvents2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetPromotionEvents2Request` | `src/Akuity/Requests/KargoService/KargoServiceGetPromotionEvents2Request.cs` |
| `AkuityKargoV1GetPromotionEventsRequest` | `src/Akuity/Models/AkuityKargoV1GetPromotionEventsRequest.cs` |
| `AkuityKargoV1GetPromotionEventsResponse` | `src/Akuity/Models/AkuityKargoV1GetPromotionEventsResponse.cs` |
| `KargoServiceGetPromotionEvents2Error` | `src/Akuity/Errors/KargoServiceGetPromotionEvents2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetPromotionStats

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetPromotionStats(KargoServiceGetPromotionStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityKargoV1GetPromotionStatsResponse`
- **Error**: `ApiException<KargoServiceGetPromotionStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetPromotionStatsRequest` | `src/Akuity/Requests/KargoService/KargoServiceGetPromotionStatsRequest.cs` |
| `AkuityKargoV1GetPromotionStatsRequest` | `src/Akuity/Models/AkuityKargoV1GetPromotionStatsRequest.cs` |
| `AkuityKargoV1GetPromotionStatsResponse` | `src/Akuity/Models/AkuityKargoV1GetPromotionStatsResponse.cs` |
| `KargoServiceGetPromotionStatsError` | `src/Akuity/Errors/KargoServiceGetPromotionStatsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetPromotionStats1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetPromotionStats1(KargoServiceGetPromotionStats1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Body`
- **Returns**: `AkuityKargoV1GetPromotionStatsResponse`
- **Error**: `ApiException<KargoServiceGetPromotionStats1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetPromotionStats1Request` | `src/Akuity/Requests/KargoService/KargoServiceGetPromotionStats1Request.cs` |
| `AkuityKargoV1GetPromotionStatsRequest` | `src/Akuity/Models/AkuityKargoV1GetPromotionStatsRequest.cs` |
| `AkuityKargoV1GetPromotionStatsResponse` | `src/Akuity/Models/AkuityKargoV1GetPromotionStatsResponse.cs` |
| `KargoServiceGetPromotionStats1Error` | `src/Akuity/Errors/KargoServiceGetPromotionStats1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetPromotionStats2

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetPromotionStats2(KargoServiceGetPromotionStats2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityKargoV1GetPromotionStatsResponse`
- **Error**: `ApiException<KargoServiceGetPromotionStats2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetPromotionStats2Request` | `src/Akuity/Requests/KargoService/KargoServiceGetPromotionStats2Request.cs` |
| `AkuityKargoV1GetPromotionStatsRequest` | `src/Akuity/Models/AkuityKargoV1GetPromotionStatsRequest.cs` |
| `AkuityKargoV1GetPromotionStatsResponse` | `src/Akuity/Models/AkuityKargoV1GetPromotionStatsResponse.cs` |
| `KargoServiceGetPromotionStats2Error` | `src/Akuity/Errors/KargoServiceGetPromotionStats2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetStageSpecificStats

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetStageSpecificStats(KargoServiceGetStageSpecificStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityKargoV1GetStageSpecificStatsResponse`
- **Error**: `ApiException<KargoServiceGetStageSpecificStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetStageSpecificStatsRequest` | `src/Akuity/Requests/KargoService/KargoServiceGetStageSpecificStatsRequest.cs` |
| `AkuityKargoV1GetStageSpecificStatsRequest` | `src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsRequest.cs` |
| `AkuityKargoV1GetStageSpecificStatsResponse` | `src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsResponse.cs` |
| `KargoServiceGetStageSpecificStatsError` | `src/Akuity/Errors/KargoServiceGetStageSpecificStatsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetStageSpecificStats1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetStageSpecificStats1(KargoServiceGetStageSpecificStats1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Body`
- **Returns**: `AkuityKargoV1GetStageSpecificStatsResponse`
- **Error**: `ApiException<KargoServiceGetStageSpecificStats1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetStageSpecificStats1Request` | `src/Akuity/Requests/KargoService/KargoServiceGetStageSpecificStats1Request.cs` |
| `AkuityKargoV1GetStageSpecificStatsRequest` | `src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsRequest.cs` |
| `AkuityKargoV1GetStageSpecificStatsResponse` | `src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsResponse.cs` |
| `KargoServiceGetStageSpecificStats1Error` | `src/Akuity/Errors/KargoServiceGetStageSpecificStats1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceGetStageSpecificStats2

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceGetStageSpecificStats2(KargoServiceGetStageSpecificStats2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityKargoV1GetStageSpecificStatsResponse`
- **Error**: `ApiException<KargoServiceGetStageSpecificStats2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceGetStageSpecificStats2Request` | `src/Akuity/Requests/KargoService/KargoServiceGetStageSpecificStats2Request.cs` |
| `AkuityKargoV1GetStageSpecificStatsRequest` | `src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsRequest.cs` |
| `AkuityKargoV1GetStageSpecificStatsResponse` | `src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsResponse.cs` |
| `KargoServiceGetStageSpecificStats2Error` | `src/Akuity/Errors/KargoServiceGetStageSpecificStats2Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceListKargoInstanceAgents

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceListKargoInstanceAgents(KargoServiceListKargoInstanceAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityKargoV1ListKargoInstanceAgentsResponse`
- **Error**: `ApiException<KargoServiceListKargoInstanceAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceListKargoInstanceAgentsRequest` | `src/Akuity/Requests/KargoService/KargoServiceListKargoInstanceAgentsRequest.cs` |
| `AkuityKargoV1ListKargoInstanceAgentsResponse` | `src/Akuity/Models/AkuityKargoV1ListKargoInstanceAgentsResponse.cs` |
| `KargoServiceListKargoInstanceAgentsError` | `src/Akuity/Errors/KargoServiceListKargoInstanceAgentsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceListKargoInstanceAgents1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceListKargoInstanceAgents1(KargoServiceListKargoInstanceAgents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Returns**: `AkuityKargoV1ListKargoInstanceAgentsResponse`
- **Error**: `ApiException<KargoServiceListKargoInstanceAgents1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceListKargoInstanceAgents1Request` | `src/Akuity/Requests/KargoService/KargoServiceListKargoInstanceAgents1Request.cs` |
| `AkuityKargoV1ListKargoInstanceAgentsResponse` | `src/Akuity/Models/AkuityKargoV1ListKargoInstanceAgentsResponse.cs` |
| `KargoServiceListKargoInstanceAgents1Error` | `src/Akuity/Errors/KargoServiceListKargoInstanceAgents1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceListKargoInstances

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceListKargoInstances(KargoServiceListKargoInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityKargoV1ListKargoInstancesResponse`
- **Error**: `ApiException<KargoServiceListKargoInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceListKargoInstancesRequest` | `src/Akuity/Requests/KargoService/KargoServiceListKargoInstancesRequest.cs` |
| `AkuityKargoV1ListKargoInstancesResponse` | `src/Akuity/Models/AkuityKargoV1ListKargoInstancesResponse.cs` |
| `KargoServiceListKargoInstancesError` | `src/Akuity/Errors/KargoServiceListKargoInstancesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceListKargoInstances1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceListKargoInstances1(KargoServiceListKargoInstances1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`
- **Returns**: `AkuityKargoV1ListKargoInstancesResponse`
- **Error**: `ApiException<KargoServiceListKargoInstances1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceListKargoInstances1Request` | `src/Akuity/Requests/KargoService/KargoServiceListKargoInstances1Request.cs` |
| `AkuityKargoV1ListKargoInstancesResponse` | `src/Akuity/Models/AkuityKargoV1ListKargoInstancesResponse.cs` |
| `KargoServiceListKargoInstances1Error` | `src/Akuity/Errors/KargoServiceListKargoInstances1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServicePatchKargoInstance

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServicePatchKargoInstance(KargoServicePatchKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityKargoV1PatchKargoInstanceResponse`
- **Error**: `ApiException<KargoServicePatchKargoInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServicePatchKargoInstanceRequest` | `src/Akuity/Requests/KargoService/KargoServicePatchKargoInstanceRequest.cs` |
| `AkuityKargoV1PatchKargoInstanceResponse` | `src/Akuity/Models/AkuityKargoV1PatchKargoInstanceResponse.cs` |
| `KargoServicePatchKargoInstanceError` | `src/Akuity/Errors/KargoServicePatchKargoInstanceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServicePatchKargoInstance1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServicePatchKargoInstance1(KargoServicePatchKargoInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityKargoV1PatchKargoInstanceResponse`
- **Error**: `ApiException<KargoServicePatchKargoInstance1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServicePatchKargoInstance1Request` | `src/Akuity/Requests/KargoService/KargoServicePatchKargoInstance1Request.cs` |
| `AkuityKargoV1PatchKargoInstanceResponse` | `src/Akuity/Models/AkuityKargoV1PatchKargoInstanceResponse.cs` |
| `KargoServicePatchKargoInstance1Error` | `src/Akuity/Errors/KargoServicePatchKargoInstance1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceRegenerateManifests

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceRegenerateManifests(KargoServiceRegenerateManifestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityKargoV1RegenerateManifestsResponse`
- **Error**: `ApiException<KargoServiceRegenerateManifestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceRegenerateManifestsRequest` | `src/Akuity/Requests/KargoService/KargoServiceRegenerateManifestsRequest.cs` |
| `AkuityKargoV1RegenerateManifestsRequest` | `src/Akuity/Models/AkuityKargoV1RegenerateManifestsRequest.cs` |
| `AkuityKargoV1RegenerateManifestsResponse` | `src/Akuity/Models/AkuityKargoV1RegenerateManifestsResponse.cs` |
| `KargoServiceRegenerateManifestsError` | `src/Akuity/Errors/KargoServiceRegenerateManifestsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceRegenerateManifests1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceRegenerateManifests1(KargoServiceRegenerateManifests1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityKargoV1RegenerateManifestsResponse`
- **Error**: `ApiException<KargoServiceRegenerateManifests1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceRegenerateManifests1Request` | `src/Akuity/Requests/KargoService/KargoServiceRegenerateManifests1Request.cs` |
| `AkuityKargoV1RegenerateManifestsRequest` | `src/Akuity/Models/AkuityKargoV1RegenerateManifestsRequest.cs` |
| `AkuityKargoV1RegenerateManifestsResponse` | `src/Akuity/Models/AkuityKargoV1RegenerateManifestsResponse.cs` |
| `KargoServiceRegenerateManifests1Error` | `src/Akuity/Errors/KargoServiceRegenerateManifests1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceRotateInstanceAgentCredentials

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceRotateInstanceAgentCredentials(KargoServiceRotateInstanceAgentCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `AkuityKargoV1RotateInstanceAgentCredentialsResponse`
- **Error**: `ApiException<KargoServiceRotateInstanceAgentCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceRotateInstanceAgentCredentialsRequest` | `src/Akuity/Requests/KargoService/KargoServiceRotateInstanceAgentCredentialsRequest.cs` |
| `AkuityKargoV1RotateInstanceAgentCredentialsRequest` | `src/Akuity/Models/AkuityKargoV1RotateInstanceAgentCredentialsRequest.cs` |
| `AkuityKargoV1RotateInstanceAgentCredentialsResponse` | `src/Akuity/Models/AkuityKargoV1RotateInstanceAgentCredentialsResponse.cs` |
| `KargoServiceRotateInstanceAgentCredentialsError` | `src/Akuity/Errors/KargoServiceRotateInstanceAgentCredentialsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceRotateInstanceAgentCredentials1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceRotateInstanceAgentCredentials1(KargoServiceRotateInstanceAgentCredentials1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `AkuityKargoV1RotateInstanceAgentCredentialsResponse`
- **Error**: `ApiException<KargoServiceRotateInstanceAgentCredentials1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceRotateInstanceAgentCredentials1Request` | `src/Akuity/Requests/KargoService/KargoServiceRotateInstanceAgentCredentials1Request.cs` |
| `AkuityKargoV1RotateInstanceAgentCredentialsRequest` | `src/Akuity/Models/AkuityKargoV1RotateInstanceAgentCredentialsRequest.cs` |
| `AkuityKargoV1RotateInstanceAgentCredentialsResponse` | `src/Akuity/Models/AkuityKargoV1RotateInstanceAgentCredentialsResponse.cs` |
| `KargoServiceRotateInstanceAgentCredentials1Error` | `src/Akuity/Errors/KargoServiceRotateInstanceAgentCredentials1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceSetAgentMaintenanceMode

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceSetAgentMaintenanceMode(KargoServiceSetAgentMaintenanceModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceSetAgentMaintenanceModeError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceSetAgentMaintenanceModeRequest` | `src/Akuity/Requests/KargoService/KargoServiceSetAgentMaintenanceModeRequest.cs` |
| `AkuityKargoV1SetAgentMaintenanceModeRequest` | `src/Akuity/Models/AkuityKargoV1SetAgentMaintenanceModeRequest.cs` |
| `KargoServiceSetAgentMaintenanceModeError` | `src/Akuity/Errors/KargoServiceSetAgentMaintenanceModeError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceSetAgentMaintenanceMode1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceSetAgentMaintenanceMode1(KargoServiceSetAgentMaintenanceMode1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceSetAgentMaintenanceMode1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceSetAgentMaintenanceMode1Request` | `src/Akuity/Requests/KargoService/KargoServiceSetAgentMaintenanceMode1Request.cs` |
| `AkuityKargoV1SetAgentMaintenanceModeRequest` | `src/Akuity/Models/AkuityKargoV1SetAgentMaintenanceModeRequest.cs` |
| `KargoServiceSetAgentMaintenanceMode1Error` | `src/Akuity/Errors/KargoServiceSetAgentMaintenanceMode1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceUpdateInstanceAgentVersion

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceUpdateInstanceAgentVersion(KargoServiceUpdateInstanceAgentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceUpdateInstanceAgentVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceUpdateInstanceAgentVersionRequest` | `src/Akuity/Requests/KargoService/KargoServiceUpdateInstanceAgentVersionRequest.cs` |
| `AkuityKargoV1UpdateInstanceAgentVersionRequest` | `src/Akuity/Models/AkuityKargoV1UpdateInstanceAgentVersionRequest.cs` |
| `KargoServiceUpdateInstanceAgentVersionError` | `src/Akuity/Errors/KargoServiceUpdateInstanceAgentVersionError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceUpdateInstanceAgentVersion1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceUpdateInstanceAgentVersion1(KargoServiceUpdateInstanceAgentVersion1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceUpdateInstanceAgentVersion1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceUpdateInstanceAgentVersion1Request` | `src/Akuity/Requests/KargoService/KargoServiceUpdateInstanceAgentVersion1Request.cs` |
| `AkuityKargoV1UpdateInstanceAgentVersionRequest` | `src/Akuity/Models/AkuityKargoV1UpdateInstanceAgentVersionRequest.cs` |
| `KargoServiceUpdateInstanceAgentVersion1Error` | `src/Akuity/Errors/KargoServiceUpdateInstanceAgentVersion1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceUpdateKargoInstanceAgent

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceUpdateKargoInstanceAgent(KargoServiceUpdateKargoInstanceAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityKargoV1UpdateKargoInstanceAgentResponse`
- **Error**: `ApiException<KargoServiceUpdateKargoInstanceAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceUpdateKargoInstanceAgentRequest` | `src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceAgentRequest.cs` |
| `AkuityKargoV1UpdateKargoInstanceAgentRequest` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceAgentRequest.cs` |
| `AkuityKargoV1UpdateKargoInstanceAgentResponse` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceAgentResponse.cs` |
| `KargoServiceUpdateKargoInstanceAgentError` | `src/Akuity/Errors/KargoServiceUpdateKargoInstanceAgentError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceUpdateKargoInstanceAgent1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceUpdateKargoInstanceAgent1(KargoServiceUpdateKargoInstanceAgent1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Id`, `Body`
- **Returns**: `AkuityKargoV1UpdateKargoInstanceAgentResponse`
- **Error**: `ApiException<KargoServiceUpdateKargoInstanceAgent1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceUpdateKargoInstanceAgent1Request` | `src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceAgent1Request.cs` |
| `AkuityKargoV1UpdateKargoInstanceAgentRequest` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceAgentRequest.cs` |
| `AkuityKargoV1UpdateKargoInstanceAgentResponse` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceAgentResponse.cs` |
| `KargoServiceUpdateKargoInstanceAgent1Error` | `src/Akuity/Errors/KargoServiceUpdateKargoInstanceAgent1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceUpdateKargoInstanceAgents

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceUpdateKargoInstanceAgents(KargoServiceUpdateKargoInstanceAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceUpdateKargoInstanceAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceUpdateKargoInstanceAgentsRequest` | `src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceAgentsRequest.cs` |
| `AkuityKargoV1UpdateKargoInstanceAgentsRequest` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceAgentsRequest.cs` |
| `KargoServiceUpdateKargoInstanceAgentsError` | `src/Akuity/Errors/KargoServiceUpdateKargoInstanceAgentsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceUpdateKargoInstanceAgents1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceUpdateKargoInstanceAgents1(KargoServiceUpdateKargoInstanceAgents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<KargoServiceUpdateKargoInstanceAgents1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceUpdateKargoInstanceAgents1Request` | `src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceAgents1Request.cs` |
| `AkuityKargoV1UpdateKargoInstanceAgentsRequest` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceAgentsRequest.cs` |
| `KargoServiceUpdateKargoInstanceAgents1Error` | `src/Akuity/Errors/KargoServiceUpdateKargoInstanceAgents1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceUpdateKargoInstanceWorkspace

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceUpdateKargoInstanceWorkspace(KargoServiceUpdateKargoInstanceWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityKargoV1UpdateKargoInstanceWorkspaceResponse`
- **Error**: `ApiException<KargoServiceUpdateKargoInstanceWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceUpdateKargoInstanceWorkspaceRequest` | `src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceWorkspaceRequest.cs` |
| `AkuityKargoV1UpdateKargoInstanceWorkspaceRequest` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceWorkspaceRequest.cs` |
| `AkuityKargoV1UpdateKargoInstanceWorkspaceResponse` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceWorkspaceResponse.cs` |
| `KargoServiceUpdateKargoInstanceWorkspaceError` | `src/Akuity/Errors/KargoServiceUpdateKargoInstanceWorkspaceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceUpdateKargoInstanceWorkspace1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceUpdateKargoInstanceWorkspace1(KargoServiceUpdateKargoInstanceWorkspace1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityKargoV1UpdateKargoInstanceWorkspaceResponse`
- **Error**: `ApiException<KargoServiceUpdateKargoInstanceWorkspace1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceUpdateKargoInstanceWorkspace1Request` | `src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceWorkspace1Request.cs` |
| `AkuityKargoV1UpdateKargoInstanceWorkspaceRequest` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceWorkspaceRequest.cs` |
| `AkuityKargoV1UpdateKargoInstanceWorkspaceResponse` | `src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceWorkspaceResponse.cs` |
| `KargoServiceUpdateKargoInstanceWorkspace1Error` | `src/Akuity/Errors/KargoServiceUpdateKargoInstanceWorkspace1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceWatchKargoInstanceAgents

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceWatchKargoInstanceAgents(KargoServiceWatchKargoInstanceAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`
- **Query params (wire ← C#)**: `agentId` ← `AgentId`, `minAgentName` ← `MinAgentName`, `maxAgentName` ← `MaxAgentName`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityKargoV1WatchKargoInstanceAgentsResponse`
- **Error**: `ApiException<KargoServiceWatchKargoInstanceAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceWatchKargoInstanceAgentsRequest` | `src/Akuity/Requests/KargoService/KargoServiceWatchKargoInstanceAgentsRequest.cs` |
| `AkuityKargoV1WatchKargoInstanceAgentsResponse` | `src/Akuity/Models/AkuityKargoV1WatchKargoInstanceAgentsResponse.cs` |
| `KargoServiceWatchKargoInstanceAgentsError` | `src/Akuity/Errors/KargoServiceWatchKargoInstanceAgentsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceWatchKargoInstanceAgents1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceWatchKargoInstanceAgents1(KargoServiceWatchKargoInstanceAgents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `InstanceId`
- **Query params (wire ← C#)**: `agentId` ← `AgentId`, `minAgentName` ← `MinAgentName`, `maxAgentName` ← `MaxAgentName`
- **Returns**: `AkuityKargoV1WatchKargoInstanceAgentsResponse`
- **Error**: `ApiException<KargoServiceWatchKargoInstanceAgents1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceWatchKargoInstanceAgents1Request` | `src/Akuity/Requests/KargoService/KargoServiceWatchKargoInstanceAgents1Request.cs` |
| `AkuityKargoV1WatchKargoInstanceAgentsResponse` | `src/Akuity/Models/AkuityKargoV1WatchKargoInstanceAgentsResponse.cs` |
| `KargoServiceWatchKargoInstanceAgents1Error` | `src/Akuity/Errors/KargoServiceWatchKargoInstanceAgents1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceWatchKargoInstances

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceWatchKargoInstances(KargoServiceWatchKargoInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `workspaceId` ← `WorkspaceId`
- **Returns**: `AkuityKargoV1WatchKargoInstancesResponse`
- **Error**: `ApiException<KargoServiceWatchKargoInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceWatchKargoInstancesRequest` | `src/Akuity/Requests/KargoService/KargoServiceWatchKargoInstancesRequest.cs` |
| `AkuityKargoV1WatchKargoInstancesResponse` | `src/Akuity/Models/AkuityKargoV1WatchKargoInstancesResponse.cs` |
| `KargoServiceWatchKargoInstancesError` | `src/Akuity/Errors/KargoServiceWatchKargoInstancesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### KargoServiceWatchKargoInstances1

- **Auth**: `options.BasicAuth`
- **Signature**: `KargoServiceWatchKargoInstances1(KargoServiceWatchKargoInstances1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`
- **Returns**: `AkuityKargoV1WatchKargoInstancesResponse`
- **Error**: `ApiException<KargoServiceWatchKargoInstances1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `KargoServiceWatchKargoInstances1Request` | `src/Akuity/Requests/KargoService/KargoServiceWatchKargoInstances1Request.cs` |
| `AkuityKargoV1WatchKargoInstancesResponse` | `src/Akuity/Models/AkuityKargoV1WatchKargoInstancesResponse.cs` |
| `KargoServiceWatchKargoInstances1Error` | `src/Akuity/Errors/KargoServiceWatchKargoInstances1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |


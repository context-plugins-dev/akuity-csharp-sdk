<!-- Generated file — do not edit; regenerated with the SDK. -->

# OrganizationService — operations

Accessor: `client.OrganizationService` · Source: `src/Akuity/Api/OrganizationService.cs` · 192 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### OrganizationServiceAddTeamMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceAddTeamMember(OrganizationServiceAddTeamMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `TeamName`, `Body`
- **Returns**: `AkuityOrganizationV1AddTeamMemberResponse`
- **Error**: `ApiException<OrganizationServiceAddTeamMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceAddTeamMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceAddTeamMemberRequest.cs` |
| `AkuityOrganizationV1AddTeamMemberRequest` | `src/Akuity/Models/AkuityOrganizationV1AddTeamMemberRequest.cs` |
| `AkuityOrganizationV1AddTeamMemberResponse` | `src/Akuity/Models/AkuityOrganizationV1AddTeamMemberResponse.cs` |
| `OrganizationServiceAddTeamMemberError` | `src/Akuity/Errors/OrganizationServiceAddTeamMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceAddWorkspaceMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceAddWorkspaceMember(OrganizationServiceAddWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Body`
- **Returns**: `AkuityOrganizationV1AddWorkspaceMemberResponse`
- **Error**: `ApiException<OrganizationServiceAddWorkspaceMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceAddWorkspaceMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceAddWorkspaceMemberRequest.cs` |
| `AkuityOrganizationV1AddWorkspaceMemberRequest` | `src/Akuity/Models/AkuityOrganizationV1AddWorkspaceMemberRequest.cs` |
| `AkuityOrganizationV1AddWorkspaceMemberResponse` | `src/Akuity/Models/AkuityOrganizationV1AddWorkspaceMemberResponse.cs` |
| `OrganizationServiceAddWorkspaceMemberError` | `src/Akuity/Errors/OrganizationServiceAddWorkspaceMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceBillingCheckout

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceBillingCheckout(OrganizationServiceBillingCheckoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `AkuityOrganizationV1BillingCheckoutResponse`
- **Error**: `ApiException<OrganizationServiceBillingCheckoutError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceBillingCheckoutRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceBillingCheckoutRequest.cs` |
| `AkuityOrganizationV1BillingCheckoutRequest` | `src/Akuity/Models/AkuityOrganizationV1BillingCheckoutRequest.cs` |
| `AkuityOrganizationV1BillingCheckoutResponse` | `src/Akuity/Models/AkuityOrganizationV1BillingCheckoutResponse.cs` |
| `OrganizationServiceBillingCheckoutError` | `src/Akuity/Errors/OrganizationServiceBillingCheckoutError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCancelSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCancelSubscription(OrganizationServiceCancelSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceCancelSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCancelSubscriptionRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCancelSubscriptionRequest.cs` |
| `AkuityOrganizationV1CancelSubscriptionRequest` | `src/Akuity/Models/AkuityOrganizationV1CancelSubscriptionRequest.cs` |
| `OrganizationServiceCancelSubscriptionError` | `src/Akuity/Errors/OrganizationServiceCancelSubscriptionError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateAiConversation

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateAiConversation(OrganizationServiceCreateAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityOrganizationV1CreateAiConversationResponse`
- **Error**: `ApiException<OrganizationServiceCreateAiConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateAiConversationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateAiConversationRequest.cs` |
| `AkuityOrganizationV1CreateAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateAiConversationRequest.cs` |
| `AkuityOrganizationV1CreateAiConversationResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateAiConversationResponse.cs` |
| `OrganizationServiceCreateAiConversationError` | `src/Akuity/Errors/OrganizationServiceCreateAiConversationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateAiConversation1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateAiConversation1(OrganizationServiceCreateAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityOrganizationV1CreateAiConversationResponse`
- **Error**: `ApiException<OrganizationServiceCreateAiConversation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateAiConversation1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateAiConversation1Request.cs` |
| `AkuityOrganizationV1CreateAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateAiConversationRequest.cs` |
| `AkuityOrganizationV1CreateAiConversationResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateAiConversationResponse.cs` |
| `OrganizationServiceCreateAiConversation1Error` | `src/Akuity/Errors/OrganizationServiceCreateAiConversation1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateAiMessage

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateAiMessage(OrganizationServiceCreateAiMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceCreateAiMessageError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateAiMessageRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateAiMessageRequest.cs` |
| `AkuityOrganizationV1CreateAiMessageRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateAiMessageRequest.cs` |
| `OrganizationServiceCreateAiMessageError` | `src/Akuity/Errors/OrganizationServiceCreateAiMessageError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateAiMessage1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateAiMessage1(OrganizationServiceCreateAiMessage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceCreateAiMessage1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateAiMessage1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateAiMessage1Request.cs` |
| `AkuityOrganizationV1CreateAiMessageRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateAiMessageRequest.cs` |
| `OrganizationServiceCreateAiMessage1Error` | `src/Akuity/Errors/OrganizationServiceCreateAiMessage1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateCustomRole(OrganizationServiceCreateCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityOrganizationV1CreateCustomRoleResponse`
- **Error**: `ApiException<OrganizationServiceCreateCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateCustomRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateCustomRoleRequest.cs` |
| `AkuityOrganizationV1CreateCustomRoleRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateCustomRoleRequest.cs` |
| `AkuityOrganizationV1CreateCustomRoleResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateCustomRoleResponse.cs` |
| `OrganizationServiceCreateCustomRoleError` | `src/Akuity/Errors/OrganizationServiceCreateCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateIncident

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateIncident(OrganizationServiceCreateIncidentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceCreateIncidentError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateIncidentRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateIncidentRequest.cs` |
| `OrganizationServiceCreateIncidentError` | `src/Akuity/Errors/OrganizationServiceCreateIncidentError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateNotificationConfig

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateNotificationConfig(OrganizationServiceCreateNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityOrganizationV1CreateNotificationConfigResponse`
- **Error**: `ApiException<OrganizationServiceCreateNotificationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateNotificationConfigRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateNotificationConfigRequest.cs` |
| `AkuityOrganizationV1CreateNotificationConfigRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateNotificationConfigRequest.cs` |
| `AkuityOrganizationV1CreateNotificationConfigResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateNotificationConfigResponse.cs` |
| `OrganizationServiceCreateNotificationConfigError` | `src/Akuity/Errors/OrganizationServiceCreateNotificationConfigError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateOrganization

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateOrganization(OrganizationServiceCreateOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AkuityOrganizationV1CreateOrganizationResponse`
- **Error**: `ApiException<OrganizationServiceCreateOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateOrganizationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateOrganizationRequest.cs` |
| `AkuityOrganizationV1CreateOrganizationRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateOrganizationRequest.cs` |
| `AkuityOrganizationV1CreateOrganizationResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateOrganizationResponse.cs` |
| `OrganizationServiceCreateOrganizationError` | `src/Akuity/Errors/OrganizationServiceCreateOrganizationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateOrganizationApiKey

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateOrganizationApiKey(OrganizationServiceCreateOrganizationApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `AkuityOrganizationV1CreateOrganizationApiKeyResponse`
- **Error**: `ApiException<OrganizationServiceCreateOrganizationApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateOrganizationApiKeyRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateOrganizationApiKeyRequest.cs` |
| `AkuityOrganizationV1CreateOrganizationApiKeyRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateOrganizationApiKeyRequest.cs` |
| `AkuityOrganizationV1CreateOrganizationApiKeyResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateOrganizationApiKeyResponse.cs` |
| `OrganizationServiceCreateOrganizationApiKeyError` | `src/Akuity/Errors/OrganizationServiceCreateOrganizationApiKeyError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateTeam

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateTeam(OrganizationServiceCreateTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityOrganizationV1CreateTeamResponse`
- **Error**: `ApiException<OrganizationServiceCreateTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateTeamRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateTeamRequest.cs` |
| `AkuityOrganizationV1CreateTeamRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateTeamRequest.cs` |
| `AkuityOrganizationV1CreateTeamResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateTeamResponse.cs` |
| `OrganizationServiceCreateTeamError` | `src/Akuity/Errors/OrganizationServiceCreateTeamError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateWorkspace

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateWorkspace(OrganizationServiceCreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityOrganizationV1CreateWorkspaceResponse`
- **Error**: `ApiException<OrganizationServiceCreateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateWorkspaceRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateWorkspaceRequest.cs` |
| `AkuityOrganizationV1CreateWorkspaceRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceRequest.cs` |
| `AkuityOrganizationV1CreateWorkspaceResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceResponse.cs` |
| `OrganizationServiceCreateWorkspaceError` | `src/Akuity/Errors/OrganizationServiceCreateWorkspaceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateWorkspaceApiKey

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateWorkspaceApiKey(OrganizationServiceCreateWorkspaceApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `WorkspaceId`, `Body`
- **Returns**: `AkuityOrganizationV1CreateWorkspaceApiKeyResponse`
- **Error**: `ApiException<OrganizationServiceCreateWorkspaceApiKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateWorkspaceApiKeyRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateWorkspaceApiKeyRequest.cs` |
| `AkuityOrganizationV1CreateWorkspaceApiKeyRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceApiKeyRequest.cs` |
| `AkuityOrganizationV1CreateWorkspaceApiKeyResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceApiKeyResponse.cs` |
| `OrganizationServiceCreateWorkspaceApiKeyError` | `src/Akuity/Errors/OrganizationServiceCreateWorkspaceApiKeyError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceCreateWorkspaceCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceCreateWorkspaceCustomRole(OrganizationServiceCreateWorkspaceCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Body`
- **Returns**: `AkuityOrganizationV1CreateWorkspaceCustomRoleResponse`
- **Error**: `ApiException<OrganizationServiceCreateWorkspaceCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceCreateWorkspaceCustomRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceCreateWorkspaceCustomRoleRequest.cs` |
| `AkuityOrganizationV1CreateWorkspaceCustomRoleRequest` | `src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceCustomRoleRequest.cs` |
| `AkuityOrganizationV1CreateWorkspaceCustomRoleResponse` | `src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceCustomRoleResponse.cs` |
| `OrganizationServiceCreateWorkspaceCustomRoleError` | `src/Akuity/Errors/OrganizationServiceCreateWorkspaceCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteAiConversation

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteAiConversation(OrganizationServiceDeleteAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteAiConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteAiConversationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteAiConversationRequest.cs` |
| `OrganizationServiceDeleteAiConversationError` | `src/Akuity/Errors/OrganizationServiceDeleteAiConversationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteAiConversation1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteAiConversation1(OrganizationServiceDeleteAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteAiConversation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteAiConversation1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteAiConversation1Request.cs` |
| `OrganizationServiceDeleteAiConversation1Error` | `src/Akuity/Errors/OrganizationServiceDeleteAiConversation1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteCustomRole(OrganizationServiceDeleteCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteCustomRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteCustomRoleRequest.cs` |
| `OrganizationServiceDeleteCustomRoleError` | `src/Akuity/Errors/OrganizationServiceDeleteCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteKubernetesResource

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteKubernetesResource(OrganizationServiceDeleteKubernetesResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `ClusterId`, `ResourceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteKubernetesResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteKubernetesResourceRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteKubernetesResourceRequest.cs` |
| `OrganizationServiceDeleteKubernetesResourceError` | `src/Akuity/Errors/OrganizationServiceDeleteKubernetesResourceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteKubernetesResource1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteKubernetesResource1(OrganizationServiceDeleteKubernetesResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `ClusterId`, `ResourceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteKubernetesResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteKubernetesResource1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteKubernetesResource1Request.cs` |
| `OrganizationServiceDeleteKubernetesResource1Error` | `src/Akuity/Errors/OrganizationServiceDeleteKubernetesResource1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteNotificationConfig

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteNotificationConfig(OrganizationServiceDeleteNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteNotificationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteNotificationConfigRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteNotificationConfigRequest.cs` |
| `OrganizationServiceDeleteNotificationConfigError` | `src/Akuity/Errors/OrganizationServiceDeleteNotificationConfigError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteOrganization

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteOrganization(OrganizationServiceDeleteOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteOrganizationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteOrganizationRequest.cs` |
| `OrganizationServiceDeleteOrganizationError` | `src/Akuity/Errors/OrganizationServiceDeleteOrganizationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteOrganizationDomain

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteOrganizationDomain(OrganizationServiceDeleteOrganizationDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Domain`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteOrganizationDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteOrganizationDomainRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteOrganizationDomainRequest.cs` |
| `OrganizationServiceDeleteOrganizationDomainError` | `src/Akuity/Errors/OrganizationServiceDeleteOrganizationDomainError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteSsoConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteSsoConfiguration(OrganizationServiceDeleteSsoConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteSsoConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteSsoConfigurationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteSsoConfigurationRequest.cs` |
| `OrganizationServiceDeleteSsoConfigurationError` | `src/Akuity/Errors/OrganizationServiceDeleteSsoConfigurationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteTeam

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteTeam(OrganizationServiceDeleteTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteTeamRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteTeamRequest.cs` |
| `OrganizationServiceDeleteTeamError` | `src/Akuity/Errors/OrganizationServiceDeleteTeamError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteWorkspace

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteWorkspace(OrganizationServiceDeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteWorkspaceRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteWorkspaceRequest.cs` |
| `OrganizationServiceDeleteWorkspaceError` | `src/Akuity/Errors/OrganizationServiceDeleteWorkspaceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceDeleteWorkspaceCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceDeleteWorkspaceCustomRole(OrganizationServiceDeleteWorkspaceCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceDeleteWorkspaceCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceDeleteWorkspaceCustomRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteWorkspaceCustomRoleRequest.cs` |
| `OrganizationServiceDeleteWorkspaceCustomRoleError` | `src/Akuity/Errors/OrganizationServiceDeleteWorkspaceCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceEnsureSsoConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceEnsureSsoConfiguration(OrganizationServiceEnsureSsoConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `AkuityOrganizationV1EnsureSsoConfigurationResponse`
- **Error**: `ApiException<OrganizationServiceEnsureSsoConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceEnsureSsoConfigurationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceEnsureSsoConfigurationRequest.cs` |
| `AkuityOrganizationV1EnsureSsoConfigurationRequest` | `src/Akuity/Models/AkuityOrganizationV1EnsureSsoConfigurationRequest.cs` |
| `AkuityOrganizationV1EnsureSsoConfigurationResponse` | `src/Akuity/Models/AkuityOrganizationV1EnsureSsoConfigurationResponse.cs` |
| `OrganizationServiceEnsureSsoConfigurationError` | `src/Akuity/Errors/OrganizationServiceEnsureSsoConfigurationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAiConversation

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAiConversation(OrganizationServiceGetAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1GetAiConversationResponse`
- **Error**: `ApiException<OrganizationServiceGetAiConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAiConversationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiConversationRequest.cs` |
| `AkuityOrganizationV1GetAiConversationResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAiConversationResponse.cs` |
| `OrganizationServiceGetAiConversationError` | `src/Akuity/Errors/OrganizationServiceGetAiConversationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAiConversation1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAiConversation1(OrganizationServiceGetAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1GetAiConversationResponse`
- **Error**: `ApiException<OrganizationServiceGetAiConversation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAiConversation1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiConversation1Request.cs` |
| `AkuityOrganizationV1GetAiConversationResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAiConversationResponse.cs` |
| `OrganizationServiceGetAiConversation1Error` | `src/Akuity/Errors/OrganizationServiceGetAiConversation1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAiConversationStream

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAiConversationStream(OrganizationServiceGetAiConversationStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1GetAiConversationStreamResponse`
- **Error**: `ApiException<OrganizationServiceGetAiConversationStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAiConversationStreamRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiConversationStreamRequest.cs` |
| `AkuityOrganizationV1GetAiConversationStreamResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAiConversationStreamResponse.cs` |
| `OrganizationServiceGetAiConversationStreamError` | `src/Akuity/Errors/OrganizationServiceGetAiConversationStreamError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAiConversationStream1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAiConversationStream1(OrganizationServiceGetAiConversationStream1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1GetAiConversationStreamResponse`
- **Error**: `ApiException<OrganizationServiceGetAiConversationStream1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAiConversationStream1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiConversationStream1Request.cs` |
| `AkuityOrganizationV1GetAiConversationStreamResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAiConversationStreamResponse.cs` |
| `OrganizationServiceGetAiConversationStream1Error` | `src/Akuity/Errors/OrganizationServiceGetAiConversationStream1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAiModels

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAiModels(OrganizationServiceGetAiModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1GetAiModelsResponse`
- **Error**: `ApiException<OrganizationServiceGetAiModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAiModelsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiModelsRequest.cs` |
| `AkuityOrganizationV1GetAiModelsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAiModelsResponse.cs` |
| `OrganizationServiceGetAiModelsError` | `src/Akuity/Errors/OrganizationServiceGetAiModelsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAiModels1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAiModels1(OrganizationServiceGetAiModels1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1GetAiModelsResponse`
- **Error**: `ApiException<OrganizationServiceGetAiModels1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAiModels1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiModels1Request.cs` |
| `AkuityOrganizationV1GetAiModelsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAiModelsResponse.cs` |
| `OrganizationServiceGetAiModels1Error` | `src/Akuity/Errors/OrganizationServiceGetAiModels1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAiProviderModels

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAiProviderModels(OrganizationServiceGetAiProviderModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Provider`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`, `apiBase` ← `ApiBase`, `apiKey` ← `ApiKey`
- **Returns**: `AkuityOrganizationV1GetAiProviderModelsResponse`
- **Error**: `ApiException<OrganizationServiceGetAiProviderModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAiProviderModelsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiProviderModelsRequest.cs` |
| `AkuityOrganizationV1GetAiProviderModelsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAiProviderModelsResponse.cs` |
| `OrganizationServiceGetAiProviderModelsError` | `src/Akuity/Errors/OrganizationServiceGetAiProviderModelsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAiProviderModels1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAiProviderModels1(OrganizationServiceGetAiProviderModels1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Provider`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`, `apiBase` ← `ApiBase`, `apiKey` ← `ApiKey`
- **Returns**: `AkuityOrganizationV1GetAiProviderModelsResponse`
- **Error**: `ApiException<OrganizationServiceGetAiProviderModels1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAiProviderModels1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiProviderModels1Request.cs` |
| `AkuityOrganizationV1GetAiProviderModelsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAiProviderModelsResponse.cs` |
| `OrganizationServiceGetAiProviderModels1Error` | `src/Akuity/Errors/OrganizationServiceGetAiProviderModels1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAuditLogs

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAuditLogs(OrganizationServiceGetAuditLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1GetAuditLogsResponse`
- **Error**: `ApiException<OrganizationServiceGetAuditLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAuditLogsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAuditLogsRequest.cs` |
| `AkuityOrganizationV1GetAuditLogsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAuditLogsResponse.cs` |
| `OrganizationServiceGetAuditLogsError` | `src/Akuity/Errors/OrganizationServiceGetAuditLogsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAuditLogsInCsv

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAuditLogsInCsv(OrganizationServiceGetAuditLogsInCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceGetAuditLogsInCsvError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAuditLogsInCsvRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAuditLogsInCsvRequest.cs` |
| `OrganizationServiceGetAuditLogsInCsvError` | `src/Akuity/Errors/OrganizationServiceGetAuditLogsInCsvError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetAvailableAddons

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetAvailableAddons(OrganizationServiceGetAvailableAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Plan`
- **Returns**: `AkuityOrganizationV1GetAvailableAddonsResponse`
- **Error**: `ApiException<OrganizationServiceGetAvailableAddonsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetAvailableAddonsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetAvailableAddonsRequest.cs` |
| `AkuityOrganizationV1GetAvailableAddonsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetAvailableAddonsResponse.cs` |
| `OrganizationServiceGetAvailableAddonsError` | `src/Akuity/Errors/OrganizationServiceGetAvailableAddonsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetCustomRole(OrganizationServiceGetCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Returns**: `AkuityOrganizationV1GetCustomRoleResponse`
- **Error**: `ApiException<OrganizationServiceGetCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetCustomRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetCustomRoleRequest.cs` |
| `AkuityOrganizationV1GetCustomRoleResponse` | `src/Akuity/Models/AkuityOrganizationV1GetCustomRoleResponse.cs` |
| `OrganizationServiceGetCustomRoleError` | `src/Akuity/Errors/OrganizationServiceGetCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetCustomerDetails

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetCustomerDetails(OrganizationServiceGetCustomerDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1GetCustomerDetailsResponse`
- **Error**: `ApiException<OrganizationServiceGetCustomerDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetCustomerDetailsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetCustomerDetailsRequest.cs` |
| `AkuityOrganizationV1GetCustomerDetailsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetCustomerDetailsResponse.cs` |
| `OrganizationServiceGetCustomerDetailsError` | `src/Akuity/Errors/OrganizationServiceGetCustomerDetailsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetFeatureStatuses

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetFeatureStatuses(OrganizationServiceGetFeatureStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1GetFeatureStatusesResponse`
- **Error**: `ApiException<OrganizationServiceGetFeatureStatusesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetFeatureStatusesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetFeatureStatusesRequest.cs` |
| `AkuityOrganizationV1GetFeatureStatusesResponse` | `src/Akuity/Models/AkuityOrganizationV1GetFeatureStatusesResponse.cs` |
| `OrganizationServiceGetFeatureStatusesError` | `src/Akuity/Errors/OrganizationServiceGetFeatureStatusesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubeVisionUsage

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubeVisionUsage(OrganizationServiceGetKubeVisionUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `AkuityOrganizationV1GetKubeVisionUsageResponse`
- **Error**: `ApiException<OrganizationServiceGetKubeVisionUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubeVisionUsageRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubeVisionUsageRequest.cs` |
| `AkuityOrganizationV1GetKubeVisionUsageResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubeVisionUsageResponse.cs` |
| `OrganizationServiceGetKubeVisionUsageError` | `src/Akuity/Errors/OrganizationServiceGetKubeVisionUsageError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubeVisionUsageToCsv

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubeVisionUsageToCsv(OrganizationServiceGetKubeVisionUsageToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceGetKubeVisionUsageToCsvError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubeVisionUsageToCsvRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubeVisionUsageToCsvRequest.cs` |
| `OrganizationServiceGetKubeVisionUsageToCsvError` | `src/Akuity/Errors/OrganizationServiceGetKubeVisionUsageToCsvError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesAssistantSuggestion

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesAssistantSuggestion(OrganizationServiceGetKubernetesAssistantSuggestionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`, `Body`
- **Returns**: `AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesAssistantSuggestionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesAssistantSuggestionRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesAssistantSuggestionRequest.cs` |
| `AkuityOrganizationV1GetKubernetesAssistantSuggestionRequest` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesAssistantSuggestionRequest.cs` |
| `AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse.cs` |
| `OrganizationServiceGetKubernetesAssistantSuggestionError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesAssistantSuggestionError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesAssistantSuggestion1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesAssistantSuggestion1(OrganizationServiceGetKubernetesAssistantSuggestion1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`, `Body`
- **Returns**: `AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesAssistantSuggestion1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesAssistantSuggestion1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesAssistantSuggestion1Request.cs` |
| `AkuityOrganizationV1GetKubernetesAssistantSuggestionRequest` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesAssistantSuggestionRequest.cs` |
| `AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse.cs` |
| `OrganizationServiceGetKubernetesAssistantSuggestion1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesAssistantSuggestion1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesClusterDetail

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesClusterDetail(OrganizationServiceGetKubernetesClusterDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesClusterDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesClusterDetailError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesClusterDetailRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesClusterDetailRequest.cs` |
| `AkuityOrganizationV1GetKubernetesClusterDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesClusterDetailResponse.cs` |
| `OrganizationServiceGetKubernetesClusterDetailError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesClusterDetailError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesClusterDetail1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesClusterDetail1(OrganizationServiceGetKubernetesClusterDetail1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `InstanceId`, `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesClusterDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesClusterDetail1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesClusterDetail1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesClusterDetail1Request.cs` |
| `AkuityOrganizationV1GetKubernetesClusterDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesClusterDetailResponse.cs` |
| `OrganizationServiceGetKubernetesClusterDetail1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesClusterDetail1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesContainer

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesContainer(OrganizationServiceGetKubernetesContainerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ContainerId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesContainerResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesContainerError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesContainerRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesContainerRequest.cs` |
| `AkuityOrganizationV1GetKubernetesContainerResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesContainerResponse.cs` |
| `OrganizationServiceGetKubernetesContainerError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesContainerError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesContainer1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesContainer1(OrganizationServiceGetKubernetesContainer1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ContainerId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesContainerResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesContainer1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesContainer1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesContainer1Request.cs` |
| `AkuityOrganizationV1GetKubernetesContainerResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesContainerResponse.cs` |
| `OrganizationServiceGetKubernetesContainer1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesContainer1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesEvents

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesEvents(OrganizationServiceGetKubernetesEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesEventsResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesEventsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesEventsRequest.cs` |
| `AkuityOrganizationV1GetKubernetesEventsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesEventsResponse.cs` |
| `OrganizationServiceGetKubernetesEventsError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesEventsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesEvents1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesEvents1(OrganizationServiceGetKubernetesEvents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesEventsResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesEvents1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesEvents1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesEvents1Request.cs` |
| `AkuityOrganizationV1GetKubernetesEventsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesEventsResponse.cs` |
| `OrganizationServiceGetKubernetesEvents1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesEvents1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesImageDetail

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesImageDetail(OrganizationServiceGetKubernetesImageDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`, `imageId` ← `ImageId`
- **Returns**: `AkuityOrganizationV1GetKubernetesImageDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesImageDetailError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesImageDetailRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesImageDetailRequest.cs` |
| `AkuityOrganizationV1GetKubernetesImageDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesImageDetailResponse.cs` |
| `OrganizationServiceGetKubernetesImageDetailError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesImageDetailError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesImageDetail1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesImageDetail1(OrganizationServiceGetKubernetesImageDetail1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`, `imageId` ← `ImageId`
- **Returns**: `AkuityOrganizationV1GetKubernetesImageDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesImageDetail1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesImageDetail1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesImageDetail1Request.cs` |
| `AkuityOrganizationV1GetKubernetesImageDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesImageDetailResponse.cs` |
| `OrganizationServiceGetKubernetesImageDetail1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesImageDetail1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesLogs

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesLogs(OrganizationServiceGetKubernetesLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`, `sinceSeconds` ← `SinceSeconds`, `tailLines` ← `TailLines`, `follow` ← `Follow`, `previous` ← `Previous`, `filter` ← `Filter`
- **Returns**: `AkuityOrganizationV1GetKubernetesLogsResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesLogsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesLogsRequest.cs` |
| `AkuityOrganizationV1GetKubernetesLogsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesLogsResponse.cs` |
| `OrganizationServiceGetKubernetesLogsError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesLogsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesLogs1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesLogs1(OrganizationServiceGetKubernetesLogs1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`, `sinceSeconds` ← `SinceSeconds`, `tailLines` ← `TailLines`, `follow` ← `Follow`, `previous` ← `Previous`, `filter` ← `Filter`
- **Returns**: `AkuityOrganizationV1GetKubernetesLogsResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesLogs1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesLogs1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesLogs1Request.cs` |
| `AkuityOrganizationV1GetKubernetesLogsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesLogsResponse.cs` |
| `OrganizationServiceGetKubernetesLogs1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesLogs1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesManifest

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesManifest(OrganizationServiceGetKubernetesManifestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesManifestResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesManifestError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesManifestRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesManifestRequest.cs` |
| `AkuityOrganizationV1GetKubernetesManifestResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesManifestResponse.cs` |
| `OrganizationServiceGetKubernetesManifestError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesManifestError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesManifest1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesManifest1(OrganizationServiceGetKubernetesManifest1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesManifestResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesManifest1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesManifest1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesManifest1Request.cs` |
| `AkuityOrganizationV1GetKubernetesManifestResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesManifestResponse.cs` |
| `OrganizationServiceGetKubernetesManifest1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesManifest1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesNamespaceDetail

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesNamespaceDetail(OrganizationServiceGetKubernetesNamespaceDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `NamespaceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesNamespaceDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesNamespaceDetailError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesNamespaceDetailRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesNamespaceDetailRequest.cs` |
| `AkuityOrganizationV1GetKubernetesNamespaceDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesNamespaceDetailResponse.cs` |
| `OrganizationServiceGetKubernetesNamespaceDetailError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesNamespaceDetailError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesNamespaceDetail1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesNamespaceDetail1(OrganizationServiceGetKubernetesNamespaceDetail1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `NamespaceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesNamespaceDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesNamespaceDetail1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesNamespaceDetail1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesNamespaceDetail1Request.cs` |
| `AkuityOrganizationV1GetKubernetesNamespaceDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesNamespaceDetailResponse.cs` |
| `OrganizationServiceGetKubernetesNamespaceDetail1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesNamespaceDetail1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesNode

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesNode(OrganizationServiceGetKubernetesNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `NodeId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesNodeResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesNodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesNodeRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesNodeRequest.cs` |
| `AkuityOrganizationV1GetKubernetesNodeResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesNodeResponse.cs` |
| `OrganizationServiceGetKubernetesNodeError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesNodeError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesNode1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesNode1(OrganizationServiceGetKubernetesNode1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `NodeId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesNodeResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesNode1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesNode1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesNode1Request.cs` |
| `AkuityOrganizationV1GetKubernetesNodeResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesNodeResponse.cs` |
| `OrganizationServiceGetKubernetesNode1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesNode1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesPod

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesPod(OrganizationServiceGetKubernetesPodRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `PodId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesPodResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesPodError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesPodRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesPodRequest.cs` |
| `AkuityOrganizationV1GetKubernetesPodResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesPodResponse.cs` |
| `OrganizationServiceGetKubernetesPodError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesPodError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesPod1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesPod1(OrganizationServiceGetKubernetesPod1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `PodId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesPodResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesPod1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesPod1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesPod1Request.cs` |
| `AkuityOrganizationV1GetKubernetesPodResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesPodResponse.cs` |
| `OrganizationServiceGetKubernetesPod1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesPod1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesResourceDetail

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesResourceDetail(OrganizationServiceGetKubernetesResourceDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesResourceDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesResourceDetailError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesResourceDetailRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesResourceDetailRequest.cs` |
| `AkuityOrganizationV1GetKubernetesResourceDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesResourceDetailResponse.cs` |
| `OrganizationServiceGetKubernetesResourceDetailError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesResourceDetailError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesResourceDetail1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesResourceDetail1(OrganizationServiceGetKubernetesResourceDetail1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesResourceDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesResourceDetail1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesResourceDetail1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesResourceDetail1Request.cs` |
| `AkuityOrganizationV1GetKubernetesResourceDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesResourceDetailResponse.cs` |
| `OrganizationServiceGetKubernetesResourceDetail1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesResourceDetail1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesResourceDiff

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesResourceDiff(OrganizationServiceGetKubernetesResourceDiffRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesResourceDiffResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesResourceDiffError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesResourceDiffRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesResourceDiffRequest.cs` |
| `AkuityOrganizationV1GetKubernetesResourceDiffResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesResourceDiffResponse.cs` |
| `OrganizationServiceGetKubernetesResourceDiffError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesResourceDiffError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesResourceDiff1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesResourceDiff1(OrganizationServiceGetKubernetesResourceDiff1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`
- **Returns**: `AkuityOrganizationV1GetKubernetesResourceDiffResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesResourceDiff1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesResourceDiff1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesResourceDiff1Request.cs` |
| `AkuityOrganizationV1GetKubernetesResourceDiffResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesResourceDiffResponse.cs` |
| `OrganizationServiceGetKubernetesResourceDiff1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesResourceDiff1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesSummary

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesSummary(OrganizationServiceGetKubernetesSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1GetKubernetesSummaryResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesSummaryRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesSummaryRequest.cs` |
| `AkuityOrganizationV1GetKubernetesSummaryResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesSummaryResponse.cs` |
| `OrganizationServiceGetKubernetesSummaryError` | `src/Akuity/Errors/OrganizationServiceGetKubernetesSummaryError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetKubernetesSummary1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetKubernetesSummary1(OrganizationServiceGetKubernetesSummary1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1GetKubernetesSummaryResponse`
- **Error**: `ApiException<OrganizationServiceGetKubernetesSummary1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetKubernetesSummary1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesSummary1Request.cs` |
| `AkuityOrganizationV1GetKubernetesSummaryResponse` | `src/Akuity/Models/AkuityOrganizationV1GetKubernetesSummaryResponse.cs` |
| `OrganizationServiceGetKubernetesSummary1Error` | `src/Akuity/Errors/OrganizationServiceGetKubernetesSummary1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetNotificationConfig

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetNotificationConfig(OrganizationServiceGetNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Returns**: `AkuityOrganizationV1GetNotificationConfigResponse`
- **Error**: `ApiException<OrganizationServiceGetNotificationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetNotificationConfigRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetNotificationConfigRequest.cs` |
| `AkuityOrganizationV1GetNotificationConfigResponse` | `src/Akuity/Models/AkuityOrganizationV1GetNotificationConfigResponse.cs` |
| `OrganizationServiceGetNotificationConfigError` | `src/Akuity/Errors/OrganizationServiceGetNotificationConfigError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetNotificationDeliveryHistoryDetail

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetNotificationDeliveryHistoryDetail(OrganizationServiceGetNotificationDeliveryHistoryDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConfigId`, `Id`
- **Returns**: `AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse`
- **Error**: `ApiException<OrganizationServiceGetNotificationDeliveryHistoryDetailError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetNotificationDeliveryHistoryDetailRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetNotificationDeliveryHistoryDetailRequest.cs` |
| `AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse` | `src/Akuity/Models/AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse.cs` |
| `OrganizationServiceGetNotificationDeliveryHistoryDetailError` | `src/Akuity/Errors/OrganizationServiceGetNotificationDeliveryHistoryDetailError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetOidcMap

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetOidcMap(OrganizationServiceGetOidcMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1GetOidcMapResponse`
- **Error**: `ApiException<OrganizationServiceGetOidcMapError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetOidcMapRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetOidcMapRequest.cs` |
| `AkuityOrganizationV1GetOidcMapResponse` | `src/Akuity/Models/AkuityOrganizationV1GetOidcMapResponse.cs` |
| `OrganizationServiceGetOidcMapError` | `src/Akuity/Errors/OrganizationServiceGetOidcMapError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetOrganization

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetOrganization(OrganizationServiceGetOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `idType` ← `IdType`
- **Returns**: `AkuityOrganizationV1GetOrganizationResponse`
- **Error**: `ApiException<OrganizationServiceGetOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetOrganizationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetOrganizationRequest.cs` |
| `AkuityTypesIdV1Type` | `src/Akuity/Models/Enums/AkuityTypesIdV1Type.cs` |
| `AkuityOrganizationV1GetOrganizationResponse` | `src/Akuity/Models/AkuityOrganizationV1GetOrganizationResponse.cs` |
| `OrganizationServiceGetOrganizationError` | `src/Akuity/Errors/OrganizationServiceGetOrganizationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetOrganizationPermissions

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetOrganizationPermissions(OrganizationServiceGetOrganizationPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1GetOrganizationPermissionsResponse`
- **Error**: `ApiException<OrganizationServiceGetOrganizationPermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetOrganizationPermissionsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetOrganizationPermissionsRequest.cs` |
| `AkuityOrganizationV1GetOrganizationPermissionsResponse` | `src/Akuity/Models/AkuityOrganizationV1GetOrganizationPermissionsResponse.cs` |
| `OrganizationServiceGetOrganizationPermissionsError` | `src/Akuity/Errors/OrganizationServiceGetOrganizationPermissionsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetSsoConfiguration

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetSsoConfiguration(OrganizationServiceGetSsoConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1GetSsoConfigurationResponse`
- **Error**: `ApiException<OrganizationServiceGetSsoConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetSsoConfigurationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetSsoConfigurationRequest.cs` |
| `AkuityOrganizationV1GetSsoConfigurationResponse` | `src/Akuity/Models/AkuityOrganizationV1GetSsoConfigurationResponse.cs` |
| `OrganizationServiceGetSsoConfigurationError` | `src/Akuity/Errors/OrganizationServiceGetSsoConfigurationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetTeam

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetTeam(OrganizationServiceGetTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Name`
- **Returns**: `AkuityOrganizationV1GetTeamResponse`
- **Error**: `ApiException<OrganizationServiceGetTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetTeamRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetTeamRequest.cs` |
| `AkuityOrganizationV1GetTeamResponse` | `src/Akuity/Models/AkuityOrganizationV1GetTeamResponse.cs` |
| `OrganizationServiceGetTeamError` | `src/Akuity/Errors/OrganizationServiceGetTeamError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetTeamMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetTeamMember(OrganizationServiceGetTeamMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `TeamName`, `Id`
- **Returns**: `AkuityOrganizationV1GetTeamMemberResponse`
- **Error**: `ApiException<OrganizationServiceGetTeamMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetTeamMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetTeamMemberRequest.cs` |
| `AkuityOrganizationV1GetTeamMemberResponse` | `src/Akuity/Models/AkuityOrganizationV1GetTeamMemberResponse.cs` |
| `OrganizationServiceGetTeamMemberError` | `src/Akuity/Errors/OrganizationServiceGetTeamMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetTeamOidcMap

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetTeamOidcMap(OrganizationServiceGetTeamOidcMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `AkuityOrganizationV1GetTeamOidcMapResponse`
- **Error**: `ApiException<OrganizationServiceGetTeamOidcMapError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetTeamOidcMapRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetTeamOidcMapRequest.cs` |
| `AkuityOrganizationV1GetTeamOidcMapResponse` | `src/Akuity/Models/AkuityOrganizationV1GetTeamOidcMapResponse.cs` |
| `OrganizationServiceGetTeamOidcMapError` | `src/Akuity/Errors/OrganizationServiceGetTeamOidcMapError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetUserRoleInOrganization

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetUserRoleInOrganization(OrganizationServiceGetUserRoleInOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1GetUserRoleInOrganizationResponse`
- **Error**: `ApiException<OrganizationServiceGetUserRoleInOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetUserRoleInOrganizationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetUserRoleInOrganizationRequest.cs` |
| `AkuityOrganizationV1GetUserRoleInOrganizationResponse` | `src/Akuity/Models/AkuityOrganizationV1GetUserRoleInOrganizationResponse.cs` |
| `OrganizationServiceGetUserRoleInOrganizationError` | `src/Akuity/Errors/OrganizationServiceGetUserRoleInOrganizationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetWorkspace

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetWorkspace(OrganizationServiceGetWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Returns**: `AkuityOrganizationV1GetWorkspaceResponse`
- **Error**: `ApiException<OrganizationServiceGetWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetWorkspaceRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetWorkspaceRequest.cs` |
| `AkuityOrganizationV1GetWorkspaceResponse` | `src/Akuity/Models/AkuityOrganizationV1GetWorkspaceResponse.cs` |
| `OrganizationServiceGetWorkspaceError` | `src/Akuity/Errors/OrganizationServiceGetWorkspaceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetWorkspaceCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetWorkspaceCustomRole(OrganizationServiceGetWorkspaceCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityOrganizationV1GetWorkspaceCustomRoleResponse`
- **Error**: `ApiException<OrganizationServiceGetWorkspaceCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetWorkspaceCustomRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetWorkspaceCustomRoleRequest.cs` |
| `AkuityOrganizationV1GetWorkspaceCustomRoleResponse` | `src/Akuity/Models/AkuityOrganizationV1GetWorkspaceCustomRoleResponse.cs` |
| `OrganizationServiceGetWorkspaceCustomRoleError` | `src/Akuity/Errors/OrganizationServiceGetWorkspaceCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceGetWorkspaceMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceGetWorkspaceMember(OrganizationServiceGetWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `AkuityOrganizationV1GetWorkspaceMemberResponse`
- **Error**: `ApiException<OrganizationServiceGetWorkspaceMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceGetWorkspaceMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceGetWorkspaceMemberRequest.cs` |
| `AkuityOrganizationV1GetWorkspaceMemberResponse` | `src/Akuity/Models/AkuityOrganizationV1GetWorkspaceMemberResponse.cs` |
| `OrganizationServiceGetWorkspaceMemberError` | `src/Akuity/Errors/OrganizationServiceGetWorkspaceMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceInviteMembers

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceInviteMembers(OrganizationServiceInviteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceInviteMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceInviteMembersRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceInviteMembersRequest.cs` |
| `AkuityOrganizationV1InviteMembersRequest` | `src/Akuity/Models/AkuityOrganizationV1InviteMembersRequest.cs` |
| `OrganizationServiceInviteMembersError` | `src/Akuity/Errors/OrganizationServiceInviteMembersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceJoinOrganization

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceJoinOrganization(OrganizationServiceJoinOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1JoinOrganizationResponse`
- **Error**: `ApiException<OrganizationServiceJoinOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceJoinOrganizationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceJoinOrganizationRequest.cs` |
| `AkuityOrganizationV1JoinOrganizationResponse` | `src/Akuity/Models/AkuityOrganizationV1JoinOrganizationResponse.cs` |
| `OrganizationServiceJoinOrganizationError` | `src/Akuity/Errors/OrganizationServiceJoinOrganizationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAiConversationSuggestions

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAiConversationSuggestions(OrganizationServiceListAiConversationSuggestionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `Body`
- **Returns**: `AkuityOrganizationV1ListAiConversationSuggestionsResponse`
- **Error**: `ApiException<OrganizationServiceListAiConversationSuggestionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListAiConversationSuggestionsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListAiConversationSuggestionsRequest.cs` |
| `AkuityOrganizationV1ListAiConversationSuggestionsRequest` | `src/Akuity/Models/AkuityOrganizationV1ListAiConversationSuggestionsRequest.cs` |
| `AkuityOrganizationV1ListAiConversationSuggestionsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAiConversationSuggestionsResponse.cs` |
| `OrganizationServiceListAiConversationSuggestionsError` | `src/Akuity/Errors/OrganizationServiceListAiConversationSuggestionsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAiConversationSuggestions1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAiConversationSuggestions1(OrganizationServiceListAiConversationSuggestions1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `Body`
- **Returns**: `AkuityOrganizationV1ListAiConversationSuggestionsResponse`
- **Error**: `ApiException<OrganizationServiceListAiConversationSuggestions1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListAiConversationSuggestions1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListAiConversationSuggestions1Request.cs` |
| `AkuityOrganizationV1ListAiConversationSuggestionsRequest` | `src/Akuity/Models/AkuityOrganizationV1ListAiConversationSuggestionsRequest.cs` |
| `AkuityOrganizationV1ListAiConversationSuggestionsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAiConversationSuggestionsResponse.cs` |
| `OrganizationServiceListAiConversationSuggestions1Error` | `src/Akuity/Errors/OrganizationServiceListAiConversationSuggestions1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAiConversations

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAiConversations(OrganizationServiceListAiConversationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `incidentOnly` ← `IncidentOnly`, `incidentStatus` ← `IncidentStatus`, `application` ← `Application`, `namespace` ← `Namespace`, `titleContains` ← `TitleContains`, `offset` ← `Offset`, `limit` ← `Limit`, `clusterId` ← `ClusterId`, `kargoProject` ← `KargoProject`, `kargoInstanceId` ← `KargoInstanceId`, `scheduledTaskOnly` ← `ScheduledTaskOnly`, `scheduledTaskStatus` ← `ScheduledTaskStatus`, `startTime` ← `StartTime`, `endTime` ← `EndTime`, `hasUserInteractions` ← `HasUserInteractions`
- **Returns**: `AkuityOrganizationV1ListAiConversationsResponse`
- **Error**: `ApiException<OrganizationServiceListAiConversationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListAiConversationsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListAiConversationsRequest.cs` |
| `AkuityOrganizationV1IncidentStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1IncidentStatus.cs` |
| `AkuityOrganizationV1ScheduledTaskStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1ScheduledTaskStatus.cs` |
| `AkuityOrganizationV1ListAiConversationsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAiConversationsResponse.cs` |
| `OrganizationServiceListAiConversationsError` | `src/Akuity/Errors/OrganizationServiceListAiConversationsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAiConversations1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAiConversations1(OrganizationServiceListAiConversations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `incidentOnly` ← `IncidentOnly`, `incidentStatus` ← `IncidentStatus`, `application` ← `Application`, `namespace` ← `Namespace`, `titleContains` ← `TitleContains`, `offset` ← `Offset`, `limit` ← `Limit`, `clusterId` ← `ClusterId`, `kargoProject` ← `KargoProject`, `kargoInstanceId` ← `KargoInstanceId`, `scheduledTaskOnly` ← `ScheduledTaskOnly`, `scheduledTaskStatus` ← `ScheduledTaskStatus`, `startTime` ← `StartTime`, `endTime` ← `EndTime`, `hasUserInteractions` ← `HasUserInteractions`
- **Returns**: `AkuityOrganizationV1ListAiConversationsResponse`
- **Error**: `ApiException<OrganizationServiceListAiConversations1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListAiConversations1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListAiConversations1Request.cs` |
| `AkuityOrganizationV1IncidentStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1IncidentStatus.cs` |
| `AkuityOrganizationV1ScheduledTaskStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1ScheduledTaskStatus.cs` |
| `AkuityOrganizationV1ListAiConversationsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAiConversationsResponse.cs` |
| `OrganizationServiceListAiConversations1Error` | `src/Akuity/Errors/OrganizationServiceListAiConversations1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAiTools

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAiTools(OrganizationServiceListAiToolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `AkuityOrganizationV1ListAiToolsResponse`
- **Error**: `ApiException<OrganizationServiceListAiToolsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListAiToolsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListAiToolsRequest.cs` |
| `AkuityOrganizationV1ListAiToolsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAiToolsResponse.cs` |
| `OrganizationServiceListAiToolsError` | `src/Akuity/Errors/OrganizationServiceListAiToolsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAiTools1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAiTools1(OrganizationServiceListAiTools1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `AkuityOrganizationV1ListAiToolsResponse`
- **Error**: `ApiException<OrganizationServiceListAiTools1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListAiTools1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListAiTools1Request.cs` |
| `AkuityOrganizationV1ListAiToolsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAiToolsResponse.cs` |
| `OrganizationServiceListAiTools1Error` | `src/Akuity/Errors/OrganizationServiceListAiTools1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListArgoCdApplications

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListArgoCdApplications(OrganizationServiceListArgoCdApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `filler` ← `Filler`, `clusterLabelSelector` ← `ClusterLabelSelector`, `search` ← `Search`, `groupBy` ← `GroupBy`
- **Returns**: `AkuityOrganizationV1ListArgoCdApplicationsResponse`
- **Error**: `ApiException<OrganizationServiceListArgoCdApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListArgoCdApplicationsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListArgoCdApplicationsRequest.cs` |
| `AkuityOrganizationV1ApplicationFiller` | `src/Akuity/Models/Enums/AkuityOrganizationV1ApplicationFiller.cs` |
| `AkuityOrganizationV1ApplicationGroupBy` | `src/Akuity/Models/Enums/AkuityOrganizationV1ApplicationGroupBy.cs` |
| `AkuityOrganizationV1ListArgoCdApplicationsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListArgoCdApplicationsResponse.cs` |
| `OrganizationServiceListArgoCdApplicationsError` | `src/Akuity/Errors/OrganizationServiceListArgoCdApplicationsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListArgoCdApplications1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListArgoCdApplications1(OrganizationServiceListArgoCdApplications1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `filler` ← `Filler`, `clusterLabelSelector` ← `ClusterLabelSelector`, `search` ← `Search`, `groupBy` ← `GroupBy`
- **Returns**: `AkuityOrganizationV1ListArgoCdApplicationsResponse`
- **Error**: `ApiException<OrganizationServiceListArgoCdApplications1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListArgoCdApplications1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListArgoCdApplications1Request.cs` |
| `AkuityOrganizationV1ApplicationFiller` | `src/Akuity/Models/Enums/AkuityOrganizationV1ApplicationFiller.cs` |
| `AkuityOrganizationV1ApplicationGroupBy` | `src/Akuity/Models/Enums/AkuityOrganizationV1ApplicationGroupBy.cs` |
| `AkuityOrganizationV1ListArgoCdApplicationsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListArgoCdApplicationsResponse.cs` |
| `OrganizationServiceListArgoCdApplications1Error` | `src/Akuity/Errors/OrganizationServiceListArgoCdApplications1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListArgocdInstancesQuota

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListArgocdInstancesQuota(OrganizationServiceListArgocdInstancesQuotaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `AkuityOrganizationV1ListArgocdInstancesQuotaResponse`
- **Error**: `ApiException<OrganizationServiceListArgocdInstancesQuotaError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListArgocdInstancesQuotaRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListArgocdInstancesQuotaRequest.cs` |
| `AkuityOrganizationV1ListArgocdInstancesQuotaResponse` | `src/Akuity/Models/AkuityOrganizationV1ListArgocdInstancesQuotaResponse.cs` |
| `OrganizationServiceListArgocdInstancesQuotaError` | `src/Akuity/Errors/OrganizationServiceListArgocdInstancesQuotaError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAuditLogsArchives

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAuditLogsArchives(OrganizationServiceListAuditLogsArchivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1ListAuditLogsArchivesResponse`
- **Error**: `ApiException<OrganizationServiceListAuditLogsArchivesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListAuditLogsArchivesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListAuditLogsArchivesRequest.cs` |
| `AkuityOrganizationV1ListAuditLogsArchivesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAuditLogsArchivesResponse.cs` |
| `OrganizationServiceListAuditLogsArchivesError` | `src/Akuity/Errors/OrganizationServiceListAuditLogsArchivesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAuthenticatedUserOrganizations

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAuthenticatedUserOrganizations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse`
- **Error**: `ApiException<OrganizationServiceListAuthenticatedUserOrganizationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse.cs` |
| `OrganizationServiceListAuthenticatedUserOrganizationsError` | `src/Akuity/Errors/OrganizationServiceListAuthenticatedUserOrganizationsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListAvailablePlans

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListAvailablePlans(OrganizationServiceListAvailablePlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `id` ← `Id`
- **Returns**: `AkuityOrganizationV1ListAvailablePlansResponse`
- **Error**: `ApiException<OrganizationServiceListAvailablePlansError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListAvailablePlansRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListAvailablePlansRequest.cs` |
| `AkuityOrganizationV1ListAvailablePlansResponse` | `src/Akuity/Models/AkuityOrganizationV1ListAvailablePlansResponse.cs` |
| `OrganizationServiceListAvailablePlansError` | `src/Akuity/Errors/OrganizationServiceListAvailablePlansError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListCustomRoles

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListCustomRoles(OrganizationServiceListCustomRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListCustomRolesResponse`
- **Error**: `ApiException<OrganizationServiceListCustomRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListCustomRolesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListCustomRolesRequest.cs` |
| `AkuityOrganizationV1ListCustomRolesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListCustomRolesResponse.cs` |
| `OrganizationServiceListCustomRolesError` | `src/Akuity/Errors/OrganizationServiceListCustomRolesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKargoInstancesQuota

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKargoInstancesQuota(OrganizationServiceListKargoInstancesQuotaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `AkuityOrganizationV1ListKargoInstancesQuotaResponse`
- **Error**: `ApiException<OrganizationServiceListKargoInstancesQuotaError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKargoInstancesQuotaRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKargoInstancesQuotaRequest.cs` |
| `AkuityOrganizationV1ListKargoInstancesQuotaResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKargoInstancesQuotaResponse.cs` |
| `OrganizationServiceListKargoInstancesQuotaError` | `src/Akuity/Errors/OrganizationServiceListKargoInstancesQuotaError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesAuditLogs

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesAuditLogs(OrganizationServiceListKubernetesAuditLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`, `actorId` ← `ActorId`, `action` ← `Action`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListKubernetesAuditLogsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesAuditLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesAuditLogsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesAuditLogsRequest.cs` |
| `AkuityOrganizationV1ListKubernetesAuditLogsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesAuditLogsResponse.cs` |
| `OrganizationServiceListKubernetesAuditLogsError` | `src/Akuity/Errors/OrganizationServiceListKubernetesAuditLogsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesAuditLogs1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesAuditLogs1(OrganizationServiceListKubernetesAuditLogs1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterId` ← `ClusterId`, `actorId` ← `ActorId`, `action` ← `Action`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListKubernetesAuditLogsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesAuditLogs1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesAuditLogs1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesAuditLogs1Request.cs` |
| `AkuityOrganizationV1ListKubernetesAuditLogsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesAuditLogsResponse.cs` |
| `OrganizationServiceListKubernetesAuditLogs1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesAuditLogs1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesContainers

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesContainers(OrganizationServiceListKubernetesContainersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `podId` ← `PodId`, `orderBy` ← `OrderBy`, `image` ← `Image`, `imageTag` ← `ImageTag`, `limit` ← `Limit`, `offset` ← `Offset`, `nameContains` ← `NameContains`, `status` ← `Status`, `type` ← `Type`, `imageDigest` ← `ImageDigest`, `namespace` ← `Namespace`, `podName` ← `PodName`
- **Returns**: `AkuityOrganizationV1ListKubernetesContainersResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesContainersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesContainersRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesContainersRequest.cs` |
| `AkuityOrganizationV1ContainerStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1ContainerStatus.cs` |
| `AkuityOrganizationV1ContainerType` | `src/Akuity/Models/Enums/AkuityOrganizationV1ContainerType.cs` |
| `AkuityOrganizationV1ListKubernetesContainersResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesContainersResponse.cs` |
| `OrganizationServiceListKubernetesContainersError` | `src/Akuity/Errors/OrganizationServiceListKubernetesContainersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesContainers1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesContainers1(OrganizationServiceListKubernetesContainers1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `podId` ← `PodId`, `orderBy` ← `OrderBy`, `image` ← `Image`, `imageTag` ← `ImageTag`, `limit` ← `Limit`, `offset` ← `Offset`, `nameContains` ← `NameContains`, `status` ← `Status`, `type` ← `Type`, `imageDigest` ← `ImageDigest`, `namespace` ← `Namespace`, `podName` ← `PodName`
- **Returns**: `AkuityOrganizationV1ListKubernetesContainersResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesContainers1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesContainers1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesContainers1Request.cs` |
| `AkuityOrganizationV1ContainerStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1ContainerStatus.cs` |
| `AkuityOrganizationV1ContainerType` | `src/Akuity/Models/Enums/AkuityOrganizationV1ContainerType.cs` |
| `AkuityOrganizationV1ListKubernetesContainersResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesContainersResponse.cs` |
| `OrganizationServiceListKubernetesContainers1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesContainers1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesContainersToCsv

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesContainersToCsv(OrganizationServiceListKubernetesContainersToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `podId` ← `PodId`, `orderBy` ← `OrderBy`, `image` ← `Image`, `imageTag` ← `ImageTag`, `limit` ← `Limit`, `offset` ← `Offset`, `nameContains` ← `NameContains`, `status` ← `Status`, `type` ← `Type`, `imageDigest` ← `ImageDigest`, `namespace` ← `Namespace`, `podName` ← `PodName`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceListKubernetesContainersToCsvError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesContainersToCsvRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesContainersToCsvRequest.cs` |
| `AkuityOrganizationV1ContainerStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1ContainerStatus.cs` |
| `AkuityOrganizationV1ContainerType` | `src/Akuity/Models/Enums/AkuityOrganizationV1ContainerType.cs` |
| `OrganizationServiceListKubernetesContainersToCsvError` | `src/Akuity/Errors/OrganizationServiceListKubernetesContainersToCsvError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesContainersToCsv1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesContainersToCsv1(OrganizationServiceListKubernetesContainersToCsv1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `podId` ← `PodId`, `orderBy` ← `OrderBy`, `image` ← `Image`, `imageTag` ← `ImageTag`, `limit` ← `Limit`, `offset` ← `Offset`, `nameContains` ← `NameContains`, `status` ← `Status`, `type` ← `Type`, `imageDigest` ← `ImageDigest`, `namespace` ← `Namespace`, `podName` ← `PodName`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceListKubernetesContainersToCsv1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesContainersToCsv1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesContainersToCsv1Request.cs` |
| `AkuityOrganizationV1ContainerStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1ContainerStatus.cs` |
| `AkuityOrganizationV1ContainerType` | `src/Akuity/Models/Enums/AkuityOrganizationV1ContainerType.cs` |
| `OrganizationServiceListKubernetesContainersToCsv1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesContainersToCsv1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesDeprecatedApIs

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesDeprecatedApIs(OrganizationServiceListKubernetesDeprecatedApIsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `orderBy` ← `OrderBy`, `group` ← `Group`, `version` ← `Version`, `kind` ← `Kind`, `limit` ← `Limit`, `offset` ← `Offset`, `apiVersionContains` ← `ApiVersionContains`, `severity` ← `Severity`
- **Returns**: `AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesDeprecatedApIsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesDeprecatedApIsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesDeprecatedApIsRequest.cs` |
| `AkuityTypesK8SV1DeprecatedInfoSeverity` | `src/Akuity/Models/Enums/AkuityTypesK8SV1DeprecatedInfoSeverity.cs` |
| `AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse.cs` |
| `OrganizationServiceListKubernetesDeprecatedApIsError` | `src/Akuity/Errors/OrganizationServiceListKubernetesDeprecatedApIsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesDeprecatedApIs1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesDeprecatedApIs1(OrganizationServiceListKubernetesDeprecatedApIs1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `orderBy` ← `OrderBy`, `group` ← `Group`, `version` ← `Version`, `kind` ← `Kind`, `limit` ← `Limit`, `offset` ← `Offset`, `apiVersionContains` ← `ApiVersionContains`, `severity` ← `Severity`
- **Returns**: `AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesDeprecatedApIs1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesDeprecatedApIs1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesDeprecatedApIs1Request.cs` |
| `AkuityTypesK8SV1DeprecatedInfoSeverity` | `src/Akuity/Models/Enums/AkuityTypesK8SV1DeprecatedInfoSeverity.cs` |
| `AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse.cs` |
| `OrganizationServiceListKubernetesDeprecatedApIs1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesDeprecatedApIs1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesDeprecatedApIsToCsv

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesDeprecatedApIsToCsv(OrganizationServiceListKubernetesDeprecatedApIsToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `orderBy` ← `OrderBy`, `group` ← `Group`, `version` ← `Version`, `kind` ← `Kind`, `limit` ← `Limit`, `offset` ← `Offset`, `apiVersionContains` ← `ApiVersionContains`, `severity` ← `Severity`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceListKubernetesDeprecatedApIsToCsvError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesDeprecatedApIsToCsvRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesDeprecatedApIsToCsvRequest.cs` |
| `AkuityTypesK8SV1DeprecatedInfoSeverity` | `src/Akuity/Models/Enums/AkuityTypesK8SV1DeprecatedInfoSeverity.cs` |
| `OrganizationServiceListKubernetesDeprecatedApIsToCsvError` | `src/Akuity/Errors/OrganizationServiceListKubernetesDeprecatedApIsToCsvError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesDeprecatedApIsToCsv1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesDeprecatedApIsToCsv1(OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `orderBy` ← `OrderBy`, `group` ← `Group`, `version` ← `Version`, `kind` ← `Kind`, `limit` ← `Limit`, `offset` ← `Offset`, `apiVersionContains` ← `ApiVersionContains`, `severity` ← `Severity`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceListKubernetesDeprecatedApIsToCsv1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request.cs` |
| `AkuityTypesK8SV1DeprecatedInfoSeverity` | `src/Akuity/Models/Enums/AkuityTypesK8SV1DeprecatedInfoSeverity.cs` |
| `OrganizationServiceListKubernetesDeprecatedApIsToCsv1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesDeprecatedApIsToCsv1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesEnabledClusters

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesEnabledClusters(OrganizationServiceListKubernetesEnabledClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `hasDeprecatedApis` ← `HasDeprecatedApis`
- **Returns**: `AkuityOrganizationV1ListKubernetesEnabledClustersResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesEnabledClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesEnabledClustersRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesEnabledClustersRequest.cs` |
| `AkuityOrganizationV1ListKubernetesEnabledClustersResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesEnabledClustersResponse.cs` |
| `OrganizationServiceListKubernetesEnabledClustersError` | `src/Akuity/Errors/OrganizationServiceListKubernetesEnabledClustersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesEnabledClusters1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesEnabledClusters1(OrganizationServiceListKubernetesEnabledClusters1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `hasDeprecatedApis` ← `HasDeprecatedApis`
- **Returns**: `AkuityOrganizationV1ListKubernetesEnabledClustersResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesEnabledClusters1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesEnabledClusters1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesEnabledClusters1Request.cs` |
| `AkuityOrganizationV1ListKubernetesEnabledClustersResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesEnabledClustersResponse.cs` |
| `OrganizationServiceListKubernetesEnabledClusters1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesEnabledClusters1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesImages

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesImages(OrganizationServiceListKubernetesImagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `orderBy` ← `OrderBy`, `limit` ← `Limit`, `offset` ← `Offset`, `nameContains` ← `NameContains`, `digest` ← `Digest`
- **Returns**: `AkuityOrganizationV1ListKubernetesImagesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesImagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesImagesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesImagesRequest.cs` |
| `AkuityOrganizationV1ListKubernetesImagesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesImagesResponse.cs` |
| `OrganizationServiceListKubernetesImagesError` | `src/Akuity/Errors/OrganizationServiceListKubernetesImagesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesImages1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesImages1(OrganizationServiceListKubernetesImages1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `orderBy` ← `OrderBy`, `limit` ← `Limit`, `offset` ← `Offset`, `nameContains` ← `NameContains`, `digest` ← `Digest`
- **Returns**: `AkuityOrganizationV1ListKubernetesImagesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesImages1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesImages1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesImages1Request.cs` |
| `AkuityOrganizationV1ListKubernetesImagesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesImagesResponse.cs` |
| `OrganizationServiceListKubernetesImages1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesImages1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesImagesToCsv

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesImagesToCsv(OrganizationServiceListKubernetesImagesToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `orderBy` ← `OrderBy`, `limit` ← `Limit`, `offset` ← `Offset`, `nameContains` ← `NameContains`, `digest` ← `Digest`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceListKubernetesImagesToCsvError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesImagesToCsvRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesImagesToCsvRequest.cs` |
| `OrganizationServiceListKubernetesImagesToCsvError` | `src/Akuity/Errors/OrganizationServiceListKubernetesImagesToCsvError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesImagesToCsv1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesImagesToCsv1(OrganizationServiceListKubernetesImagesToCsv1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `orderBy` ← `OrderBy`, `limit` ← `Limit`, `offset` ← `Offset`, `nameContains` ← `NameContains`, `digest` ← `Digest`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceListKubernetesImagesToCsv1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesImagesToCsv1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesImagesToCsv1Request.cs` |
| `OrganizationServiceListKubernetesImagesToCsv1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesImagesToCsv1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesNamespaces

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesNamespaces(OrganizationServiceListKubernetesNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `nodeName` ← `NodeName`
- **Returns**: `AkuityOrganizationV1ListKubernetesNamespacesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesNamespacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesNamespacesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNamespacesRequest.cs` |
| `AkuityOrganizationV1ListKubernetesNamespacesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesNamespacesResponse.cs` |
| `OrganizationServiceListKubernetesNamespacesError` | `src/Akuity/Errors/OrganizationServiceListKubernetesNamespacesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesNamespaces1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesNamespaces1(OrganizationServiceListKubernetesNamespaces1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `nodeName` ← `NodeName`
- **Returns**: `AkuityOrganizationV1ListKubernetesNamespacesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesNamespaces1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesNamespaces1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNamespaces1Request.cs` |
| `AkuityOrganizationV1ListKubernetesNamespacesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesNamespacesResponse.cs` |
| `OrganizationServiceListKubernetesNamespaces1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesNamespaces1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesNamespacesDetails

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesNamespacesDetails(OrganizationServiceListKubernetesNamespacesDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `groupBy` ← `GroupBy`, `filler` ← `Filler`
- **Returns**: `AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesNamespacesDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesNamespacesDetailsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNamespacesDetailsRequest.cs` |
| `AkuityOrganizationV1NamespaceGroupBy` | `src/Akuity/Models/Enums/AkuityOrganizationV1NamespaceGroupBy.cs` |
| `AkuityOrganizationV1NamespaceFiller` | `src/Akuity/Models/Enums/AkuityOrganizationV1NamespaceFiller.cs` |
| `AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse.cs` |
| `OrganizationServiceListKubernetesNamespacesDetailsError` | `src/Akuity/Errors/OrganizationServiceListKubernetesNamespacesDetailsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesNamespacesDetails1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesNamespacesDetails1(OrganizationServiceListKubernetesNamespacesDetails1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `groupBy` ← `GroupBy`, `filler` ← `Filler`
- **Returns**: `AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesNamespacesDetails1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesNamespacesDetails1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNamespacesDetails1Request.cs` |
| `AkuityOrganizationV1NamespaceGroupBy` | `src/Akuity/Models/Enums/AkuityOrganizationV1NamespaceGroupBy.cs` |
| `AkuityOrganizationV1NamespaceFiller` | `src/Akuity/Models/Enums/AkuityOrganizationV1NamespaceFiller.cs` |
| `AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse.cs` |
| `OrganizationServiceListKubernetesNamespacesDetails1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesNamespacesDetails1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesNodes

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesNodes(OrganizationServiceListKubernetesNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `groupBy` ← `GroupBy`, `filler` ← `Filler`
- **Returns**: `AkuityOrganizationV1ListKubernetesNodesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesNodesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesNodesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNodesRequest.cs` |
| `AkuityOrganizationV1NodeGroupBy` | `src/Akuity/Models/Enums/AkuityOrganizationV1NodeGroupBy.cs` |
| `AkuityOrganizationV1NodeFiller` | `src/Akuity/Models/Enums/AkuityOrganizationV1NodeFiller.cs` |
| `AkuityOrganizationV1ListKubernetesNodesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesNodesResponse.cs` |
| `OrganizationServiceListKubernetesNodesError` | `src/Akuity/Errors/OrganizationServiceListKubernetesNodesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesNodes1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesNodes1(OrganizationServiceListKubernetesNodes1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `groupBy` ← `GroupBy`, `filler` ← `Filler`
- **Returns**: `AkuityOrganizationV1ListKubernetesNodesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesNodes1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesNodes1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNodes1Request.cs` |
| `AkuityOrganizationV1NodeGroupBy` | `src/Akuity/Models/Enums/AkuityOrganizationV1NodeGroupBy.cs` |
| `AkuityOrganizationV1NodeFiller` | `src/Akuity/Models/Enums/AkuityOrganizationV1NodeFiller.cs` |
| `AkuityOrganizationV1ListKubernetesNodesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesNodesResponse.cs` |
| `OrganizationServiceListKubernetesNodes1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesNodes1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesPods

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesPods(OrganizationServiceListKubernetesPodsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `groupBy` ← `GroupBy`, `filler` ← `Filler`
- **Returns**: `AkuityOrganizationV1ListKubernetesPodsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesPodsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesPodsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesPodsRequest.cs` |
| `AkuityOrganizationV1PodGroupBy` | `src/Akuity/Models/Enums/AkuityOrganizationV1PodGroupBy.cs` |
| `AkuityOrganizationV1PodFiller` | `src/Akuity/Models/Enums/AkuityOrganizationV1PodFiller.cs` |
| `AkuityOrganizationV1ListKubernetesPodsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesPodsResponse.cs` |
| `OrganizationServiceListKubernetesPodsError` | `src/Akuity/Errors/OrganizationServiceListKubernetesPodsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesPods1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesPods1(OrganizationServiceListKubernetesPods1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `groupBy` ← `GroupBy`, `filler` ← `Filler`
- **Returns**: `AkuityOrganizationV1ListKubernetesPodsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesPods1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesPods1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesPods1Request.cs` |
| `AkuityOrganizationV1PodGroupBy` | `src/Akuity/Models/Enums/AkuityOrganizationV1PodGroupBy.cs` |
| `AkuityOrganizationV1PodFiller` | `src/Akuity/Models/Enums/AkuityOrganizationV1PodFiller.cs` |
| `AkuityOrganizationV1ListKubernetesPodsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesPodsResponse.cs` |
| `OrganizationServiceListKubernetesPods1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesPods1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesResourceTypes

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesResourceTypes(OrganizationServiceListKubernetesResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`
- **Returns**: `AkuityOrganizationV1ListKubernetesResourceTypesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesResourceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesResourceTypesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourceTypesRequest.cs` |
| `AkuityOrganizationV1ListKubernetesResourceTypesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesResourceTypesResponse.cs` |
| `OrganizationServiceListKubernetesResourceTypesError` | `src/Akuity/Errors/OrganizationServiceListKubernetesResourceTypesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesResourceTypes1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesResourceTypes1(OrganizationServiceListKubernetesResourceTypes1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`
- **Returns**: `AkuityOrganizationV1ListKubernetesResourceTypesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesResourceTypes1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesResourceTypes1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourceTypes1Request.cs` |
| `AkuityOrganizationV1ListKubernetesResourceTypesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesResourceTypesResponse.cs` |
| `OrganizationServiceListKubernetesResourceTypes1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesResourceTypes1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesResources

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesResources(OrganizationServiceListKubernetesResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `namespaces` ← `Namespaces`, `kind` ← `Kind`, `group` ← `Group`, `limit` ← `Limit`, `offset` ← `Offset`, `ownerId` ← `OwnerId`, `nameContains` ← `NameContains`, `orderBy` ← `OrderBy`, `version` ← `Version`, `where` ← `Where`, `hasDeletionTimestamp` ← `HasDeletionTimestamp`, `treeView` ← `TreeView`, `name` ← `Name`, `treeViewNameContains` ← `TreeViewNameContains`, `treeViewResourceKinds` ← `TreeViewResourceKinds`, `treeViewHealthStatuses` ← `TreeViewHealthStatuses`, `healthStatuses` ← `HealthStatuses`, `labels` ← `Labels`, `annotations` ← `Annotations`
- **Returns**: `AkuityOrganizationV1ListKubernetesResourcesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesResourcesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourcesRequest.cs` |
| `AkuityOrganizationV1HealthStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1HealthStatus.cs` |
| `AkuityOrganizationV1ListKubernetesResourcesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesResourcesResponse.cs` |
| `OrganizationServiceListKubernetesResourcesError` | `src/Akuity/Errors/OrganizationServiceListKubernetesResourcesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesResources1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesResources1(OrganizationServiceListKubernetesResources1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `namespaces` ← `Namespaces`, `kind` ← `Kind`, `group` ← `Group`, `limit` ← `Limit`, `offset` ← `Offset`, `ownerId` ← `OwnerId`, `nameContains` ← `NameContains`, `orderBy` ← `OrderBy`, `version` ← `Version`, `where` ← `Where`, `hasDeletionTimestamp` ← `HasDeletionTimestamp`, `treeView` ← `TreeView`, `name` ← `Name`, `treeViewNameContains` ← `TreeViewNameContains`, `treeViewResourceKinds` ← `TreeViewResourceKinds`, `treeViewHealthStatuses` ← `TreeViewHealthStatuses`, `healthStatuses` ← `HealthStatuses`, `labels` ← `Labels`, `annotations` ← `Annotations`
- **Returns**: `AkuityOrganizationV1ListKubernetesResourcesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesResources1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesResources1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResources1Request.cs` |
| `AkuityOrganizationV1HealthStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1HealthStatus.cs` |
| `AkuityOrganizationV1ListKubernetesResourcesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesResourcesResponse.cs` |
| `OrganizationServiceListKubernetesResources1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesResources1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesResourcesToCsv

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesResourcesToCsv(OrganizationServiceListKubernetesResourcesToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `namespaces` ← `Namespaces`, `kind` ← `Kind`, `group` ← `Group`, `limit` ← `Limit`, `offset` ← `Offset`, `ownerId` ← `OwnerId`, `nameContains` ← `NameContains`, `orderBy` ← `OrderBy`, `version` ← `Version`, `where` ← `Where`, `hasDeletionTimestamp` ← `HasDeletionTimestamp`, `treeView` ← `TreeView`, `name` ← `Name`, `treeViewNameContains` ← `TreeViewNameContains`, `treeViewResourceKinds` ← `TreeViewResourceKinds`, `treeViewHealthStatuses` ← `TreeViewHealthStatuses`, `healthStatuses` ← `HealthStatuses`, `labels` ← `Labels`, `annotations` ← `Annotations`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceListKubernetesResourcesToCsvError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesResourcesToCsvRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourcesToCsvRequest.cs` |
| `AkuityOrganizationV1HealthStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1HealthStatus.cs` |
| `OrganizationServiceListKubernetesResourcesToCsvError` | `src/Akuity/Errors/OrganizationServiceListKubernetesResourcesToCsvError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesResourcesToCsv1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesResourcesToCsv1(OrganizationServiceListKubernetesResourcesToCsv1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `namespaces` ← `Namespaces`, `kind` ← `Kind`, `group` ← `Group`, `limit` ← `Limit`, `offset` ← `Offset`, `ownerId` ← `OwnerId`, `nameContains` ← `NameContains`, `orderBy` ← `OrderBy`, `version` ← `Version`, `where` ← `Where`, `hasDeletionTimestamp` ← `HasDeletionTimestamp`, `treeView` ← `TreeView`, `name` ← `Name`, `treeViewNameContains` ← `TreeViewNameContains`, `treeViewResourceKinds` ← `TreeViewResourceKinds`, `treeViewHealthStatuses` ← `TreeViewHealthStatuses`, `healthStatuses` ← `HealthStatuses`, `labels` ← `Labels`, `annotations` ← `Annotations`
- **Returns**: `string`
- **Error**: `ApiException<OrganizationServiceListKubernetesResourcesToCsv1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesResourcesToCsv1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourcesToCsv1Request.cs` |
| `AkuityOrganizationV1HealthStatus` | `src/Akuity/Models/Enums/AkuityOrganizationV1HealthStatus.cs` |
| `OrganizationServiceListKubernetesResourcesToCsv1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesResourcesToCsv1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesTimelineEvents

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesTimelineEvents(OrganizationServiceListKubernetesTimelineEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `namespaces` ← `Namespaces`, `timelineResourceIds` ← `TimelineResourceIds`, `applicationNames` ← `ApplicationNames`
- **Returns**: `AkuityOrganizationV1ListKubernetesTimelineEventsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesTimelineEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesTimelineEventsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesTimelineEventsRequest.cs` |
| `AkuityOrganizationV1ListKubernetesTimelineEventsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesTimelineEventsResponse.cs` |
| `OrganizationServiceListKubernetesTimelineEventsError` | `src/Akuity/Errors/OrganizationServiceListKubernetesTimelineEventsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesTimelineEvents1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesTimelineEvents1(OrganizationServiceListKubernetesTimelineEvents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `namespaces` ← `Namespaces`, `timelineResourceIds` ← `TimelineResourceIds`, `applicationNames` ← `ApplicationNames`
- **Returns**: `AkuityOrganizationV1ListKubernetesTimelineEventsResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesTimelineEvents1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesTimelineEvents1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesTimelineEvents1Request.cs` |
| `AkuityOrganizationV1ListKubernetesTimelineEventsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesTimelineEventsResponse.cs` |
| `OrganizationServiceListKubernetesTimelineEvents1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesTimelineEvents1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesTimelineResources

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesTimelineResources(OrganizationServiceListKubernetesTimelineResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `namespaces` ← `Namespaces`, `group` ← `Group`, `kind` ← `Kind`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListKubernetesTimelineResourcesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesTimelineResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesTimelineResourcesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesTimelineResourcesRequest.cs` |
| `AkuityOrganizationV1ListKubernetesTimelineResourcesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesTimelineResourcesResponse.cs` |
| `OrganizationServiceListKubernetesTimelineResourcesError` | `src/Akuity/Errors/OrganizationServiceListKubernetesTimelineResourcesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListKubernetesTimelineResources1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListKubernetesTimelineResources1(OrganizationServiceListKubernetesTimelineResources1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `clusterIds` ← `ClusterIds`, `namespaces` ← `Namespaces`, `group` ← `Group`, `kind` ← `Kind`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListKubernetesTimelineResourcesResponse`
- **Error**: `ApiException<OrganizationServiceListKubernetesTimelineResources1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListKubernetesTimelineResources1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesTimelineResources1Request.cs` |
| `AkuityOrganizationV1ListKubernetesTimelineResourcesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListKubernetesTimelineResourcesResponse.cs` |
| `OrganizationServiceListKubernetesTimelineResources1Error` | `src/Akuity/Errors/OrganizationServiceListKubernetesTimelineResources1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListNotificationConfigs

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListNotificationConfigs(OrganizationServiceListNotificationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `deliveryMethods` ← `DeliveryMethods`
- **Returns**: `AkuityOrganizationV1ListNotificationConfigsResponse`
- **Error**: `ApiException<OrganizationServiceListNotificationConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListNotificationConfigsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListNotificationConfigsRequest.cs` |
| `AkuityOrganizationV1DeliveryMethod` | `src/Akuity/Models/Enums/AkuityOrganizationV1DeliveryMethod.cs` |
| `AkuityOrganizationV1ListNotificationConfigsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListNotificationConfigsResponse.cs` |
| `OrganizationServiceListNotificationConfigsError` | `src/Akuity/Errors/OrganizationServiceListNotificationConfigsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListNotificationDeliveryHistory

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListNotificationDeliveryHistory(OrganizationServiceListNotificationDeliveryHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListNotificationDeliveryHistoryResponse`
- **Error**: `ApiException<OrganizationServiceListNotificationDeliveryHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListNotificationDeliveryHistoryRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListNotificationDeliveryHistoryRequest.cs` |
| `AkuityOrganizationV1ListNotificationDeliveryHistoryResponse` | `src/Akuity/Models/AkuityOrganizationV1ListNotificationDeliveryHistoryResponse.cs` |
| `OrganizationServiceListNotificationDeliveryHistoryError` | `src/Akuity/Errors/OrganizationServiceListNotificationDeliveryHistoryError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListOrganizationApiKeys

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListOrganizationApiKeys(OrganizationServiceListOrganizationApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1ListOrganizationApiKeysResponse`
- **Error**: `ApiException<OrganizationServiceListOrganizationApiKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListOrganizationApiKeysRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListOrganizationApiKeysRequest.cs` |
| `AkuityOrganizationV1ListOrganizationApiKeysResponse` | `src/Akuity/Models/AkuityOrganizationV1ListOrganizationApiKeysResponse.cs` |
| `OrganizationServiceListOrganizationApiKeysError` | `src/Akuity/Errors/OrganizationServiceListOrganizationApiKeysError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListOrganizationDomains

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListOrganizationDomains(OrganizationServiceListOrganizationDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `AkuityOrganizationV1ListOrganizationDomainsResponse`
- **Error**: `ApiException<OrganizationServiceListOrganizationDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListOrganizationDomainsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListOrganizationDomainsRequest.cs` |
| `AkuityOrganizationV1ListOrganizationDomainsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListOrganizationDomainsResponse.cs` |
| `OrganizationServiceListOrganizationDomainsError` | `src/Akuity/Errors/OrganizationServiceListOrganizationDomainsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListOrganizationInvitees

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListOrganizationInvitees(OrganizationServiceListOrganizationInviteesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1ListOrganizationInviteesResponse`
- **Error**: `ApiException<OrganizationServiceListOrganizationInviteesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListOrganizationInviteesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListOrganizationInviteesRequest.cs` |
| `AkuityOrganizationV1ListOrganizationInviteesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListOrganizationInviteesResponse.cs` |
| `OrganizationServiceListOrganizationInviteesError` | `src/Akuity/Errors/OrganizationServiceListOrganizationInviteesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListOrganizationMembers

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListOrganizationMembers(OrganizationServiceListOrganizationMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AkuityOrganizationV1ListOrganizationMembersResponse`
- **Error**: `ApiException<OrganizationServiceListOrganizationMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListOrganizationMembersRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListOrganizationMembersRequest.cs` |
| `AkuityOrganizationV1ListOrganizationMembersResponse` | `src/Akuity/Models/AkuityOrganizationV1ListOrganizationMembersResponse.cs` |
| `OrganizationServiceListOrganizationMembersError` | `src/Akuity/Errors/OrganizationServiceListOrganizationMembersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListTeamMembers

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListTeamMembers(OrganizationServiceListTeamMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `TeamName`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListTeamMembersResponse`
- **Error**: `ApiException<OrganizationServiceListTeamMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListTeamMembersRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListTeamMembersRequest.cs` |
| `AkuityOrganizationV1ListTeamMembersResponse` | `src/Akuity/Models/AkuityOrganizationV1ListTeamMembersResponse.cs` |
| `OrganizationServiceListTeamMembersError` | `src/Akuity/Errors/OrganizationServiceListTeamMembersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListTeams

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListTeams(OrganizationServiceListTeamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListTeamsResponse`
- **Error**: `ApiException<OrganizationServiceListTeamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListTeamsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListTeamsRequest.cs` |
| `AkuityOrganizationV1ListTeamsResponse` | `src/Akuity/Models/AkuityOrganizationV1ListTeamsResponse.cs` |
| `OrganizationServiceListTeamsError` | `src/Akuity/Errors/OrganizationServiceListTeamsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListUsersMfaStatus

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListUsersMfaStatus(OrganizationServiceListUsersMfaStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Returns**: `AkuityOrganizationV1ListUsersMfaStatusResponse`
- **Error**: `ApiException<OrganizationServiceListUsersMfaStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListUsersMfaStatusRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListUsersMfaStatusRequest.cs` |
| `AkuityOrganizationV1ListUsersMfaStatusResponse` | `src/Akuity/Models/AkuityOrganizationV1ListUsersMfaStatusResponse.cs` |
| `OrganizationServiceListUsersMfaStatusError` | `src/Akuity/Errors/OrganizationServiceListUsersMfaStatusError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListWorkspaceApiKeys

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListWorkspaceApiKeys(OrganizationServiceListWorkspaceApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `WorkspaceId`
- **Returns**: `AkuityOrganizationV1ListWorkspaceApiKeysResponse`
- **Error**: `ApiException<OrganizationServiceListWorkspaceApiKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListWorkspaceApiKeysRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListWorkspaceApiKeysRequest.cs` |
| `AkuityOrganizationV1ListWorkspaceApiKeysResponse` | `src/Akuity/Models/AkuityOrganizationV1ListWorkspaceApiKeysResponse.cs` |
| `OrganizationServiceListWorkspaceApiKeysError` | `src/Akuity/Errors/OrganizationServiceListWorkspaceApiKeysError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListWorkspaceCustomRoles

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListWorkspaceCustomRoles(OrganizationServiceListWorkspaceCustomRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListWorkspaceCustomRolesResponse`
- **Error**: `ApiException<OrganizationServiceListWorkspaceCustomRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListWorkspaceCustomRolesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListWorkspaceCustomRolesRequest.cs` |
| `AkuityOrganizationV1ListWorkspaceCustomRolesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListWorkspaceCustomRolesResponse.cs` |
| `OrganizationServiceListWorkspaceCustomRolesError` | `src/Akuity/Errors/OrganizationServiceListWorkspaceCustomRolesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListWorkspaceMembers

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListWorkspaceMembers(OrganizationServiceListWorkspaceMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListWorkspaceMembersResponse`
- **Error**: `ApiException<OrganizationServiceListWorkspaceMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListWorkspaceMembersRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListWorkspaceMembersRequest.cs` |
| `AkuityOrganizationV1ListWorkspaceMembersResponse` | `src/Akuity/Models/AkuityOrganizationV1ListWorkspaceMembersResponse.cs` |
| `OrganizationServiceListWorkspaceMembersError` | `src/Akuity/Errors/OrganizationServiceListWorkspaceMembersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceListWorkspaces

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceListWorkspaces(OrganizationServiceListWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `AkuityOrganizationV1ListWorkspacesResponse`
- **Error**: `ApiException<OrganizationServiceListWorkspacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceListWorkspacesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceListWorkspacesRequest.cs` |
| `AkuityOrganizationV1ListWorkspacesResponse` | `src/Akuity/Models/AkuityOrganizationV1ListWorkspacesResponse.cs` |
| `OrganizationServiceListWorkspacesError` | `src/Akuity/Errors/OrganizationServiceListWorkspacesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServicePingNotificationConfig

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServicePingNotificationConfig(OrganizationServicePingNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServicePingNotificationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServicePingNotificationConfigRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServicePingNotificationConfigRequest.cs` |
| `AkuityOrganizationV1PingNotificationConfigRequest` | `src/Akuity/Models/AkuityOrganizationV1PingNotificationConfigRequest.cs` |
| `OrganizationServicePingNotificationConfigError` | `src/Akuity/Errors/OrganizationServicePingNotificationConfigError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceRedeliverNotification

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceRedeliverNotification(OrganizationServiceRedeliverNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConfigId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceRedeliverNotificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceRedeliverNotificationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceRedeliverNotificationRequest.cs` |
| `AkuityOrganizationV1RedeliverNotificationRequest` | `src/Akuity/Models/AkuityOrganizationV1RedeliverNotificationRequest.cs` |
| `OrganizationServiceRedeliverNotificationError` | `src/Akuity/Errors/OrganizationServiceRedeliverNotificationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceRejectOrganization

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceRejectOrganization(OrganizationServiceRejectOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceRejectOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceRejectOrganizationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceRejectOrganizationRequest.cs` |
| `OrganizationServiceRejectOrganizationError` | `src/Akuity/Errors/OrganizationServiceRejectOrganizationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceRemoveOrganizationMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceRemoveOrganizationMember(OrganizationServiceRemoveOrganizationMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `MemberId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceRemoveOrganizationMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceRemoveOrganizationMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceRemoveOrganizationMemberRequest.cs` |
| `OrganizationServiceRemoveOrganizationMemberError` | `src/Akuity/Errors/OrganizationServiceRemoveOrganizationMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceRemoveTeamMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceRemoveTeamMember(OrganizationServiceRemoveTeamMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `TeamName`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceRemoveTeamMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceRemoveTeamMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceRemoveTeamMemberRequest.cs` |
| `OrganizationServiceRemoveTeamMemberError` | `src/Akuity/Errors/OrganizationServiceRemoveTeamMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceRemoveWorkspaceMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceRemoveWorkspaceMember(OrganizationServiceRemoveWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceRemoveWorkspaceMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceRemoveWorkspaceMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceRemoveWorkspaceMemberRequest.cs` |
| `OrganizationServiceRemoveWorkspaceMemberError` | `src/Akuity/Errors/OrganizationServiceRemoveWorkspaceMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceRequestMfaReset

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceRequestMfaReset(OrganizationServiceRequestMfaResetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Email`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceRequestMfaResetError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceRequestMfaResetRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceRequestMfaResetRequest.cs` |
| `AkuityOrganizationV1RequestMfaResetRequest` | `src/Akuity/Models/AkuityOrganizationV1RequestMfaResetRequest.cs` |
| `OrganizationServiceRequestMfaResetError` | `src/Akuity/Errors/OrganizationServiceRequestMfaResetError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceResolveIncidents

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceResolveIncidents(OrganizationServiceResolveIncidentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceResolveIncidentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceResolveIncidentsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceResolveIncidentsRequest.cs` |
| `AkuityOrganizationV1ResolveIncidentsRequest` | `src/Akuity/Models/AkuityOrganizationV1ResolveIncidentsRequest.cs` |
| `OrganizationServiceResolveIncidentsError` | `src/Akuity/Errors/OrganizationServiceResolveIncidentsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceResolveIncidents1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceResolveIncidents1(OrganizationServiceResolveIncidents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceResolveIncidents1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceResolveIncidents1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceResolveIncidents1Request.cs` |
| `AkuityOrganizationV1ResolveIncidentsRequest` | `src/Akuity/Models/AkuityOrganizationV1ResolveIncidentsRequest.cs` |
| `OrganizationServiceResolveIncidents1Error` | `src/Akuity/Errors/OrganizationServiceResolveIncidents1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceResolveKubernetesAssistantConversation

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceResolveKubernetesAssistantConversation(OrganizationServiceResolveKubernetesAssistantConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`, `Body`
- **Returns**: `AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse`
- **Error**: `ApiException<OrganizationServiceResolveKubernetesAssistantConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceResolveKubernetesAssistantConversationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceResolveKubernetesAssistantConversationRequest.cs` |
| `AkuityOrganizationV1ResolveKubernetesAssistantConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1ResolveKubernetesAssistantConversationRequest.cs` |
| `AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse` | `src/Akuity/Models/AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse.cs` |
| `OrganizationServiceResolveKubernetesAssistantConversationError` | `src/Akuity/Errors/OrganizationServiceResolveKubernetesAssistantConversationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceResolveKubernetesAssistantConversation1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceResolveKubernetesAssistantConversation1(OrganizationServiceResolveKubernetesAssistantConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ResourceId`, `Body`
- **Returns**: `AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse`
- **Error**: `ApiException<OrganizationServiceResolveKubernetesAssistantConversation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceResolveKubernetesAssistantConversation1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceResolveKubernetesAssistantConversation1Request.cs` |
| `AkuityOrganizationV1ResolveKubernetesAssistantConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1ResolveKubernetesAssistantConversationRequest.cs` |
| `AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse` | `src/Akuity/Models/AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse.cs` |
| `OrganizationServiceResolveKubernetesAssistantConversation1Error` | `src/Akuity/Errors/OrganizationServiceResolveKubernetesAssistantConversation1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceSetAiToolApprovalStatus

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceSetAiToolApprovalStatus(OrganizationServiceSetAiToolApprovalStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `ToolCallId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceSetAiToolApprovalStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceSetAiToolApprovalStatusRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceSetAiToolApprovalStatusRequest.cs` |
| `AkuityOrganizationV1SetAiToolApprovalStatusRequest` | `src/Akuity/Models/AkuityOrganizationV1SetAiToolApprovalStatusRequest.cs` |
| `OrganizationServiceSetAiToolApprovalStatusError` | `src/Akuity/Errors/OrganizationServiceSetAiToolApprovalStatusError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceSetAiToolApprovalStatus1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceSetAiToolApprovalStatus1(OrganizationServiceSetAiToolApprovalStatus1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `ToolCallId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceSetAiToolApprovalStatus1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceSetAiToolApprovalStatus1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceSetAiToolApprovalStatus1Request.cs` |
| `AkuityOrganizationV1SetAiToolApprovalStatusRequest` | `src/Akuity/Models/AkuityOrganizationV1SetAiToolApprovalStatusRequest.cs` |
| `OrganizationServiceSetAiToolApprovalStatus1Error` | `src/Akuity/Errors/OrganizationServiceSetAiToolApprovalStatus1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceShareAiConversation

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceShareAiConversation(OrganizationServiceShareAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityOrganizationV1ShareAiConversationResponse`
- **Error**: `ApiException<OrganizationServiceShareAiConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceShareAiConversationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceShareAiConversationRequest.cs` |
| `AkuityOrganizationV1ShareAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1ShareAiConversationRequest.cs` |
| `AkuityOrganizationV1ShareAiConversationResponse` | `src/Akuity/Models/AkuityOrganizationV1ShareAiConversationResponse.cs` |
| `OrganizationServiceShareAiConversationError` | `src/Akuity/Errors/OrganizationServiceShareAiConversationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceShareAiConversation1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceShareAiConversation1(OrganizationServiceShareAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityOrganizationV1ShareAiConversationResponse`
- **Error**: `ApiException<OrganizationServiceShareAiConversation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceShareAiConversation1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceShareAiConversation1Request.cs` |
| `AkuityOrganizationV1ShareAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1ShareAiConversationRequest.cs` |
| `AkuityOrganizationV1ShareAiConversationResponse` | `src/Akuity/Models/AkuityOrganizationV1ShareAiConversationResponse.cs` |
| `OrganizationServiceShareAiConversation1Error` | `src/Akuity/Errors/OrganizationServiceShareAiConversation1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceSpotlightSearchKubernetesResources

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceSpotlightSearchKubernetesResources(OrganizationServiceSpotlightSearchKubernetesResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `query` ← `Query`, `limit` ← `Limit`, `offset` ← `Offset`, `aiSearch` ← `AiSearch`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse`
- **Error**: `ApiException<OrganizationServiceSpotlightSearchKubernetesResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceSpotlightSearchKubernetesResourcesRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceSpotlightSearchKubernetesResourcesRequest.cs` |
| `AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse` | `src/Akuity/Models/AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse.cs` |
| `OrganizationServiceSpotlightSearchKubernetesResourcesError` | `src/Akuity/Errors/OrganizationServiceSpotlightSearchKubernetesResourcesError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceSpotlightSearchKubernetesResources1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceSpotlightSearchKubernetesResources1(OrganizationServiceSpotlightSearchKubernetesResources1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`
- **Query params (wire ← C#)**: `instanceId` ← `InstanceId`, `query` ← `Query`, `limit` ← `Limit`, `offset` ← `Offset`, `aiSearch` ← `AiSearch`, `kargoInstanceId` ← `KargoInstanceId`
- **Returns**: `AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse`
- **Error**: `ApiException<OrganizationServiceSpotlightSearchKubernetesResources1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceSpotlightSearchKubernetesResources1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceSpotlightSearchKubernetesResources1Request.cs` |
| `AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse` | `src/Akuity/Models/AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse.cs` |
| `OrganizationServiceSpotlightSearchKubernetesResources1Error` | `src/Akuity/Errors/OrganizationServiceSpotlightSearchKubernetesResources1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceSuspendAiConversation

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceSuspendAiConversation(OrganizationServiceSuspendAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceSuspendAiConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceSuspendAiConversationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceSuspendAiConversationRequest.cs` |
| `AkuityOrganizationV1SuspendAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1SuspendAiConversationRequest.cs` |
| `OrganizationServiceSuspendAiConversationError` | `src/Akuity/Errors/OrganizationServiceSuspendAiConversationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceSuspendAiConversation1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceSuspendAiConversation1(OrganizationServiceSuspendAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceSuspendAiConversation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceSuspendAiConversation1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceSuspendAiConversation1Request.cs` |
| `AkuityOrganizationV1SuspendAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1SuspendAiConversationRequest.cs` |
| `OrganizationServiceSuspendAiConversation1Error` | `src/Akuity/Errors/OrganizationServiceSuspendAiConversation1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUninviteOrganizationMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUninviteOrganizationMember(OrganizationServiceUninviteOrganizationMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUninviteOrganizationMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUninviteOrganizationMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUninviteOrganizationMemberRequest.cs` |
| `AkuityOrganizationV1UninviteOrganizationMemberRequest` | `src/Akuity/Models/AkuityOrganizationV1UninviteOrganizationMemberRequest.cs` |
| `OrganizationServiceUninviteOrganizationMemberError` | `src/Akuity/Errors/OrganizationServiceUninviteOrganizationMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUnshareAiConversation

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUnshareAiConversation(OrganizationServiceUnshareAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUnshareAiConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUnshareAiConversationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUnshareAiConversationRequest.cs` |
| `AkuityOrganizationV1UnshareAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1UnshareAiConversationRequest.cs` |
| `OrganizationServiceUnshareAiConversationError` | `src/Akuity/Errors/OrganizationServiceUnshareAiConversationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUnshareAiConversation1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUnshareAiConversation1(OrganizationServiceUnshareAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUnshareAiConversation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUnshareAiConversation1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUnshareAiConversation1Request.cs` |
| `AkuityOrganizationV1UnshareAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1UnshareAiConversationRequest.cs` |
| `OrganizationServiceUnshareAiConversation1Error` | `src/Akuity/Errors/OrganizationServiceUnshareAiConversation1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateAiConversation

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateAiConversation(OrganizationServiceUpdateAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateAiConversationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateAiConversationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiConversationRequest.cs` |
| `AkuityOrganizationV1UpdateAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateAiConversationRequest.cs` |
| `OrganizationServiceUpdateAiConversationError` | `src/Akuity/Errors/OrganizationServiceUpdateAiConversationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateAiConversation1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateAiConversation1(OrganizationServiceUpdateAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateAiConversation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateAiConversation1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiConversation1Request.cs` |
| `AkuityOrganizationV1UpdateAiConversationRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateAiConversationRequest.cs` |
| `OrganizationServiceUpdateAiConversation1Error` | `src/Akuity/Errors/OrganizationServiceUpdateAiConversation1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateAiConversationFeedback

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateAiConversationFeedback(OrganizationServiceUpdateAiConversationFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateAiConversationFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateAiConversationFeedbackRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiConversationFeedbackRequest.cs` |
| `AkuityOrganizationV1UpdateAiConversationFeedbackRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateAiConversationFeedbackRequest.cs` |
| `OrganizationServiceUpdateAiConversationFeedbackError` | `src/Akuity/Errors/OrganizationServiceUpdateAiConversationFeedbackError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateAiConversationFeedback1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateAiConversationFeedback1(OrganizationServiceUpdateAiConversationFeedback1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateAiConversationFeedback1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateAiConversationFeedback1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiConversationFeedback1Request.cs` |
| `AkuityOrganizationV1UpdateAiConversationFeedbackRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateAiConversationFeedbackRequest.cs` |
| `OrganizationServiceUpdateAiConversationFeedback1Error` | `src/Akuity/Errors/OrganizationServiceUpdateAiConversationFeedback1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateAiMessageFeedback

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateAiMessageFeedback(OrganizationServiceUpdateAiMessageFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateAiMessageFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateAiMessageFeedbackRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiMessageFeedbackRequest.cs` |
| `AkuityOrganizationV1UpdateAiMessageFeedbackRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateAiMessageFeedbackRequest.cs` |
| `OrganizationServiceUpdateAiMessageFeedbackError` | `src/Akuity/Errors/OrganizationServiceUpdateAiMessageFeedbackError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateAiMessageFeedback1

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateAiMessageFeedback1(OrganizationServiceUpdateAiMessageFeedback1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `ConversationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateAiMessageFeedback1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateAiMessageFeedback1Request` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiMessageFeedback1Request.cs` |
| `AkuityOrganizationV1UpdateAiMessageFeedbackRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateAiMessageFeedbackRequest.cs` |
| `OrganizationServiceUpdateAiMessageFeedback1Error` | `src/Akuity/Errors/OrganizationServiceUpdateAiMessageFeedback1Error.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateArgocdInstancesQuota

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateArgocdInstancesQuota(OrganizationServiceUpdateArgocdInstancesQuotaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateArgocdInstancesQuotaError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateArgocdInstancesQuotaRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateArgocdInstancesQuotaRequest.cs` |
| `AkuityOrganizationV1UpdateArgocdInstancesQuotaRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateArgocdInstancesQuotaRequest.cs` |
| `OrganizationServiceUpdateArgocdInstancesQuotaError` | `src/Akuity/Errors/OrganizationServiceUpdateArgocdInstancesQuotaError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateBillingDetails

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateBillingDetails(OrganizationServiceUpdateBillingDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateBillingDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateBillingDetailsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateBillingDetailsRequest.cs` |
| `AkuityOrganizationV1UpdateBillingDetailsRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateBillingDetailsRequest.cs` |
| `OrganizationServiceUpdateBillingDetailsError` | `src/Akuity/Errors/OrganizationServiceUpdateBillingDetailsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateCustomRole(OrganizationServiceUpdateCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityOrganizationV1UpdateCustomRoleResponse`
- **Error**: `ApiException<OrganizationServiceUpdateCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateCustomRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateCustomRoleRequest.cs` |
| `AkuityOrganizationV1UpdateCustomRoleRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateCustomRoleRequest.cs` |
| `AkuityOrganizationV1UpdateCustomRoleResponse` | `src/Akuity/Models/AkuityOrganizationV1UpdateCustomRoleResponse.cs` |
| `OrganizationServiceUpdateCustomRoleError` | `src/Akuity/Errors/OrganizationServiceUpdateCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateKargoInstancesQuota

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateKargoInstancesQuota(OrganizationServiceUpdateKargoInstancesQuotaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateKargoInstancesQuotaError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateKargoInstancesQuotaRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateKargoInstancesQuotaRequest.cs` |
| `AkuityOrganizationV1UpdateKargoInstancesQuotaRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateKargoInstancesQuotaRequest.cs` |
| `OrganizationServiceUpdateKargoInstancesQuotaError` | `src/Akuity/Errors/OrganizationServiceUpdateKargoInstancesQuotaError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateNotificationConfig

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateNotificationConfig(OrganizationServiceUpdateNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityOrganizationV1UpdateNotificationConfigResponse`
- **Error**: `ApiException<OrganizationServiceUpdateNotificationConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateNotificationConfigRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateNotificationConfigRequest.cs` |
| `AkuityOrganizationV1UpdateNotificationConfigRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateNotificationConfigRequest.cs` |
| `AkuityOrganizationV1UpdateNotificationConfigResponse` | `src/Akuity/Models/AkuityOrganizationV1UpdateNotificationConfigResponse.cs` |
| `OrganizationServiceUpdateNotificationConfigError` | `src/Akuity/Errors/OrganizationServiceUpdateNotificationConfigError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateOidcMap

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateOidcMap(OrganizationServiceUpdateOidcMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateOidcMapError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateOidcMapRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateOidcMapRequest.cs` |
| `AkuityOrganizationV1UpdateOidcMapRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateOidcMapRequest.cs` |
| `OrganizationServiceUpdateOidcMapError` | `src/Akuity/Errors/OrganizationServiceUpdateOidcMapError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateOrganization

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateOrganization(OrganizationServiceUpdateOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateOrganizationRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateOrganizationRequest.cs` |
| `AkuityOrganizationV1UpdateOrganizationRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateOrganizationRequest.cs` |
| `OrganizationServiceUpdateOrganizationError` | `src/Akuity/Errors/OrganizationServiceUpdateOrganizationError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateOrganizationMemberRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateOrganizationMemberRole(OrganizationServiceUpdateOrganizationMemberRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `MemberId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateOrganizationMemberRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateOrganizationMemberRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateOrganizationMemberRoleRequest.cs` |
| `AkuityOrganizationV1UpdateOrganizationMemberRoleRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateOrganizationMemberRoleRequest.cs` |
| `OrganizationServiceUpdateOrganizationMemberRoleError` | `src/Akuity/Errors/OrganizationServiceUpdateOrganizationMemberRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateSubscription

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateSubscription(OrganizationServiceUpdateSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateSubscriptionRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateSubscriptionRequest.cs` |
| `AkuityOrganizationV1UpdateSubscriptionRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateSubscriptionRequest.cs` |
| `OrganizationServiceUpdateSubscriptionError` | `src/Akuity/Errors/OrganizationServiceUpdateSubscriptionError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateTeam

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateTeam(OrganizationServiceUpdateTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Name`, `Body`
- **Returns**: `AkuityOrganizationV1UpdateTeamResponse`
- **Error**: `ApiException<OrganizationServiceUpdateTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateTeamRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateTeamRequest.cs` |
| `AkuityOrganizationV1UpdateTeamRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateTeamRequest.cs` |
| `AkuityOrganizationV1UpdateTeamResponse` | `src/Akuity/Models/AkuityOrganizationV1UpdateTeamResponse.cs` |
| `OrganizationServiceUpdateTeamError` | `src/Akuity/Errors/OrganizationServiceUpdateTeamError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateTeamOidcMap

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateTeamOidcMap(OrganizationServiceUpdateTeamOidcMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OrganizationServiceUpdateTeamOidcMapError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateTeamOidcMapRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateTeamOidcMapRequest.cs` |
| `AkuityOrganizationV1UpdateTeamOidcMapRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateTeamOidcMapRequest.cs` |
| `OrganizationServiceUpdateTeamOidcMapError` | `src/Akuity/Errors/OrganizationServiceUpdateTeamOidcMapError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateWorkspace

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateWorkspace(OrganizationServiceUpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Id`, `Body`
- **Returns**: `AkuityOrganizationV1UpdateWorkspaceResponse`
- **Error**: `ApiException<OrganizationServiceUpdateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateWorkspaceRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateWorkspaceRequest.cs` |
| `AkuityOrganizationV1UpdateWorkspaceRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceRequest.cs` |
| `AkuityOrganizationV1UpdateWorkspaceResponse` | `src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceResponse.cs` |
| `OrganizationServiceUpdateWorkspaceError` | `src/Akuity/Errors/OrganizationServiceUpdateWorkspaceError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateWorkspaceCustomRole

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateWorkspaceCustomRole(OrganizationServiceUpdateWorkspaceCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse`
- **Error**: `ApiException<OrganizationServiceUpdateWorkspaceCustomRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateWorkspaceCustomRoleRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateWorkspaceCustomRoleRequest.cs` |
| `AkuityOrganizationV1UpdateWorkspaceCustomRoleRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceCustomRoleRequest.cs` |
| `AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse` | `src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse.cs` |
| `OrganizationServiceUpdateWorkspaceCustomRoleError` | `src/Akuity/Errors/OrganizationServiceUpdateWorkspaceCustomRoleError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateWorkspaceMember

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateWorkspaceMember(OrganizationServiceUpdateWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Id`, `Body`
- **Returns**: `AkuityOrganizationV1UpdateWorkspaceMemberResponse`
- **Error**: `ApiException<OrganizationServiceUpdateWorkspaceMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateWorkspaceMemberRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateWorkspaceMemberRequest.cs` |
| `AkuityOrganizationV1UpdateWorkspaceMemberRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceMemberRequest.cs` |
| `AkuityOrganizationV1UpdateWorkspaceMemberResponse` | `src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceMemberResponse.cs` |
| `OrganizationServiceUpdateWorkspaceMemberError` | `src/Akuity/Errors/OrganizationServiceUpdateWorkspaceMemberError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceUpdateWorkspaceMembers

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceUpdateWorkspaceMembers(OrganizationServiceUpdateWorkspaceMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `WorkspaceId`, `Body`
- **Returns**: `AkuityOrganizationV1UpdateWorkspaceMembersResponse`
- **Error**: `ApiException<OrganizationServiceUpdateWorkspaceMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceUpdateWorkspaceMembersRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateWorkspaceMembersRequest.cs` |
| `AkuityOrganizationV1UpdateWorkspaceMembersRequest` | `src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceMembersRequest.cs` |
| `AkuityOrganizationV1UpdateWorkspaceMembersResponse` | `src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceMembersResponse.cs` |
| `OrganizationServiceUpdateWorkspaceMembersError` | `src/Akuity/Errors/OrganizationServiceUpdateWorkspaceMembersError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |

### OrganizationServiceVerifyOrganizationDomains

- **Auth**: `options.BasicAuth`
- **Signature**: `OrganizationServiceVerifyOrganizationDomains(OrganizationServiceVerifyOrganizationDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OrganizationId`, `Body`
- **Returns**: `AkuityOrganizationV1VerifyOrganizationDomainsResponse`
- **Error**: `ApiException<OrganizationServiceVerifyOrganizationDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGoogleRpcStatus([NotNullWhen(true)] out GoogleRpcStatus? value)` [401, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrganizationServiceVerifyOrganizationDomainsRequest` | `src/Akuity/Requests/OrganizationService/OrganizationServiceVerifyOrganizationDomainsRequest.cs` |
| `AkuityOrganizationV1VerifyOrganizationDomainsRequest` | `src/Akuity/Models/AkuityOrganizationV1VerifyOrganizationDomainsRequest.cs` |
| `AkuityOrganizationV1VerifyOrganizationDomainsResponse` | `src/Akuity/Models/AkuityOrganizationV1VerifyOrganizationDomainsResponse.cs` |
| `OrganizationServiceVerifyOrganizationDomainsError` | `src/Akuity/Errors/OrganizationServiceVerifyOrganizationDomainsError.cs` |
| `GoogleRpcStatus` | `src/Akuity/Models/GoogleRpcStatus.cs` |


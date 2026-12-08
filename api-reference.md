# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AkuityClient](src/Akuity/AkuityClient.cs)

## ApiKeyService

> Source: [ApiKeyService](src/Akuity/Api/ApiKeyService.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ApiKeyServiceDeleteApiKey(ApiKeyServiceDeleteApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeyService.ApiKeyServiceDeleteApiKey(new ApiKeyServiceDeleteApiKeyRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ApiKeyServiceDeleteApiKeyError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApiKeyServiceDeleteApiKeyRequest](src/Akuity/Requests/ApiKeyService/ApiKeyServiceDeleteApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ApiKeyServiceDeleteApiKeyError](src/Akuity/Errors/ApiKeyServiceDeleteApiKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ApiKeyServiceDeleteWorkspaceApiKey(ApiKeyServiceDeleteWorkspaceApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeyService.ApiKeyServiceDeleteWorkspaceApiKey(
        new ApiKeyServiceDeleteWorkspaceApiKeyRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ApiKeyServiceDeleteWorkspaceApiKeyError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApiKeyServiceDeleteWorkspaceApiKeyRequest](src/Akuity/Requests/ApiKeyService/ApiKeyServiceDeleteWorkspaceApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ApiKeyServiceDeleteWorkspaceApiKeyError](src/Akuity/Errors/ApiKeyServiceDeleteWorkspaceApiKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityApikeyV1GetApiKeyResponse&gt; ApiKeyServiceGetApiKey(ApiKeyServiceGetApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeyService.ApiKeyServiceGetApiKey(new ApiKeyServiceGetApiKeyRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityApikeyV1GetApiKeyResponse
}
catch (ApiException<ApiKeyServiceGetApiKeyError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApiKeyServiceGetApiKeyRequest](src/Akuity/Requests/ApiKeyService/ApiKeyServiceGetApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityApikeyV1GetApiKeyResponse](src/Akuity/Models/AkuityApikeyV1GetApiKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ApiKeyServiceGetApiKeyError](src/Akuity/Errors/ApiKeyServiceGetApiKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityApikeyV1GetWorkspaceApiKeyResponse&gt; ApiKeyServiceGetWorkspaceApiKey(ApiKeyServiceGetWorkspaceApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeyService.ApiKeyServiceGetWorkspaceApiKey(new ApiKeyServiceGetWorkspaceApiKeyRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityApikeyV1GetWorkspaceApiKeyResponse
}
catch (ApiException<ApiKeyServiceGetWorkspaceApiKeyError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApiKeyServiceGetWorkspaceApiKeyRequest](src/Akuity/Requests/ApiKeyService/ApiKeyServiceGetWorkspaceApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityApikeyV1GetWorkspaceApiKeyResponse](src/Akuity/Models/AkuityApikeyV1GetWorkspaceApiKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ApiKeyServiceGetWorkspaceApiKeyError](src/Akuity/Errors/ApiKeyServiceGetWorkspaceApiKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityApikeyV1RegenerateApiKeySecretResponse&gt; ApiKeyServiceRegenerateApiKeySecret(ApiKeyServiceRegenerateApiKeySecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeyService.ApiKeyServiceRegenerateApiKeySecret(
        new ApiKeyServiceRegenerateApiKeySecretRequest
        {
            Id = "some example string",
            Body = new AkuityApikeyV1RegenerateApiKeySecretRequest(),
        });
    // TODO: Handle 'response' of type AkuityApikeyV1RegenerateApiKeySecretResponse
}
catch (ApiException<ApiKeyServiceRegenerateApiKeySecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApiKeyServiceRegenerateApiKeySecretRequest](src/Akuity/Requests/ApiKeyService/ApiKeyServiceRegenerateApiKeySecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityApikeyV1RegenerateApiKeySecretResponse](src/Akuity/Models/AkuityApikeyV1RegenerateApiKeySecretResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ApiKeyServiceRegenerateApiKeySecretError](src/Akuity/Errors/ApiKeyServiceRegenerateApiKeySecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse&gt; ApiKeyServiceRegenerateWorkspaceApiKeySecret(ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeyService.ApiKeyServiceRegenerateWorkspaceApiKeySecret(
        new ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityApikeyV1RegenerateWorkspaceApiKeySecretRequest(),
        });
    // TODO: Handle 'response' of type AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse
}
catch (ApiException<ApiKeyServiceRegenerateWorkspaceApiKeySecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest](src/Akuity/Requests/ApiKeyService/ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse](src/Akuity/Models/AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ApiKeyServiceRegenerateWorkspaceApiKeySecretError](src/Akuity/Errors/ApiKeyServiceRegenerateWorkspaceApiKeySecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ArgoCdService

> Source: [ArgoCdService](src/Akuity/Api/ArgoCdService.cs)

<details>
<summary><code>Task&lt;AkuityArgocdV1AddonMarketplaceInstallResponse&gt; ArgoCdServiceAddonMarketplaceInstall(ArgoCdServiceAddonMarketplaceInstallRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceAddonMarketplaceInstall(
        new ArgoCdServiceAddonMarketplaceInstallRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1AddonMarketplaceInstallRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1AddonMarketplaceInstallResponse
}
catch (ApiException<ArgoCdServiceAddonMarketplaceInstallError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceAddonMarketplaceInstallRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceAddonMarketplaceInstallRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1AddonMarketplaceInstallResponse](src/Akuity/Models/AkuityArgocdV1AddonMarketplaceInstallResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceAddonMarketplaceInstallError](src/Akuity/Errors/ArgoCdServiceAddonMarketplaceInstallError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1AddonMarketplaceInstallResponse&gt; ArgoCdServiceAddonMarketplaceInstall1(ArgoCdServiceAddonMarketplaceInstall1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceAddonMarketplaceInstall1(
        new ArgoCdServiceAddonMarketplaceInstall1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1AddonMarketplaceInstallRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1AddonMarketplaceInstallResponse
}
catch (ApiException<ArgoCdServiceAddonMarketplaceInstall1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceAddonMarketplaceInstall1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceAddonMarketplaceInstall1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1AddonMarketplaceInstallResponse](src/Akuity/Models/AkuityArgocdV1AddonMarketplaceInstallResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceAddonMarketplaceInstall1Error](src/Akuity/Errors/ArgoCdServiceAddonMarketplaceInstall1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceApplyInstance(ArgoCdServiceApplyInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceApplyInstance(new ArgoCdServiceApplyInstanceRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
        Body = new AkuityArgocdV1ApplyInstanceRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceApplyInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceApplyInstanceRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceApplyInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceApplyInstanceError](src/Akuity/Errors/ArgoCdServiceApplyInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceApplyInstance1(ArgoCdServiceApplyInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceApplyInstance1(new ArgoCdServiceApplyInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
        Body = new AkuityArgocdV1ApplyInstanceRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceApplyInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceApplyInstance1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceApplyInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceApplyInstance1Error](src/Akuity/Errors/ArgoCdServiceApplyInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ClearAddonStatusSourceHistoryResponse&gt; ArgoCdServiceClearAddonStatusSourceHistory(ArgoCdServiceClearAddonStatusSourceHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceClearAddonStatusSourceHistory(
        new ArgoCdServiceClearAddonStatusSourceHistoryRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1ClearAddonStatusSourceHistoryRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ClearAddonStatusSourceHistoryResponse
}
catch (ApiException<ArgoCdServiceClearAddonStatusSourceHistoryError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceClearAddonStatusSourceHistoryRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceClearAddonStatusSourceHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ClearAddonStatusSourceHistoryResponse](src/Akuity/Models/AkuityArgocdV1ClearAddonStatusSourceHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceClearAddonStatusSourceHistoryError](src/Akuity/Errors/ArgoCdServiceClearAddonStatusSourceHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ClearAddonStatusSourceHistoryResponse&gt; ArgoCdServiceClearAddonStatusSourceHistory1(ArgoCdServiceClearAddonStatusSourceHistory1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceClearAddonStatusSourceHistory1(
        new ArgoCdServiceClearAddonStatusSourceHistory1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1ClearAddonStatusSourceHistoryRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ClearAddonStatusSourceHistoryResponse
}
catch (ApiException<ArgoCdServiceClearAddonStatusSourceHistory1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceClearAddonStatusSourceHistory1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceClearAddonStatusSourceHistory1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ClearAddonStatusSourceHistoryResponse](src/Akuity/Models/AkuityArgocdV1ClearAddonStatusSourceHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceClearAddonStatusSourceHistory1Error](src/Akuity/Errors/ArgoCdServiceClearAddonStatusSourceHistory1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1CreateInstanceResponse&gt; ArgoCdServiceCreateInstance(ArgoCdServiceCreateInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceCreateInstance(new ArgoCdServiceCreateInstanceRequest
    {
        OrganizationId = "some example string",
        Body = new AkuityArgocdV1CreateInstanceRequest(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1CreateInstanceResponse
}
catch (ApiException<ArgoCdServiceCreateInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceCreateInstanceRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1CreateInstanceResponse](src/Akuity/Models/AkuityArgocdV1CreateInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceCreateInstanceError](src/Akuity/Errors/ArgoCdServiceCreateInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1CreateInstanceAddonRepoResponse&gt; ArgoCdServiceCreateInstanceAddonRepo(ArgoCdServiceCreateInstanceAddonRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceCreateInstanceAddonRepo(
        new ArgoCdServiceCreateInstanceAddonRepoRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1CreateInstanceAddonRepoRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1CreateInstanceAddonRepoResponse
}
catch (ApiException<ArgoCdServiceCreateInstanceAddonRepoError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceCreateInstanceAddonRepoRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceAddonRepoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1CreateInstanceAddonRepoResponse](src/Akuity/Models/AkuityArgocdV1CreateInstanceAddonRepoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceCreateInstanceAddonRepoError](src/Akuity/Errors/ArgoCdServiceCreateInstanceAddonRepoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1CreateInstanceAddonRepoResponse&gt; ArgoCdServiceCreateInstanceAddonRepo1(ArgoCdServiceCreateInstanceAddonRepo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceCreateInstanceAddonRepo1(
        new ArgoCdServiceCreateInstanceAddonRepo1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1CreateInstanceAddonRepoRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1CreateInstanceAddonRepoResponse
}
catch (ApiException<ArgoCdServiceCreateInstanceAddonRepo1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceCreateInstanceAddonRepo1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceAddonRepo1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1CreateInstanceAddonRepoResponse](src/Akuity/Models/AkuityArgocdV1CreateInstanceAddonRepoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceCreateInstanceAddonRepo1Error](src/Akuity/Errors/ArgoCdServiceCreateInstanceAddonRepo1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1CreateInstanceClusterResponse&gt; ArgoCdServiceCreateInstanceCluster(ArgoCdServiceCreateInstanceClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceCreateInstanceCluster(
        new ArgoCdServiceCreateInstanceClusterRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1CreateInstanceClusterRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1CreateInstanceClusterResponse
}
catch (ApiException<ArgoCdServiceCreateInstanceClusterError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceCreateInstanceClusterRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1CreateInstanceClusterResponse](src/Akuity/Models/AkuityArgocdV1CreateInstanceClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceCreateInstanceClusterError](src/Akuity/Errors/ArgoCdServiceCreateInstanceClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1CreateInstanceClusterResponse&gt; ArgoCdServiceCreateInstanceCluster1(ArgoCdServiceCreateInstanceCluster1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceCreateInstanceCluster1(
        new ArgoCdServiceCreateInstanceCluster1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1CreateInstanceClusterRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1CreateInstanceClusterResponse
}
catch (ApiException<ArgoCdServiceCreateInstanceCluster1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceCreateInstanceCluster1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceCluster1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1CreateInstanceClusterResponse](src/Akuity/Models/AkuityArgocdV1CreateInstanceClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceCreateInstanceCluster1Error](src/Akuity/Errors/ArgoCdServiceCreateInstanceCluster1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1CreateInstanceRepoResponse&gt; ArgoCdServiceCreateInstanceRepo(ArgoCdServiceCreateInstanceRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceCreateInstanceRepo(new ArgoCdServiceCreateInstanceRepoRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        InstanceId = "some example string",
        Body = new AkuityArgocdV1CreateInstanceRepoRequest(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1CreateInstanceRepoResponse
}
catch (ApiException<ArgoCdServiceCreateInstanceRepoError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceCreateInstanceRepoRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstanceRepoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1CreateInstanceRepoResponse](src/Akuity/Models/AkuityArgocdV1CreateInstanceRepoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceCreateInstanceRepoError](src/Akuity/Errors/ArgoCdServiceCreateInstanceRepoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1CreateInstanceResponse&gt; ArgoCdServiceCreateInstance1(ArgoCdServiceCreateInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceCreateInstance1(new ArgoCdServiceCreateInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Body = new AkuityArgocdV1CreateInstanceRequest(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1CreateInstanceResponse
}
catch (ApiException<ArgoCdServiceCreateInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceCreateInstance1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1CreateInstanceResponse](src/Akuity/Models/AkuityArgocdV1CreateInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceCreateInstance1Error](src/Akuity/Errors/ArgoCdServiceCreateInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceCreateManagedSecret(ArgoCdServiceCreateManagedSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceCreateManagedSecret(
        new ArgoCdServiceCreateManagedSecretRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1CreateManagedSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceCreateManagedSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceCreateManagedSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceCreateManagedSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceCreateManagedSecretError](src/Akuity/Errors/ArgoCdServiceCreateManagedSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteAddonMarketplaceInstall(ArgoCdServiceDeleteAddonMarketplaceInstallRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteAddonMarketplaceInstall(
        new ArgoCdServiceDeleteAddonMarketplaceInstallRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteAddonMarketplaceInstallError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteAddonMarketplaceInstallRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteAddonMarketplaceInstallRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteAddonMarketplaceInstallError](src/Akuity/Errors/ArgoCdServiceDeleteAddonMarketplaceInstallError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteAddonMarketplaceInstall1(ArgoCdServiceDeleteAddonMarketplaceInstall1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteAddonMarketplaceInstall1(
        new ArgoCdServiceDeleteAddonMarketplaceInstall1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteAddonMarketplaceInstall1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteAddonMarketplaceInstall1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteAddonMarketplaceInstall1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteAddonMarketplaceInstall1Error](src/Akuity/Errors/ArgoCdServiceDeleteAddonMarketplaceInstall1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstance(ArgoCdServiceDeleteInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstance(new ArgoCdServiceDeleteInstanceRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceError](src/Akuity/Errors/ArgoCdServiceDeleteInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceAccount(ArgoCdServiceDeleteInstanceAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceAccount(
        new ArgoCdServiceDeleteInstanceAccountRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceAccountError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceAccountRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceAccountError](src/Akuity/Errors/ArgoCdServiceDeleteInstanceAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceAccount1(ArgoCdServiceDeleteInstanceAccount1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceAccount1(
        new ArgoCdServiceDeleteInstanceAccount1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceAccount1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceAccount1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAccount1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceAccount1Error](src/Akuity/Errors/ArgoCdServiceDeleteInstanceAccount1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceAddon(ArgoCdServiceDeleteInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceAddon(
        new ArgoCdServiceDeleteInstanceAddonRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceAddonError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceAddonRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceAddonError](src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddonError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceAddonRepo(ArgoCdServiceDeleteInstanceAddonRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceAddonRepo(
        new ArgoCdServiceDeleteInstanceAddonRepoRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceAddonRepoError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceAddonRepoRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddonRepoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceAddonRepoError](src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddonRepoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceAddonRepo1(ArgoCdServiceDeleteInstanceAddonRepo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceAddonRepo1(
        new ArgoCdServiceDeleteInstanceAddonRepo1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceAddonRepo1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceAddonRepo1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddonRepo1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceAddonRepo1Error](src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddonRepo1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceAddon1(ArgoCdServiceDeleteInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceAddon1(
        new ArgoCdServiceDeleteInstanceAddon1Request
        {
            OrganizationId = "some example string",
            InstanceName = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceAddon1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceAddon1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddon1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceAddon1Error](src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddon1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceAddon2(ArgoCdServiceDeleteInstanceAddon2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceAddon2(
        new ArgoCdServiceDeleteInstanceAddon2Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceAddon2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceAddon2Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceAddon2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceAddon2Error](src/Akuity/Errors/ArgoCdServiceDeleteInstanceAddon2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceCluster(ArgoCdServiceDeleteInstanceClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceCluster(
        new ArgoCdServiceDeleteInstanceClusterRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceClusterError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceClusterRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceClusterError](src/Akuity/Errors/ArgoCdServiceDeleteInstanceClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstanceCluster1(ArgoCdServiceDeleteInstanceCluster1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstanceCluster1(
        new ArgoCdServiceDeleteInstanceCluster1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstanceCluster1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstanceCluster1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstanceCluster1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstanceCluster1Error](src/Akuity/Errors/ArgoCdServiceDeleteInstanceCluster1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteInstance1(ArgoCdServiceDeleteInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteInstance1(new ArgoCdServiceDeleteInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteInstance1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteInstance1Error](src/Akuity/Errors/ArgoCdServiceDeleteInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceDeleteManagedSecret(ArgoCdServiceDeleteManagedSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceDeleteManagedSecret(
        new ArgoCdServiceDeleteManagedSecretRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceDeleteManagedSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceDeleteManagedSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceDeleteManagedSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceDeleteManagedSecretError](src/Akuity/Errors/ArgoCdServiceDeleteManagedSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ExportInstanceResponse&gt; ArgoCdServiceExportInstance(ArgoCdServiceExportInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceExportInstance(new ArgoCdServiceExportInstanceRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1ExportInstanceResponse
}
catch (ApiException<ArgoCdServiceExportInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceExportInstanceRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceExportInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ExportInstanceResponse](src/Akuity/Models/AkuityArgocdV1ExportInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceExportInstanceError](src/Akuity/Errors/ArgoCdServiceExportInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ExportInstanceResponse&gt; ArgoCdServiceExportInstance1(ArgoCdServiceExportInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceExportInstance1(new ArgoCdServiceExportInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1ExportInstanceResponse
}
catch (ApiException<ArgoCdServiceExportInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceExportInstance1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceExportInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ExportInstanceResponse](src/Akuity/Models/AkuityArgocdV1ExportInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceExportInstance1Error](src/Akuity/Errors/ArgoCdServiceExportInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetAiAssistantUsageStatsResponse&gt; ArgoCdServiceGetAiAssistantUsageStats(ArgoCdServiceGetAiAssistantUsageStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetAiAssistantUsageStats(
        new ArgoCdServiceGetAiAssistantUsageStatsRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityArgocdV1GetAiAssistantUsageStatsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetAiAssistantUsageStatsResponse
}
catch (ApiException<ArgoCdServiceGetAiAssistantUsageStatsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetAiAssistantUsageStatsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetAiAssistantUsageStatsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetAiAssistantUsageStatsResponse](src/Akuity/Models/AkuityArgocdV1GetAiAssistantUsageStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetAiAssistantUsageStatsError](src/Akuity/Errors/ArgoCdServiceGetAiAssistantUsageStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetClusterApiServerCaDataResponse&gt; ArgoCdServiceGetClusterApiServerCaData(ArgoCdServiceGetClusterApiServerCaDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetClusterApiServerCaData(
        new ArgoCdServiceGetClusterApiServerCaDataRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityArgocdV1GetClusterApiServerCaDataResponse
}
catch (ApiException<ArgoCdServiceGetClusterApiServerCaDataError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetClusterApiServerCaDataRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetClusterApiServerCaDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetClusterApiServerCaDataResponse](src/Akuity/Models/AkuityArgocdV1GetClusterApiServerCaDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetClusterApiServerCaDataError](src/Akuity/Errors/ArgoCdServiceGetClusterApiServerCaDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetClusterApiServerCaDataResponse&gt; ArgoCdServiceGetClusterApiServerCaData1(ArgoCdServiceGetClusterApiServerCaData1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetClusterApiServerCaData1(
        new ArgoCdServiceGetClusterApiServerCaData1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetClusterApiServerCaDataResponse
}
catch (ApiException<ArgoCdServiceGetClusterApiServerCaData1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetClusterApiServerCaData1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetClusterApiServerCaData1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetClusterApiServerCaDataResponse](src/Akuity/Models/AkuityArgocdV1GetClusterApiServerCaDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetClusterApiServerCaData1Error](src/Akuity/Errors/ArgoCdServiceGetClusterApiServerCaData1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceResponse&gt; ArgoCdServiceGetInstance(ArgoCdServiceGetInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstance(new ArgoCdServiceGetInstanceRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceResponse
}
catch (ApiException<ArgoCdServiceGetInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceError](src/Akuity/Errors/ArgoCdServiceGetInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceAddonResponse&gt; ArgoCdServiceGetInstanceAddon(ArgoCdServiceGetInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceAddon(new ArgoCdServiceGetInstanceAddonRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        InstanceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceAddonResponse
}
catch (ApiException<ArgoCdServiceGetInstanceAddonError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceAddonRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceAddonError](src/Akuity/Errors/ArgoCdServiceGetInstanceAddonError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceAddonRepoResponse&gt; ArgoCdServiceGetInstanceAddonRepo(ArgoCdServiceGetInstanceAddonRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceAddonRepo(
        new ArgoCdServiceGetInstanceAddonRepoRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceAddonRepoResponse
}
catch (ApiException<ArgoCdServiceGetInstanceAddonRepoError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceAddonRepoRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddonRepoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceAddonRepoResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceAddonRepoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceAddonRepoError](src/Akuity/Errors/ArgoCdServiceGetInstanceAddonRepoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceAddonRepoResponse&gt; ArgoCdServiceGetInstanceAddonRepo1(ArgoCdServiceGetInstanceAddonRepo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceAddonRepo1(
        new ArgoCdServiceGetInstanceAddonRepo1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceAddonRepoResponse
}
catch (ApiException<ArgoCdServiceGetInstanceAddonRepo1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceAddonRepo1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddonRepo1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceAddonRepoResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceAddonRepoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceAddonRepo1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceAddonRepo1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceAddonResponse&gt; ArgoCdServiceGetInstanceAddon1(ArgoCdServiceGetInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceAddon1(new ArgoCdServiceGetInstanceAddon1Request
    {
        OrganizationId = "some example string",
        InstanceName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceAddonResponse
}
catch (ApiException<ArgoCdServiceGetInstanceAddon1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceAddon1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddon1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceAddon1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceAddon1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceAddonResponse&gt; ArgoCdServiceGetInstanceAddon2(ArgoCdServiceGetInstanceAddon2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceAddon2(new ArgoCdServiceGetInstanceAddon2Request
    {
        OrganizationId = "some example string",
        InstanceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceAddonResponse
}
catch (ApiException<ArgoCdServiceGetInstanceAddon2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceAddon2Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAddon2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceAddon2Error](src/Akuity/Errors/ArgoCdServiceGetInstanceAddon2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceAppsetSecretResponse&gt; ArgoCdServiceGetInstanceAppsetSecret(ArgoCdServiceGetInstanceAppsetSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceAppsetSecret(
        new ArgoCdServiceGetInstanceAppsetSecretRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceAppsetSecretResponse
}
catch (ApiException<ArgoCdServiceGetInstanceAppsetSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceAppsetSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAppsetSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceAppsetSecretResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceAppsetSecretResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceAppsetSecretError](src/Akuity/Errors/ArgoCdServiceGetInstanceAppsetSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceAppsetSecretResponse&gt; ArgoCdServiceGetInstanceAppsetSecret1(ArgoCdServiceGetInstanceAppsetSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceAppsetSecret1(
        new ArgoCdServiceGetInstanceAppsetSecret1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceAppsetSecretResponse
}
catch (ApiException<ArgoCdServiceGetInstanceAppsetSecret1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceAppsetSecret1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceAppsetSecret1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceAppsetSecretResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceAppsetSecretResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceAppsetSecret1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceAppsetSecret1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceCssResponse&gt; ArgoCdServiceGetInstanceCss(ArgoCdServiceGetInstanceCssRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceCss(new ArgoCdServiceGetInstanceCssRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceCssResponse
}
catch (ApiException<ArgoCdServiceGetInstanceCssError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceCssRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceCssRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceCssResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceCssResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceCssError](src/Akuity/Errors/ArgoCdServiceGetInstanceCssError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceCssResponse&gt; ArgoCdServiceGetInstanceCss1(ArgoCdServiceGetInstanceCss1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceCss1(new ArgoCdServiceGetInstanceCss1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceCssResponse
}
catch (ApiException<ArgoCdServiceGetInstanceCss1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceCss1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceCss1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceCssResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceCssResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceCss1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceCss1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceClusterResponse&gt; ArgoCdServiceGetInstanceCluster(ArgoCdServiceGetInstanceClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceCluster(new ArgoCdServiceGetInstanceClusterRequest
    {
        OrganizationId = "some example string",
        InstanceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceClusterResponse
}
catch (ApiException<ArgoCdServiceGetInstanceClusterError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceClusterRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceClusterResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceClusterError](src/Akuity/Errors/ArgoCdServiceGetInstanceClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceClusterCommandResponse&gt; ArgoCdServiceGetInstanceClusterCommand(ArgoCdServiceGetInstanceClusterCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceClusterCommand(
        new ArgoCdServiceGetInstanceClusterCommandRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceClusterCommandResponse
}
catch (ApiException<ArgoCdServiceGetInstanceClusterCommandError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceClusterCommandRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterCommandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceClusterCommandResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceClusterCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceClusterCommandError](src/Akuity/Errors/ArgoCdServiceGetInstanceClusterCommandError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceClusterCommandResponse&gt; ArgoCdServiceGetInstanceClusterCommand1(ArgoCdServiceGetInstanceClusterCommand1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceClusterCommand1(
        new ArgoCdServiceGetInstanceClusterCommand1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceClusterCommandResponse
}
catch (ApiException<ArgoCdServiceGetInstanceClusterCommand1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceClusterCommand1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterCommand1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceClusterCommandResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceClusterCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceClusterCommand1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceClusterCommand1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceClusterInfoResponse&gt; ArgoCdServiceGetInstanceClusterInfo(ArgoCdServiceGetInstanceClusterInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceClusterInfo(
        new ArgoCdServiceGetInstanceClusterInfoRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceClusterInfoResponse
}
catch (ApiException<ArgoCdServiceGetInstanceClusterInfoError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceClusterInfoRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterInfoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceClusterInfoResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceClusterInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceClusterInfoError](src/Akuity/Errors/ArgoCdServiceGetInstanceClusterInfoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceClusterInfoResponse&gt; ArgoCdServiceGetInstanceClusterInfo1(ArgoCdServiceGetInstanceClusterInfo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceClusterInfo1(
        new ArgoCdServiceGetInstanceClusterInfo1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceClusterInfoResponse
}
catch (ApiException<ArgoCdServiceGetInstanceClusterInfo1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceClusterInfo1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterInfo1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceClusterInfoResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceClusterInfoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceClusterInfo1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceClusterInfo1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; ArgoCdServiceGetInstanceClusterManifests(ArgoCdServiceGetInstanceClusterManifestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceClusterManifests(
        new ArgoCdServiceGetInstanceClusterManifestsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type string
}
catch (ApiException<ArgoCdServiceGetInstanceClusterManifestsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceClusterManifestsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterManifestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceClusterManifestsError](src/Akuity/Errors/ArgoCdServiceGetInstanceClusterManifestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; ArgoCdServiceGetInstanceClusterManifests1(ArgoCdServiceGetInstanceClusterManifests1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceClusterManifests1(
        new ArgoCdServiceGetInstanceClusterManifests1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type string
}
catch (ApiException<ArgoCdServiceGetInstanceClusterManifests1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceClusterManifests1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceClusterManifests1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceClusterManifests1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceClusterManifests1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceClusterResponse&gt; ArgoCdServiceGetInstanceCluster1(ArgoCdServiceGetInstanceCluster1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceCluster1(
        new ArgoCdServiceGetInstanceCluster1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceClusterResponse
}
catch (ApiException<ArgoCdServiceGetInstanceCluster1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceCluster1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceCluster1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceClusterResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceCluster1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceCluster1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceConfigManagementPluginsResponse&gt; ArgoCdServiceGetInstanceConfigManagementPlugins(ArgoCdServiceGetInstanceConfigManagementPluginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceConfigManagementPlugins(
        new ArgoCdServiceGetInstanceConfigManagementPluginsRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceConfigManagementPluginsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceConfigManagementPluginsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceConfigManagementPluginsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceConfigManagementPluginsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceConfigManagementPluginsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceConfigManagementPluginsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceConfigManagementPluginsError](src/Akuity/Errors/ArgoCdServiceGetInstanceConfigManagementPluginsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceConfigManagementPluginsResponse&gt; ArgoCdServiceGetInstanceConfigManagementPlugins1(ArgoCdServiceGetInstanceConfigManagementPlugins1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceConfigManagementPlugins1(
        new ArgoCdServiceGetInstanceConfigManagementPlugins1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceConfigManagementPluginsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceConfigManagementPlugins1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceConfigManagementPlugins1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceConfigManagementPlugins1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceConfigManagementPluginsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceConfigManagementPluginsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceConfigManagementPlugins1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceConfigManagementPlugins1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse&gt; ArgoCdServiceGetInstanceImageUpdaterSettings(ArgoCdServiceGetInstanceImageUpdaterSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceImageUpdaterSettings(
        new ArgoCdServiceGetInstanceImageUpdaterSettingsRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceImageUpdaterSettingsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceImageUpdaterSettingsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceImageUpdaterSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceImageUpdaterSettingsError](src/Akuity/Errors/ArgoCdServiceGetInstanceImageUpdaterSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse&gt; ArgoCdServiceGetInstanceImageUpdaterSettings1(ArgoCdServiceGetInstanceImageUpdaterSettings1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceImageUpdaterSettings1(
        new ArgoCdServiceGetInstanceImageUpdaterSettings1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceImageUpdaterSettings1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceImageUpdaterSettings1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceImageUpdaterSettings1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceImageUpdaterSettings1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceImageUpdaterSettings1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceNotificationCatalogResponse&gt; ArgoCdServiceGetInstanceNotificationCatalog(ArgoCdServiceGetInstanceNotificationCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceNotificationCatalog(
        new ArgoCdServiceGetInstanceNotificationCatalogRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceNotificationCatalogResponse
}
catch (ApiException<ArgoCdServiceGetInstanceNotificationCatalogError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceNotificationCatalogRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationCatalogRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceNotificationCatalogResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationCatalogResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceNotificationCatalogError](src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationCatalogError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceNotificationCatalogResponse&gt; ArgoCdServiceGetInstanceNotificationCatalog1(ArgoCdServiceGetInstanceNotificationCatalog1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceNotificationCatalog1(
        new ArgoCdServiceGetInstanceNotificationCatalog1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceNotificationCatalogResponse
}
catch (ApiException<ArgoCdServiceGetInstanceNotificationCatalog1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceNotificationCatalog1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationCatalog1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceNotificationCatalogResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationCatalogResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceNotificationCatalog1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationCatalog1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceNotificationSettingsResponse&gt; ArgoCdServiceGetInstanceNotificationSettings(ArgoCdServiceGetInstanceNotificationSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceNotificationSettings(
        new ArgoCdServiceGetInstanceNotificationSettingsRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceNotificationSettingsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceNotificationSettingsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceNotificationSettingsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceNotificationSettingsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceNotificationSettingsError](src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceNotificationSettingsResponse&gt; ArgoCdServiceGetInstanceNotificationSettings1(ArgoCdServiceGetInstanceNotificationSettings1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceNotificationSettings1(
        new ArgoCdServiceGetInstanceNotificationSettings1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceNotificationSettingsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceNotificationSettings1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceNotificationSettings1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationSettings1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceNotificationSettingsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceNotificationSettings1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationSettings1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceNotificationSettingsResponse&gt; ArgoCdServiceGetInstanceNotificationSettings2(ArgoCdServiceGetInstanceNotificationSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceNotificationSettings2(
        new ArgoCdServiceGetInstanceNotificationSettings2Request
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceNotificationSettingsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceNotificationSettings2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceNotificationSettings2Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceNotificationSettings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceNotificationSettingsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceNotificationSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceNotificationSettings2Error](src/Akuity/Errors/ArgoCdServiceGetInstanceNotificationSettings2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceResourceCustomizationsResponse&gt; ArgoCdServiceGetInstanceResourceCustomizations(ArgoCdServiceGetInstanceResourceCustomizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceResourceCustomizations(
        new ArgoCdServiceGetInstanceResourceCustomizationsRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceResourceCustomizationsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceResourceCustomizationsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceResourceCustomizationsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceResourceCustomizationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceResourceCustomizationsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceResourceCustomizationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceResourceCustomizationsError](src/Akuity/Errors/ArgoCdServiceGetInstanceResourceCustomizationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceResourceCustomizationsResponse&gt; ArgoCdServiceGetInstanceResourceCustomizations1(ArgoCdServiceGetInstanceResourceCustomizations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstanceResourceCustomizations1(
        new ArgoCdServiceGetInstanceResourceCustomizations1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceResourceCustomizationsResponse
}
catch (ApiException<ArgoCdServiceGetInstanceResourceCustomizations1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstanceResourceCustomizations1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstanceResourceCustomizations1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceResourceCustomizationsResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceResourceCustomizationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstanceResourceCustomizations1Error](src/Akuity/Errors/ArgoCdServiceGetInstanceResourceCustomizations1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceResponse&gt; ArgoCdServiceGetInstance1(ArgoCdServiceGetInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstance1(new ArgoCdServiceGetInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceResponse
}
catch (ApiException<ArgoCdServiceGetInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstance1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstance1Error](src/Akuity/Errors/ArgoCdServiceGetInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetInstanceResponse&gt; ArgoCdServiceGetInstance2(ArgoCdServiceGetInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetInstance2(new ArgoCdServiceGetInstance2Request
    {
        OrganizationId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1GetInstanceResponse
}
catch (ApiException<ArgoCdServiceGetInstance2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetInstance2Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetInstance2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetInstanceResponse](src/Akuity/Models/AkuityArgocdV1GetInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetInstance2Error](src/Akuity/Errors/ArgoCdServiceGetInstance2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetSyncOperationsEventsResponse&gt; ArgoCdServiceGetSyncOperationsEvents(ArgoCdServiceGetSyncOperationsEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetSyncOperationsEvents(
        new ArgoCdServiceGetSyncOperationsEventsRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityArgocdV1GetSyncOperationsEventsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetSyncOperationsEventsResponse
}
catch (ApiException<ArgoCdServiceGetSyncOperationsEventsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetSyncOperationsEventsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetSyncOperationsEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetSyncOperationsEventsResponse](src/Akuity/Models/AkuityArgocdV1GetSyncOperationsEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetSyncOperationsEventsError](src/Akuity/Errors/ArgoCdServiceGetSyncOperationsEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetSyncOperationsEventsResponse&gt; ArgoCdServiceGetSyncOperationsEvents1(ArgoCdServiceGetSyncOperationsEvents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetSyncOperationsEvents1(
        new ArgoCdServiceGetSyncOperationsEvents1Request
        {
            OrganizationId = "some example string",
            Body = new AkuityArgocdV1GetSyncOperationsEventsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetSyncOperationsEventsResponse
}
catch (ApiException<ArgoCdServiceGetSyncOperationsEvents1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetSyncOperationsEvents1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetSyncOperationsEvents1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetSyncOperationsEventsResponse](src/Akuity/Models/AkuityArgocdV1GetSyncOperationsEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetSyncOperationsEvents1Error](src/Akuity/Errors/ArgoCdServiceGetSyncOperationsEvents1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetSyncOperationsStatsResponse&gt; ArgoCdServiceGetSyncOperationsStats(ArgoCdServiceGetSyncOperationsStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetSyncOperationsStats(
        new ArgoCdServiceGetSyncOperationsStatsRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityArgocdV1GetSyncOperationsStatsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetSyncOperationsStatsResponse
}
catch (ApiException<ArgoCdServiceGetSyncOperationsStatsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetSyncOperationsStatsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetSyncOperationsStatsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetSyncOperationsStatsResponse](src/Akuity/Models/AkuityArgocdV1GetSyncOperationsStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetSyncOperationsStatsError](src/Akuity/Errors/ArgoCdServiceGetSyncOperationsStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1GetSyncOperationsStatsResponse&gt; ArgoCdServiceGetSyncOperationsStats1(ArgoCdServiceGetSyncOperationsStats1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceGetSyncOperationsStats1(
        new ArgoCdServiceGetSyncOperationsStats1Request
        {
            OrganizationId = "some example string",
            Body = new AkuityArgocdV1GetSyncOperationsStatsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1GetSyncOperationsStatsResponse
}
catch (ApiException<ArgoCdServiceGetSyncOperationsStats1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceGetSyncOperationsStats1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceGetSyncOperationsStats1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1GetSyncOperationsStatsResponse](src/Akuity/Models/AkuityArgocdV1GetSyncOperationsStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceGetSyncOperationsStats1Error](src/Akuity/Errors/ArgoCdServiceGetSyncOperationsStats1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListAddonMarketplaceInstallsResponse&gt; ArgoCdServiceListAddonMarketplaceInstalls(ArgoCdServiceListAddonMarketplaceInstallsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListAddonMarketplaceInstalls(
        new ArgoCdServiceListAddonMarketplaceInstallsRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1ListAddonMarketplaceInstallsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListAddonMarketplaceInstallsResponse
}
catch (ApiException<ArgoCdServiceListAddonMarketplaceInstallsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListAddonMarketplaceInstallsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListAddonMarketplaceInstallsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListAddonMarketplaceInstallsResponse](src/Akuity/Models/AkuityArgocdV1ListAddonMarketplaceInstallsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListAddonMarketplaceInstallsError](src/Akuity/Errors/ArgoCdServiceListAddonMarketplaceInstallsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListAddonMarketplaceInstallsResponse&gt; ArgoCdServiceListAddonMarketplaceInstalls1(ArgoCdServiceListAddonMarketplaceInstalls1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListAddonMarketplaceInstalls1(
        new ArgoCdServiceListAddonMarketplaceInstalls1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1ListAddonMarketplaceInstallsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListAddonMarketplaceInstallsResponse
}
catch (ApiException<ArgoCdServiceListAddonMarketplaceInstalls1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListAddonMarketplaceInstalls1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListAddonMarketplaceInstalls1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListAddonMarketplaceInstallsResponse](src/Akuity/Models/AkuityArgocdV1ListAddonMarketplaceInstallsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListAddonMarketplaceInstalls1Error](src/Akuity/Errors/ArgoCdServiceListAddonMarketplaceInstalls1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceAccountsResponse&gt; ArgoCdServiceListInstanceAccounts(ArgoCdServiceListInstanceAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceAccounts(
        new ArgoCdServiceListInstanceAccountsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceAccountsResponse
}
catch (ApiException<ArgoCdServiceListInstanceAccountsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceAccountsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceAccountsResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceAccountsError](src/Akuity/Errors/ArgoCdServiceListInstanceAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceAccountsResponse&gt; ArgoCdServiceListInstanceAccounts1(ArgoCdServiceListInstanceAccounts1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceAccounts1(
        new ArgoCdServiceListInstanceAccounts1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceAccountsResponse
}
catch (ApiException<ArgoCdServiceListInstanceAccounts1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceAccounts1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAccounts1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceAccountsResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceAccounts1Error](src/Akuity/Errors/ArgoCdServiceListInstanceAccounts1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceAddonErrorsResponse&gt; ArgoCdServiceListInstanceAddonErrors(ArgoCdServiceListInstanceAddonErrorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceAddonErrors(
        new ArgoCdServiceListInstanceAddonErrorsRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceAddonErrorsResponse
}
catch (ApiException<ArgoCdServiceListInstanceAddonErrorsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceAddonErrorsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonErrorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceAddonErrorsResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceAddonErrorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceAddonErrorsError](src/Akuity/Errors/ArgoCdServiceListInstanceAddonErrorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceAddonErrorsResponse&gt; ArgoCdServiceListInstanceAddonErrors1(ArgoCdServiceListInstanceAddonErrors1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceAddonErrors1(
        new ArgoCdServiceListInstanceAddonErrors1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceAddonErrorsResponse
}
catch (ApiException<ArgoCdServiceListInstanceAddonErrors1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceAddonErrors1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonErrors1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceAddonErrorsResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceAddonErrorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceAddonErrors1Error](src/Akuity/Errors/ArgoCdServiceListInstanceAddonErrors1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceAddonReposResponse&gt; ArgoCdServiceListInstanceAddonRepos(ArgoCdServiceListInstanceAddonReposRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceAddonRepos(
        new ArgoCdServiceListInstanceAddonReposRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceAddonReposResponse
}
catch (ApiException<ArgoCdServiceListInstanceAddonReposError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceAddonReposRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonReposRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceAddonReposResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceAddonReposResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceAddonReposError](src/Akuity/Errors/ArgoCdServiceListInstanceAddonReposError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceAddonReposResponse&gt; ArgoCdServiceListInstanceAddonRepos1(ArgoCdServiceListInstanceAddonRepos1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceAddonRepos1(
        new ArgoCdServiceListInstanceAddonRepos1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceAddonReposResponse
}
catch (ApiException<ArgoCdServiceListInstanceAddonRepos1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceAddonRepos1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonRepos1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceAddonReposResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceAddonReposResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceAddonRepos1Error](src/Akuity/Errors/ArgoCdServiceListInstanceAddonRepos1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceAddonsResponse&gt; ArgoCdServiceListInstanceAddons(ArgoCdServiceListInstanceAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceAddons(new ArgoCdServiceListInstanceAddonsRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        InstanceId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceAddonsResponse
}
catch (ApiException<ArgoCdServiceListInstanceAddonsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceAddonsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddonsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceAddonsResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceAddonsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceAddonsError](src/Akuity/Errors/ArgoCdServiceListInstanceAddonsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceAddonsResponse&gt; ArgoCdServiceListInstanceAddons1(ArgoCdServiceListInstanceAddons1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceAddons1(
        new ArgoCdServiceListInstanceAddons1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceAddonsResponse
}
catch (ApiException<ArgoCdServiceListInstanceAddons1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceAddons1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceAddons1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceAddonsResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceAddonsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceAddons1Error](src/Akuity/Errors/ArgoCdServiceListInstanceAddons1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceClustersResponse&gt; ArgoCdServiceListInstanceClusters(ArgoCdServiceListInstanceClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceClusters(
        new ArgoCdServiceListInstanceClustersRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceClustersResponse
}
catch (ApiException<ArgoCdServiceListInstanceClustersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceClustersRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceClustersResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceClustersError](src/Akuity/Errors/ArgoCdServiceListInstanceClustersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceClustersResponse&gt; ArgoCdServiceListInstanceClusters1(ArgoCdServiceListInstanceClusters1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceClusters1(
        new ArgoCdServiceListInstanceClusters1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceClustersResponse
}
catch (ApiException<ArgoCdServiceListInstanceClusters1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceClusters1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceClusters1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceClustersResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceClusters1Error](src/Akuity/Errors/ArgoCdServiceListInstanceClusters1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceManagedSecretsResponse&gt; ArgoCdServiceListInstanceManagedSecrets(ArgoCdServiceListInstanceManagedSecretsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceManagedSecrets(
        new ArgoCdServiceListInstanceManagedSecretsRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceManagedSecretsResponse
}
catch (ApiException<ArgoCdServiceListInstanceManagedSecretsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceManagedSecretsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceManagedSecretsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceManagedSecretsResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceManagedSecretsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceManagedSecretsError](src/Akuity/Errors/ArgoCdServiceListInstanceManagedSecretsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceReposResponse&gt; ArgoCdServiceListInstanceRepos(ArgoCdServiceListInstanceReposRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceRepos(new ArgoCdServiceListInstanceReposRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        InstanceId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceReposResponse
}
catch (ApiException<ArgoCdServiceListInstanceReposError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstanceReposRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstanceReposRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceReposResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceReposResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceReposError](src/Akuity/Errors/ArgoCdServiceListInstanceReposError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstanceVersionsResponse&gt; ArgoCdServiceListInstanceVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstanceVersions();
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstanceVersionsResponse
}
catch (ApiException<ArgoCdServiceListInstanceVersionsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstanceVersionsResponse](src/Akuity/Models/AkuityArgocdV1ListInstanceVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstanceVersionsError](src/Akuity/Errors/ArgoCdServiceListInstanceVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstancesResponse&gt; ArgoCdServiceListInstances(ArgoCdServiceListInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstances(new ArgoCdServiceListInstancesRequest
    {
        OrganizationId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstancesResponse
}
catch (ApiException<ArgoCdServiceListInstancesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstancesRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstancesResponse](src/Akuity/Models/AkuityArgocdV1ListInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstancesError](src/Akuity/Errors/ArgoCdServiceListInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstancesResponse&gt; ArgoCdServiceListInstances1(ArgoCdServiceListInstances1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstances1(new ArgoCdServiceListInstances1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstancesResponse
}
catch (ApiException<ArgoCdServiceListInstances1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstances1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstances1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstancesResponse](src/Akuity/Models/AkuityArgocdV1ListInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstances1Error](src/Akuity/Errors/ArgoCdServiceListInstances1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1ListInstancesResponse&gt; ArgoCdServiceListInstances2(ArgoCdServiceListInstances2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceListInstances2(new ArgoCdServiceListInstances2Request
    {
        OrganizationId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1ListInstancesResponse
}
catch (ApiException<ArgoCdServiceListInstances2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceListInstances2Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceListInstances2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1ListInstancesResponse](src/Akuity/Models/AkuityArgocdV1ListInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceListInstances2Error](src/Akuity/Errors/ArgoCdServiceListInstances2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1PatchInstanceResponse&gt; ArgoCdServicePatchInstance(ArgoCdServicePatchInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstance(new ArgoCdServicePatchInstanceRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1PatchInstanceResponse
}
catch (ApiException<ArgoCdServicePatchInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1PatchInstanceResponse](src/Akuity/Models/AkuityArgocdV1PatchInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceError](src/Akuity/Errors/ArgoCdServicePatchInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1PatchInstanceAddonResponse&gt; ArgoCdServicePatchInstanceAddon(ArgoCdServicePatchInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceAddon(new ArgoCdServicePatchInstanceAddonRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        InstanceId = "some example string",
        Id = "some example string",
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1PatchInstanceAddonResponse
}
catch (ApiException<ArgoCdServicePatchInstanceAddonError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceAddonRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1PatchInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1PatchInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceAddonError](src/Akuity/Errors/ArgoCdServicePatchInstanceAddonError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1PatchInstanceAddonResponse&gt; ArgoCdServicePatchInstanceAddon1(ArgoCdServicePatchInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceAddon1(
        new ArgoCdServicePatchInstanceAddon1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new Dictionary<string, JsonElement>(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1PatchInstanceAddonResponse
}
catch (ApiException<ArgoCdServicePatchInstanceAddon1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceAddon1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceAddon1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1PatchInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1PatchInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceAddon1Error](src/Akuity/Errors/ArgoCdServicePatchInstanceAddon1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchInstanceAppsetSecret(ArgoCdServicePatchInstanceAppsetSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceAppsetSecret(
        new ArgoCdServicePatchInstanceAppsetSecretRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1PatchInstanceAppsetSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchInstanceAppsetSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceAppsetSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceAppsetSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceAppsetSecretError](src/Akuity/Errors/ArgoCdServicePatchInstanceAppsetSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchInstanceAppsetSecret1(ArgoCdServicePatchInstanceAppsetSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceAppsetSecret1(
        new ArgoCdServicePatchInstanceAppsetSecret1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1PatchInstanceAppsetSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchInstanceAppsetSecret1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceAppsetSecret1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceAppsetSecret1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceAppsetSecret1Error](src/Akuity/Errors/ArgoCdServicePatchInstanceAppsetSecret1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchInstanceImageUpdaterSecret(ArgoCdServicePatchInstanceImageUpdaterSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceImageUpdaterSecret(
        new ArgoCdServicePatchInstanceImageUpdaterSecretRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1PatchInstanceImageUpdaterSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchInstanceImageUpdaterSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceImageUpdaterSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceImageUpdaterSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceImageUpdaterSecretError](src/Akuity/Errors/ArgoCdServicePatchInstanceImageUpdaterSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchInstanceImageUpdaterSecret1(ArgoCdServicePatchInstanceImageUpdaterSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceImageUpdaterSecret1(
        new ArgoCdServicePatchInstanceImageUpdaterSecret1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1PatchInstanceImageUpdaterSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchInstanceImageUpdaterSecret1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceImageUpdaterSecret1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceImageUpdaterSecret1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceImageUpdaterSecret1Error](src/Akuity/Errors/ArgoCdServicePatchInstanceImageUpdaterSecret1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchInstanceNotificationSecret(ArgoCdServicePatchInstanceNotificationSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceNotificationSecret(
        new ArgoCdServicePatchInstanceNotificationSecretRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1PatchInstanceNotificationSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchInstanceNotificationSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceNotificationSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceNotificationSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceNotificationSecretError](src/Akuity/Errors/ArgoCdServicePatchInstanceNotificationSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchInstanceNotificationSecret1(ArgoCdServicePatchInstanceNotificationSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceNotificationSecret1(
        new ArgoCdServicePatchInstanceNotificationSecret1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1PatchInstanceNotificationSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchInstanceNotificationSecret1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceNotificationSecret1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceNotificationSecret1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceNotificationSecret1Error](src/Akuity/Errors/ArgoCdServicePatchInstanceNotificationSecret1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchInstanceSecret(ArgoCdServicePatchInstanceSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceSecret(
        new ArgoCdServicePatchInstanceSecretRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1PatchInstanceSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchInstanceSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceSecretError](src/Akuity/Errors/ArgoCdServicePatchInstanceSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchInstanceSecret1(ArgoCdServicePatchInstanceSecret1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstanceSecret1(
        new ArgoCdServicePatchInstanceSecret1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1PatchInstanceSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchInstanceSecret1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstanceSecret1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstanceSecret1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstanceSecret1Error](src/Akuity/Errors/ArgoCdServicePatchInstanceSecret1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1PatchInstanceResponse&gt; ArgoCdServicePatchInstance1(ArgoCdServicePatchInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstance1(new ArgoCdServicePatchInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1PatchInstanceResponse
}
catch (ApiException<ArgoCdServicePatchInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstance1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1PatchInstanceResponse](src/Akuity/Models/AkuityArgocdV1PatchInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstance1Error](src/Akuity/Errors/ArgoCdServicePatchInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1PatchInstanceResponse&gt; ArgoCdServicePatchInstance2(ArgoCdServicePatchInstance2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchInstance2(new ArgoCdServicePatchInstance2Request
    {
        OrganizationId = "some example string",
        Id = "some example string",
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1PatchInstanceResponse
}
catch (ApiException<ArgoCdServicePatchInstance2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchInstance2Request](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchInstance2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1PatchInstanceResponse](src/Akuity/Models/AkuityArgocdV1PatchInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchInstance2Error](src/Akuity/Errors/ArgoCdServicePatchInstance2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServicePatchManagedSecret(ArgoCdServicePatchManagedSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServicePatchManagedSecret(new ArgoCdServicePatchManagedSecretRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        InstanceId = "some example string",
        Name = "some example string",
        Body = new AkuityArgocdV1PatchManagedSecretRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServicePatchManagedSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServicePatchManagedSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServicePatchManagedSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServicePatchManagedSecretError](src/Akuity/Errors/ArgoCdServicePatchManagedSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RefreshInstanceAddonResponse&gt; ArgoCdServiceRefreshInstanceAddon(ArgoCdServiceRefreshInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRefreshInstanceAddon(
        new ArgoCdServiceRefreshInstanceAddonRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1RefreshInstanceAddonRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RefreshInstanceAddonResponse
}
catch (ApiException<ArgoCdServiceRefreshInstanceAddonError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRefreshInstanceAddonRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRefreshInstanceAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RefreshInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRefreshInstanceAddonError](src/Akuity/Errors/ArgoCdServiceRefreshInstanceAddonError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RefreshInstanceAddonRepoResponse&gt; ArgoCdServiceRefreshInstanceAddonRepo(ArgoCdServiceRefreshInstanceAddonRepoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRefreshInstanceAddonRepo(
        new ArgoCdServiceRefreshInstanceAddonRepoRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1RefreshInstanceAddonRepoRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RefreshInstanceAddonRepoResponse
}
catch (ApiException<ArgoCdServiceRefreshInstanceAddonRepoError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRefreshInstanceAddonRepoRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRefreshInstanceAddonRepoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RefreshInstanceAddonRepoResponse](src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonRepoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRefreshInstanceAddonRepoError](src/Akuity/Errors/ArgoCdServiceRefreshInstanceAddonRepoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RefreshInstanceAddonRepoResponse&gt; ArgoCdServiceRefreshInstanceAddonRepo1(ArgoCdServiceRefreshInstanceAddonRepo1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRefreshInstanceAddonRepo1(
        new ArgoCdServiceRefreshInstanceAddonRepo1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1RefreshInstanceAddonRepoRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RefreshInstanceAddonRepoResponse
}
catch (ApiException<ArgoCdServiceRefreshInstanceAddonRepo1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRefreshInstanceAddonRepo1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRefreshInstanceAddonRepo1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RefreshInstanceAddonRepoResponse](src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonRepoResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRefreshInstanceAddonRepo1Error](src/Akuity/Errors/ArgoCdServiceRefreshInstanceAddonRepo1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RefreshInstanceAddonResponse&gt; ArgoCdServiceRefreshInstanceAddon1(ArgoCdServiceRefreshInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRefreshInstanceAddon1(
        new ArgoCdServiceRefreshInstanceAddon1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1RefreshInstanceAddonRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RefreshInstanceAddonResponse
}
catch (ApiException<ArgoCdServiceRefreshInstanceAddon1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRefreshInstanceAddon1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRefreshInstanceAddon1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RefreshInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1RefreshInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRefreshInstanceAddon1Error](src/Akuity/Errors/ArgoCdServiceRefreshInstanceAddon1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RegenerateInstanceAccountPasswordResponse&gt; ArgoCdServiceRegenerateInstanceAccountPassword(ArgoCdServiceRegenerateInstanceAccountPasswordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRegenerateInstanceAccountPassword(
        new ArgoCdServiceRegenerateInstanceAccountPasswordRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
            Body = new AkuityArgocdV1RegenerateInstanceAccountPasswordRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RegenerateInstanceAccountPasswordResponse
}
catch (ApiException<ArgoCdServiceRegenerateInstanceAccountPasswordError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRegenerateInstanceAccountPasswordRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRegenerateInstanceAccountPasswordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RegenerateInstanceAccountPasswordResponse](src/Akuity/Models/AkuityArgocdV1RegenerateInstanceAccountPasswordResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRegenerateInstanceAccountPasswordError](src/Akuity/Errors/ArgoCdServiceRegenerateInstanceAccountPasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RegenerateInstanceAccountPasswordResponse&gt; ArgoCdServiceRegenerateInstanceAccountPassword1(ArgoCdServiceRegenerateInstanceAccountPassword1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRegenerateInstanceAccountPassword1(
        new ArgoCdServiceRegenerateInstanceAccountPassword1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
            Body = new AkuityArgocdV1RegenerateInstanceAccountPasswordRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RegenerateInstanceAccountPasswordResponse
}
catch (ApiException<ArgoCdServiceRegenerateInstanceAccountPassword1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRegenerateInstanceAccountPassword1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRegenerateInstanceAccountPassword1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RegenerateInstanceAccountPasswordResponse](src/Akuity/Models/AkuityArgocdV1RegenerateInstanceAccountPasswordResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRegenerateInstanceAccountPassword1Error](src/Akuity/Errors/ArgoCdServiceRegenerateInstanceAccountPassword1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RegenerateManifestsResponse&gt; ArgoCdServiceRegenerateManifests(ArgoCdServiceRegenerateManifestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRegenerateManifests(
        new ArgoCdServiceRegenerateManifestsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1RegenerateManifestsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RegenerateManifestsResponse
}
catch (ApiException<ArgoCdServiceRegenerateManifestsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRegenerateManifestsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRegenerateManifestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RegenerateManifestsResponse](src/Akuity/Models/AkuityArgocdV1RegenerateManifestsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRegenerateManifestsError](src/Akuity/Errors/ArgoCdServiceRegenerateManifestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RegenerateManifestsResponse&gt; ArgoCdServiceRegenerateManifests1(ArgoCdServiceRegenerateManifests1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRegenerateManifests1(
        new ArgoCdServiceRegenerateManifests1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1RegenerateManifestsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RegenerateManifestsResponse
}
catch (ApiException<ArgoCdServiceRegenerateManifests1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRegenerateManifests1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRegenerateManifests1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RegenerateManifestsResponse](src/Akuity/Models/AkuityArgocdV1RegenerateManifestsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRegenerateManifests1Error](src/Akuity/Errors/ArgoCdServiceRegenerateManifests1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RotateInstanceClusterCredentialsResponse&gt; ArgoCdServiceRotateInstanceClusterCredentials(ArgoCdServiceRotateInstanceClusterCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRotateInstanceClusterCredentials(
        new ArgoCdServiceRotateInstanceClusterCredentialsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1RotateInstanceClusterCredentialsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RotateInstanceClusterCredentialsResponse
}
catch (ApiException<ArgoCdServiceRotateInstanceClusterCredentialsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRotateInstanceClusterCredentialsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRotateInstanceClusterCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RotateInstanceClusterCredentialsResponse](src/Akuity/Models/AkuityArgocdV1RotateInstanceClusterCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRotateInstanceClusterCredentialsError](src/Akuity/Errors/ArgoCdServiceRotateInstanceClusterCredentialsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1RotateInstanceClusterCredentialsResponse&gt; ArgoCdServiceRotateInstanceClusterCredentials1(ArgoCdServiceRotateInstanceClusterCredentials1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceRotateInstanceClusterCredentials1(
        new ArgoCdServiceRotateInstanceClusterCredentials1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1RotateInstanceClusterCredentialsRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1RotateInstanceClusterCredentialsResponse
}
catch (ApiException<ArgoCdServiceRotateInstanceClusterCredentials1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceRotateInstanceClusterCredentials1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceRotateInstanceClusterCredentials1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1RotateInstanceClusterCredentialsResponse](src/Akuity/Models/AkuityArgocdV1RotateInstanceClusterCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceRotateInstanceClusterCredentials1Error](src/Akuity/Errors/ArgoCdServiceRotateInstanceClusterCredentials1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceSetClusterMaintenanceMode(ArgoCdServiceSetClusterMaintenanceModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceSetClusterMaintenanceMode(
        new ArgoCdServiceSetClusterMaintenanceModeRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1SetClusterMaintenanceModeRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceSetClusterMaintenanceModeError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceSetClusterMaintenanceModeRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceSetClusterMaintenanceModeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceSetClusterMaintenanceModeError](src/Akuity/Errors/ArgoCdServiceSetClusterMaintenanceModeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceSetClusterMaintenanceMode1(ArgoCdServiceSetClusterMaintenanceMode1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceSetClusterMaintenanceMode1(
        new ArgoCdServiceSetClusterMaintenanceMode1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1SetClusterMaintenanceModeRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceSetClusterMaintenanceMode1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceSetClusterMaintenanceMode1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceSetClusterMaintenanceMode1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceSetClusterMaintenanceMode1Error](src/Akuity/Errors/ArgoCdServiceSetClusterMaintenanceMode1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateAddonMarketplaceInstallResponse&gt; ArgoCdServiceUpdateAddonMarketplaceInstall(ArgoCdServiceUpdateAddonMarketplaceInstallRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateAddonMarketplaceInstall(
        new ArgoCdServiceUpdateAddonMarketplaceInstallRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateAddonMarketplaceInstallRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateAddonMarketplaceInstallResponse
}
catch (ApiException<ArgoCdServiceUpdateAddonMarketplaceInstallError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateAddonMarketplaceInstallRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateAddonMarketplaceInstallRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateAddonMarketplaceInstallResponse](src/Akuity/Models/AkuityArgocdV1UpdateAddonMarketplaceInstallResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateAddonMarketplaceInstallError](src/Akuity/Errors/ArgoCdServiceUpdateAddonMarketplaceInstallError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateAddonMarketplaceInstallResponse&gt; ArgoCdServiceUpdateAddonMarketplaceInstall1(ArgoCdServiceUpdateAddonMarketplaceInstall1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateAddonMarketplaceInstall1(
        new ArgoCdServiceUpdateAddonMarketplaceInstall1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateAddonMarketplaceInstallRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateAddonMarketplaceInstallResponse
}
catch (ApiException<ArgoCdServiceUpdateAddonMarketplaceInstall1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateAddonMarketplaceInstall1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateAddonMarketplaceInstall1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateAddonMarketplaceInstallResponse](src/Akuity/Models/AkuityArgocdV1UpdateAddonMarketplaceInstallResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateAddonMarketplaceInstall1Error](src/Akuity/Errors/ArgoCdServiceUpdateAddonMarketplaceInstall1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceResponse&gt; ArgoCdServiceUpdateInstance(ArgoCdServiceUpdateInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstance(new ArgoCdServiceUpdateInstanceRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
        Body = new AkuityArgocdV1UpdateInstanceRequest(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceAccountPassword(ArgoCdServiceUpdateInstanceAccountPasswordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceAccountPassword(
        new ArgoCdServiceUpdateInstanceAccountPasswordRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceAccountPasswordRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceAccountPasswordError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceAccountPasswordRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceAccountPasswordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceAccountPasswordError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceAccountPasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceAccountPassword1(ArgoCdServiceUpdateInstanceAccountPassword1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceAccountPassword1(
        new ArgoCdServiceUpdateInstanceAccountPassword1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceAccountPasswordRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceAccountPassword1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceAccountPassword1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceAccountPassword1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceAccountPassword1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceAccountPassword1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceAddonResponse&gt; ArgoCdServiceUpdateInstanceAddon(ArgoCdServiceUpdateInstanceAddonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceAddon(
        new ArgoCdServiceUpdateInstanceAddonRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceAddonRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceAddonResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceAddonError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceAddonRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceAddonRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceAddonError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceAddonError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceAddonResponse&gt; ArgoCdServiceUpdateInstanceAddon1(ArgoCdServiceUpdateInstanceAddon1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceAddon1(
        new ArgoCdServiceUpdateInstanceAddon1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceAddonRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceAddonResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceAddon1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceAddon1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceAddon1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceAddonResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceAddonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceAddon1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceAddon1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceCssResponse&gt; ArgoCdServiceUpdateInstanceCss(ArgoCdServiceUpdateInstanceCssRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceCss(new ArgoCdServiceUpdateInstanceCssRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
        Body = new AkuityArgocdV1UpdateInstanceCssRequest(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceCssResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceCssError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceCssRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceCssRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceCssResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceCssResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceCssError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceCssError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceCssResponse&gt; ArgoCdServiceUpdateInstanceCss1(ArgoCdServiceUpdateInstanceCss1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceCss1(new ArgoCdServiceUpdateInstanceCss1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
        Body = new AkuityArgocdV1UpdateInstanceCssRequest(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceCssResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceCss1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceCss1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceCss1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceCssResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceCssResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceCss1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceCss1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceClusterResponse&gt; ArgoCdServiceUpdateInstanceCluster(ArgoCdServiceUpdateInstanceClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceCluster(
        new ArgoCdServiceUpdateInstanceClusterRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceClusterRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceClusterResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceClusterError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceClusterRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceClusterResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceClusterError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceClusterSupportAccess(ArgoCdServiceUpdateInstanceClusterSupportAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceClusterSupportAccess(
        new ArgoCdServiceUpdateInstanceClusterSupportAccessRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceClusterSupportAccessRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceClusterSupportAccessError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceClusterSupportAccessRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClusterSupportAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceClusterSupportAccessError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceClusterSupportAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceClusterSupportAccess1(ArgoCdServiceUpdateInstanceClusterSupportAccess1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceClusterSupportAccess1(
        new ArgoCdServiceUpdateInstanceClusterSupportAccess1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceClusterSupportAccessRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceClusterSupportAccess1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceClusterSupportAccess1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClusterSupportAccess1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceClusterSupportAccess1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceClusterSupportAccess1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceClusterResponse&gt; ArgoCdServiceUpdateInstanceCluster1(ArgoCdServiceUpdateInstanceCluster1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceCluster1(
        new ArgoCdServiceUpdateInstanceCluster1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceClusterRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceClusterResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceCluster1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceCluster1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceCluster1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceClusterResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceClusterResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceCluster1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceCluster1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceClustersResponse&gt; ArgoCdServiceUpdateInstanceClusters(ArgoCdServiceUpdateInstanceClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceClusters(
        new ArgoCdServiceUpdateInstanceClustersRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceClustersRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceClustersResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceClustersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceClustersRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceClustersResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceClustersError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceClustersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceClustersAgentVersion(ArgoCdServiceUpdateInstanceClustersAgentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceClustersAgentVersion(
        new ArgoCdServiceUpdateInstanceClustersAgentVersionRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceClustersAgentVersionRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceClustersAgentVersionError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceClustersAgentVersionRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClustersAgentVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceClustersAgentVersionError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceClustersAgentVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceClustersAgentVersion1(ArgoCdServiceUpdateInstanceClustersAgentVersion1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceClustersAgentVersion1(
        new ArgoCdServiceUpdateInstanceClustersAgentVersion1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceClustersAgentVersionRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceClustersAgentVersion1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceClustersAgentVersion1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClustersAgentVersion1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceClustersAgentVersion1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceClustersAgentVersion1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceClustersResponse&gt; ArgoCdServiceUpdateInstanceClusters1(ArgoCdServiceUpdateInstanceClusters1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceClusters1(
        new ArgoCdServiceUpdateInstanceClusters1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceClustersRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceClustersResponse
}
catch (ApiException<ArgoCdServiceUpdateInstanceClusters1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceClusters1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceClusters1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceClustersResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceClusters1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceClusters1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceConfigManagementPlugins(ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceConfigManagementPlugins(
        new ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceConfigManagementPluginsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceConfigManagementPluginsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceConfigManagementPluginsError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceConfigManagementPluginsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceConfigManagementPlugins1(ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceConfigManagementPlugins1(
        new ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceConfigManagementPluginsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceConfigManagementPlugins1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceConfigManagementPlugins1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceConfigManagementPlugins1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceImageUpdaterConfig(ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceImageUpdaterConfig(
        new ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceImageUpdaterConfigRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceImageUpdaterConfigError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceImageUpdaterConfigError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceImageUpdaterConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceImageUpdaterConfig1(ArgoCdServiceUpdateInstanceImageUpdaterConfig1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceImageUpdaterConfig1(
        new ArgoCdServiceUpdateInstanceImageUpdaterConfig1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceImageUpdaterConfigRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceImageUpdaterConfig1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceImageUpdaterConfig1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceImageUpdaterConfig1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceImageUpdaterConfig1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceImageUpdaterConfig1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceImageUpdaterSshConfig(ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceImageUpdaterSshConfig(
        new ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceImageUpdaterSshConfigRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceImageUpdaterSshConfigError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceImageUpdaterSshConfigError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceImageUpdaterSshConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1(ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1(
        new ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceImageUpdaterSshConfigRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceNotificationConfig(ArgoCdServiceUpdateInstanceNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceNotificationConfig(
        new ArgoCdServiceUpdateInstanceNotificationConfigRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceNotificationConfigRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceNotificationConfigError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceNotificationConfigRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceNotificationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceNotificationConfigError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceNotificationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceNotificationConfig1(ArgoCdServiceUpdateInstanceNotificationConfig1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceNotificationConfig1(
        new ArgoCdServiceUpdateInstanceNotificationConfig1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceNotificationConfigRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceNotificationConfig1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceNotificationConfig1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceNotificationConfig1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceNotificationConfig1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceNotificationConfig1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceResourceCustomizations(ArgoCdServiceUpdateInstanceResourceCustomizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceResourceCustomizations(
        new ArgoCdServiceUpdateInstanceResourceCustomizationsRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceResourceCustomizationsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceResourceCustomizationsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceResourceCustomizationsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceResourceCustomizationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceResourceCustomizationsError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceResourceCustomizationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceResourceCustomizations1(ArgoCdServiceUpdateInstanceResourceCustomizations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceResourceCustomizations1(
        new ArgoCdServiceUpdateInstanceResourceCustomizations1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceResourceCustomizationsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceResourceCustomizations1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceResourceCustomizations1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceResourceCustomizations1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceResourceCustomizations1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceResourceCustomizations1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceWorkspace(ArgoCdServiceUpdateInstanceWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceWorkspace(
        new ArgoCdServiceUpdateInstanceWorkspaceRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceWorkspaceRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceWorkspaceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceWorkspaceRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceWorkspaceError](src/Akuity/Errors/ArgoCdServiceUpdateInstanceWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateInstanceWorkspace1(ArgoCdServiceUpdateInstanceWorkspace1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstanceWorkspace1(
        new ArgoCdServiceUpdateInstanceWorkspace1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityArgocdV1UpdateInstanceWorkspaceRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateInstanceWorkspace1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstanceWorkspace1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstanceWorkspace1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstanceWorkspace1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstanceWorkspace1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpdateInstanceResponse&gt; ArgoCdServiceUpdateInstance1(ArgoCdServiceUpdateInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateInstance1(new ArgoCdServiceUpdateInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
        Body = new AkuityArgocdV1UpdateInstanceRequest(),
    });
    // TODO: Handle 'response' of type AkuityArgocdV1UpdateInstanceResponse
}
catch (ApiException<ArgoCdServiceUpdateInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateInstance1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpdateInstanceResponse](src/Akuity/Models/AkuityArgocdV1UpdateInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateInstance1Error](src/Akuity/Errors/ArgoCdServiceUpdateInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ArgoCdServiceUpdateManagedSecret(ArgoCdServiceUpdateManagedSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpdateManagedSecret(
        new ArgoCdServiceUpdateManagedSecretRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
            Body = new AkuityArgocdV1UpdateManagedSecretRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ArgoCdServiceUpdateManagedSecretError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpdateManagedSecretRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpdateManagedSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpdateManagedSecretError](src/Akuity/Errors/ArgoCdServiceUpdateManagedSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpsertInstanceAccountResponse&gt; ArgoCdServiceUpsertInstanceAccount(ArgoCdServiceUpsertInstanceAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpsertInstanceAccount(
        new ArgoCdServiceUpsertInstanceAccountRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
            Body = new AkuityArgocdV1UpsertInstanceAccountRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpsertInstanceAccountResponse
}
catch (ApiException<ArgoCdServiceUpsertInstanceAccountError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpsertInstanceAccountRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpsertInstanceAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpsertInstanceAccountResponse](src/Akuity/Models/AkuityArgocdV1UpsertInstanceAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpsertInstanceAccountError](src/Akuity/Errors/ArgoCdServiceUpsertInstanceAccountError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1UpsertInstanceAccountResponse&gt; ArgoCdServiceUpsertInstanceAccount1(ArgoCdServiceUpsertInstanceAccount1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceUpsertInstanceAccount1(
        new ArgoCdServiceUpsertInstanceAccount1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Name = "some example string",
            Body = new AkuityArgocdV1UpsertInstanceAccountRequest(),
        });
    // TODO: Handle 'response' of type AkuityArgocdV1UpsertInstanceAccountResponse
}
catch (ApiException<ArgoCdServiceUpsertInstanceAccount1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceUpsertInstanceAccount1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceUpsertInstanceAccount1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1UpsertInstanceAccountResponse](src/Akuity/Models/AkuityArgocdV1UpsertInstanceAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceUpsertInstanceAccount1Error](src/Akuity/Errors/ArgoCdServiceUpsertInstanceAccount1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchAddonMarketplaceInstallsResponse&gt; ArgoCdServiceWatchAddonMarketplaceInstalls(ArgoCdServiceWatchAddonMarketplaceInstallsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchAddonMarketplaceInstalls(
        new ArgoCdServiceWatchAddonMarketplaceInstallsRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchAddonMarketplaceInstallsResponse
}
catch (ApiException<ArgoCdServiceWatchAddonMarketplaceInstallsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchAddonMarketplaceInstallsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchAddonMarketplaceInstallsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchAddonMarketplaceInstallsResponse](src/Akuity/Models/AkuityArgocdV1WatchAddonMarketplaceInstallsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchAddonMarketplaceInstallsError](src/Akuity/Errors/ArgoCdServiceWatchAddonMarketplaceInstallsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchAddonMarketplaceInstallsResponse&gt; ArgoCdServiceWatchAddonMarketplaceInstalls1(ArgoCdServiceWatchAddonMarketplaceInstalls1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchAddonMarketplaceInstalls1(
        new ArgoCdServiceWatchAddonMarketplaceInstalls1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchAddonMarketplaceInstallsResponse
}
catch (ApiException<ArgoCdServiceWatchAddonMarketplaceInstalls1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchAddonMarketplaceInstalls1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchAddonMarketplaceInstalls1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchAddonMarketplaceInstallsResponse](src/Akuity/Models/AkuityArgocdV1WatchAddonMarketplaceInstallsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchAddonMarketplaceInstalls1Error](src/Akuity/Errors/ArgoCdServiceWatchAddonMarketplaceInstalls1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchInstanceAddonReposResponse&gt; ArgoCdServiceWatchInstanceAddonRepos(ArgoCdServiceWatchInstanceAddonReposRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchInstanceAddonRepos(
        new ArgoCdServiceWatchInstanceAddonReposRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchInstanceAddonReposResponse
}
catch (ApiException<ArgoCdServiceWatchInstanceAddonReposError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchInstanceAddonReposRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceAddonReposRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchInstanceAddonReposResponse](src/Akuity/Models/AkuityArgocdV1WatchInstanceAddonReposResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchInstanceAddonReposError](src/Akuity/Errors/ArgoCdServiceWatchInstanceAddonReposError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchInstanceAddonReposResponse&gt; ArgoCdServiceWatchInstanceAddonRepos1(ArgoCdServiceWatchInstanceAddonRepos1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchInstanceAddonRepos1(
        new ArgoCdServiceWatchInstanceAddonRepos1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchInstanceAddonReposResponse
}
catch (ApiException<ArgoCdServiceWatchInstanceAddonRepos1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchInstanceAddonRepos1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceAddonRepos1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchInstanceAddonReposResponse](src/Akuity/Models/AkuityArgocdV1WatchInstanceAddonReposResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchInstanceAddonRepos1Error](src/Akuity/Errors/ArgoCdServiceWatchInstanceAddonRepos1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchInstanceAddonsResponse&gt; ArgoCdServiceWatchInstanceAddons(ArgoCdServiceWatchInstanceAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchInstanceAddons(
        new ArgoCdServiceWatchInstanceAddonsRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchInstanceAddonsResponse
}
catch (ApiException<ArgoCdServiceWatchInstanceAddonsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchInstanceAddonsRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceAddonsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchInstanceAddonsResponse](src/Akuity/Models/AkuityArgocdV1WatchInstanceAddonsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchInstanceAddonsError](src/Akuity/Errors/ArgoCdServiceWatchInstanceAddonsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchInstanceAddonsResponse&gt; ArgoCdServiceWatchInstanceAddons1(ArgoCdServiceWatchInstanceAddons1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchInstanceAddons1(
        new ArgoCdServiceWatchInstanceAddons1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchInstanceAddonsResponse
}
catch (ApiException<ArgoCdServiceWatchInstanceAddons1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchInstanceAddons1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceAddons1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchInstanceAddonsResponse](src/Akuity/Models/AkuityArgocdV1WatchInstanceAddonsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchInstanceAddons1Error](src/Akuity/Errors/ArgoCdServiceWatchInstanceAddons1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchInstanceClustersResponse&gt; ArgoCdServiceWatchInstanceClusters(ArgoCdServiceWatchInstanceClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchInstanceClusters(
        new ArgoCdServiceWatchInstanceClustersRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchInstanceClustersResponse
}
catch (ApiException<ArgoCdServiceWatchInstanceClustersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchInstanceClustersRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchInstanceClustersResponse](src/Akuity/Models/AkuityArgocdV1WatchInstanceClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchInstanceClustersError](src/Akuity/Errors/ArgoCdServiceWatchInstanceClustersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchInstanceClustersResponse&gt; ArgoCdServiceWatchInstanceClusters1(ArgoCdServiceWatchInstanceClusters1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchInstanceClusters1(
        new ArgoCdServiceWatchInstanceClusters1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchInstanceClustersResponse
}
catch (ApiException<ArgoCdServiceWatchInstanceClusters1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchInstanceClusters1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstanceClusters1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchInstanceClustersResponse](src/Akuity/Models/AkuityArgocdV1WatchInstanceClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchInstanceClusters1Error](src/Akuity/Errors/ArgoCdServiceWatchInstanceClusters1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchInstancesResponse&gt; ArgoCdServiceWatchInstances(ArgoCdServiceWatchInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchInstances(new ArgoCdServiceWatchInstancesRequest
    {
        OrganizationId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchInstancesResponse
}
catch (ApiException<ArgoCdServiceWatchInstancesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchInstancesRequest](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchInstancesResponse](src/Akuity/Models/AkuityArgocdV1WatchInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchInstancesError](src/Akuity/Errors/ArgoCdServiceWatchInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityArgocdV1WatchInstancesResponse&gt; ArgoCdServiceWatchInstances1(ArgoCdServiceWatchInstances1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ArgoCdService.ArgoCdServiceWatchInstances1(new ArgoCdServiceWatchInstances1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityArgocdV1WatchInstancesResponse
}
catch (ApiException<ArgoCdServiceWatchInstances1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ArgoCdServiceWatchInstances1Request](src/Akuity/Requests/ArgoCdService/ArgoCdServiceWatchInstances1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityArgocdV1WatchInstancesResponse](src/Akuity/Models/AkuityArgocdV1WatchInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ArgoCdServiceWatchInstances1Error](src/Akuity/Errors/ArgoCdServiceWatchInstances1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AuthService

> Source: [AuthService](src/Akuity/Api/AuthService.cs)

<details>
<summary><code>Task&lt;AkuityAuthV1GetDeviceCodeResponse&gt; AuthServiceGetDeviceCode(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuthService.AuthServiceGetDeviceCode();
    // TODO: Handle 'response' of type AkuityAuthV1GetDeviceCodeResponse
}
catch (ApiException<AuthServiceGetDeviceCodeError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityAuthV1GetDeviceCodeResponse](src/Akuity/Models/AkuityAuthV1GetDeviceCodeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[AuthServiceGetDeviceCodeError](src/Akuity/Errors/AuthServiceGetDeviceCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityAuthV1GetDeviceTokenResponse&gt; AuthServiceGetDeviceToken(AuthServiceGetDeviceTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuthService.AuthServiceGetDeviceToken(new AuthServiceGetDeviceTokenRequest
    {
        Body = new AkuityAuthV1GetDeviceTokenRequest(),
    });
    // TODO: Handle 'response' of type AkuityAuthV1GetDeviceTokenResponse
}
catch (ApiException<AuthServiceGetDeviceTokenError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AuthServiceGetDeviceTokenRequest](src/Akuity/Requests/AuthService/AuthServiceGetDeviceTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityAuthV1GetDeviceTokenResponse](src/Akuity/Models/AkuityAuthV1GetDeviceTokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[AuthServiceGetDeviceTokenError](src/Akuity/Errors/AuthServiceGetDeviceTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityAuthV1GetOidcProviderDetailsResponse&gt; AuthServiceGetOidcProviderDetails(AuthServiceGetOidcProviderDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuthService.AuthServiceGetOidcProviderDetails(
        new AuthServiceGetOidcProviderDetailsRequest());
    // TODO: Handle 'response' of type AkuityAuthV1GetOidcProviderDetailsResponse
}
catch (ApiException<AuthServiceGetOidcProviderDetailsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AuthServiceGetOidcProviderDetailsRequest](src/Akuity/Requests/AuthService/AuthServiceGetOidcProviderDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityAuthV1GetOidcProviderDetailsResponse](src/Akuity/Models/AkuityAuthV1GetOidcProviderDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[AuthServiceGetOidcProviderDetailsError](src/Akuity/Errors/AuthServiceGetOidcProviderDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AuthServiceRefreshAccessToken(AuthServiceRefreshAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuthService.AuthServiceRefreshAccessToken(new AuthServiceRefreshAccessTokenRequest
    {
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AuthServiceRefreshAccessTokenError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AuthServiceRefreshAccessTokenRequest](src/Akuity/Requests/AuthService/AuthServiceRefreshAccessTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[AuthServiceRefreshAccessTokenError](src/Akuity/Errors/AuthServiceRefreshAccessTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomRoleService

> Source: [CustomRoleService](src/Akuity/Api/CustomRoleService.cs)

<details>
<summary><code>Task&lt;AkuityCustomroleV1CreateCustomRoleResponse&gt; CustomRoleServiceCreateCustomRole(CustomRoleServiceCreateCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomRoleService.CustomRoleServiceCreateCustomRole(
        new CustomRoleServiceCreateCustomRoleRequest { Body = new AkuityCustomroleV1CreateCustomRoleRequest() });
    // TODO: Handle 'response' of type AkuityCustomroleV1CreateCustomRoleResponse
}
catch (ApiException<CustomRoleServiceCreateCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomRoleServiceCreateCustomRoleRequest](src/Akuity/Requests/CustomRoleService/CustomRoleServiceCreateCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityCustomroleV1CreateCustomRoleResponse](src/Akuity/Models/AkuityCustomroleV1CreateCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[CustomRoleServiceCreateCustomRoleError](src/Akuity/Errors/CustomRoleServiceCreateCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CustomRoleServiceDeleteCustomRole(CustomRoleServiceDeleteCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomRoleService.CustomRoleServiceDeleteCustomRole(
        new CustomRoleServiceDeleteCustomRoleRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CustomRoleServiceDeleteCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomRoleServiceDeleteCustomRoleRequest](src/Akuity/Requests/CustomRoleService/CustomRoleServiceDeleteCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[CustomRoleServiceDeleteCustomRoleError](src/Akuity/Errors/CustomRoleServiceDeleteCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityCustomroleV1GetCustomRoleResponse&gt; CustomRoleServiceGetCustomRole(CustomRoleServiceGetCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomRoleService.CustomRoleServiceGetCustomRole(
        new CustomRoleServiceGetCustomRoleRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityCustomroleV1GetCustomRoleResponse
}
catch (ApiException<CustomRoleServiceGetCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomRoleServiceGetCustomRoleRequest](src/Akuity/Requests/CustomRoleService/CustomRoleServiceGetCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityCustomroleV1GetCustomRoleResponse](src/Akuity/Models/AkuityCustomroleV1GetCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[CustomRoleServiceGetCustomRoleError](src/Akuity/Errors/CustomRoleServiceGetCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityCustomroleV1ListCustomRolesResponse&gt; CustomRoleServiceListCustomRoles(CustomRoleServiceListCustomRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomRoleService.CustomRoleServiceListCustomRoles(
        new CustomRoleServiceListCustomRolesRequest());
    // TODO: Handle 'response' of type AkuityCustomroleV1ListCustomRolesResponse
}
catch (ApiException<CustomRoleServiceListCustomRolesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomRoleServiceListCustomRolesRequest](src/Akuity/Requests/CustomRoleService/CustomRoleServiceListCustomRolesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityCustomroleV1ListCustomRolesResponse](src/Akuity/Models/AkuityCustomroleV1ListCustomRolesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[CustomRoleServiceListCustomRolesError](src/Akuity/Errors/CustomRoleServiceListCustomRolesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityCustomroleV1UpdateCustomRoleResponse&gt; CustomRoleServiceUpdateCustomRole(CustomRoleServiceUpdateCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomRoleService.CustomRoleServiceUpdateCustomRole(
        new CustomRoleServiceUpdateCustomRoleRequest
        {
            Id = "some example string",
            Body = new AkuityCustomroleV1UpdateCustomRoleRequest(),
        });
    // TODO: Handle 'response' of type AkuityCustomroleV1UpdateCustomRoleResponse
}
catch (ApiException<CustomRoleServiceUpdateCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomRoleServiceUpdateCustomRoleRequest](src/Akuity/Requests/CustomRoleService/CustomRoleServiceUpdateCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityCustomroleV1UpdateCustomRoleResponse](src/Akuity/Models/AkuityCustomroleV1UpdateCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[CustomRoleServiceUpdateCustomRoleError](src/Akuity/Errors/CustomRoleServiceUpdateCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ExtensionService

> Source: [ExtensionService](src/Akuity/Api/ExtensionService.cs)

<details>
<summary><code>Task&lt;AkuityExtensionV1GetExtensionSettingsResponse&gt; ExtensionServiceGetExtensionSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ExtensionService.ExtensionServiceGetExtensionSettings();
    // TODO: Handle 'response' of type AkuityExtensionV1GetExtensionSettingsResponse
}
catch (ApiException<ExtensionServiceGetExtensionSettingsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityExtensionV1GetExtensionSettingsResponse](src/Akuity/Models/AkuityExtensionV1GetExtensionSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ExtensionServiceGetExtensionSettingsError](src/Akuity/Errors/ExtensionServiceGetExtensionSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; ExtensionServiceGetKargoAnalysisLogs(ExtensionServiceGetKargoAnalysisLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ExtensionService.ExtensionServiceGetKargoAnalysisLogs(
        new ExtensionServiceGetKargoAnalysisLogsRequest
        {
            ProjectName = "some example string",
            AnalysisRun = "some example string",
            Shard = "some example string",
            JobNamespace = "some example string",
            JobName = "some example string",
            ContainerName = "some example string",
        });
    // TODO: Handle 'response' of type string
}
catch (ApiException<ExtensionServiceGetKargoAnalysisLogsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExtensionServiceGetKargoAnalysisLogsRequest](src/Akuity/Requests/ExtensionService/ExtensionServiceGetKargoAnalysisLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ExtensionServiceGetKargoAnalysisLogsError](src/Akuity/Errors/ExtensionServiceGetKargoAnalysisLogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse&gt; ExtensionServiceGetSyncOperationsEventsForApplication(ExtensionServiceGetSyncOperationsEventsForApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ExtensionService.ExtensionServiceGetSyncOperationsEventsForApplication(
        new ExtensionServiceGetSyncOperationsEventsForApplicationRequest
        {
            Body = new AkuityExtensionV1GetSyncOperationsEventsForApplicationRequest(),
        });
    // TODO: Handle 'response' of type AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse
}
catch (ApiException<ExtensionServiceGetSyncOperationsEventsForApplicationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExtensionServiceGetSyncOperationsEventsForApplicationRequest](src/Akuity/Requests/ExtensionService/ExtensionServiceGetSyncOperationsEventsForApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse](src/Akuity/Models/AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ExtensionServiceGetSyncOperationsEventsForApplicationError](src/Akuity/Errors/ExtensionServiceGetSyncOperationsEventsForApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse&gt; ExtensionServiceGetSyncOperationsStatsForApplication(ExtensionServiceGetSyncOperationsStatsForApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ExtensionService.ExtensionServiceGetSyncOperationsStatsForApplication(
        new ExtensionServiceGetSyncOperationsStatsForApplicationRequest
        {
            Body = new AkuityExtensionV1GetSyncOperationsStatsForApplicationRequest(),
        });
    // TODO: Handle 'response' of type AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse
}
catch (ApiException<ExtensionServiceGetSyncOperationsStatsForApplicationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExtensionServiceGetSyncOperationsStatsForApplicationRequest](src/Akuity/Requests/ExtensionService/ExtensionServiceGetSyncOperationsStatsForApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse](src/Akuity/Models/AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ExtensionServiceGetSyncOperationsStatsForApplicationError](src/Akuity/Errors/ExtensionServiceGetSyncOperationsStatsForApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityExtensionV1ListAuditRecordForApplicationResponse&gt; ExtensionServiceListAuditRecordForApplication(ExtensionServiceListAuditRecordForApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ExtensionService.ExtensionServiceListAuditRecordForApplication(
        new ExtensionServiceListAuditRecordForApplicationRequest
        {
            Body = new AkuityExtensionV1ListAuditRecordForApplicationRequest(),
        });
    // TODO: Handle 'response' of type AkuityExtensionV1ListAuditRecordForApplicationResponse
}
catch (ApiException<ExtensionServiceListAuditRecordForApplicationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExtensionServiceListAuditRecordForApplicationRequest](src/Akuity/Requests/ExtensionService/ExtensionServiceListAuditRecordForApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityExtensionV1ListAuditRecordForApplicationResponse](src/Akuity/Models/AkuityExtensionV1ListAuditRecordForApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ExtensionServiceListAuditRecordForApplicationError](src/Akuity/Errors/ExtensionServiceListAuditRecordForApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityExtensionV1ListAuditRecordForKargoProjectsResponse&gt; ExtensionServiceListAuditRecordForKargoProjects(ExtensionServiceListAuditRecordForKargoProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ExtensionService.ExtensionServiceListAuditRecordForKargoProjects(
        new ExtensionServiceListAuditRecordForKargoProjectsRequest
        {
            Body = new AkuityExtensionV1ListAuditRecordForKargoProjectsRequest(),
        });
    // TODO: Handle 'response' of type AkuityExtensionV1ListAuditRecordForKargoProjectsResponse
}
catch (ApiException<ExtensionServiceListAuditRecordForKargoProjectsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExtensionServiceListAuditRecordForKargoProjectsRequest](src/Akuity/Requests/ExtensionService/ExtensionServiceListAuditRecordForKargoProjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityExtensionV1ListAuditRecordForKargoProjectsResponse](src/Akuity/Models/AkuityExtensionV1ListAuditRecordForKargoProjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[ExtensionServiceListAuditRecordForKargoProjectsError](src/Akuity/Errors/ExtensionServiceListAuditRecordForKargoProjectsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## KargoService

> Source: [KargoService](src/Akuity/Api/KargoService.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceApplyKargoInstance(KargoServiceApplyKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceApplyKargoInstance(new KargoServiceApplyKargoInstanceRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
        Body = new AkuityKargoV1ApplyKargoInstanceRequest(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceApplyKargoInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceApplyKargoInstanceRequest](src/Akuity/Requests/KargoService/KargoServiceApplyKargoInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceApplyKargoInstanceError](src/Akuity/Errors/KargoServiceApplyKargoInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1CreateKargoInstanceResponse&gt; KargoServiceCreateKargoInstance(KargoServiceCreateKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceCreateKargoInstance(new KargoServiceCreateKargoInstanceRequest
    {
        OrganizationId = "some example string",
        Body = new AkuityKargoV1CreateKargoInstanceRequest(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1CreateKargoInstanceResponse
}
catch (ApiException<KargoServiceCreateKargoInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceCreateKargoInstanceRequest](src/Akuity/Requests/KargoService/KargoServiceCreateKargoInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1CreateKargoInstanceResponse](src/Akuity/Models/AkuityKargoV1CreateKargoInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceCreateKargoInstanceError](src/Akuity/Errors/KargoServiceCreateKargoInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1CreateKargoInstanceAgentResponse&gt; KargoServiceCreateKargoInstanceAgent(KargoServiceCreateKargoInstanceAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceCreateKargoInstanceAgent(
        new KargoServiceCreateKargoInstanceAgentRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1CreateKargoInstanceAgentRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1CreateKargoInstanceAgentResponse
}
catch (ApiException<KargoServiceCreateKargoInstanceAgentError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceCreateKargoInstanceAgentRequest](src/Akuity/Requests/KargoService/KargoServiceCreateKargoInstanceAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1CreateKargoInstanceAgentResponse](src/Akuity/Models/AkuityKargoV1CreateKargoInstanceAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceCreateKargoInstanceAgentError](src/Akuity/Errors/KargoServiceCreateKargoInstanceAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1CreateKargoInstanceAgentResponse&gt; KargoServiceCreateKargoInstanceAgent1(KargoServiceCreateKargoInstanceAgent1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceCreateKargoInstanceAgent1(
        new KargoServiceCreateKargoInstanceAgent1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1CreateKargoInstanceAgentRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1CreateKargoInstanceAgentResponse
}
catch (ApiException<KargoServiceCreateKargoInstanceAgent1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceCreateKargoInstanceAgent1Request](src/Akuity/Requests/KargoService/KargoServiceCreateKargoInstanceAgent1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1CreateKargoInstanceAgentResponse](src/Akuity/Models/AkuityKargoV1CreateKargoInstanceAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceCreateKargoInstanceAgent1Error](src/Akuity/Errors/KargoServiceCreateKargoInstanceAgent1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1CreateKargoInstanceResponse&gt; KargoServiceCreateKargoInstance1(KargoServiceCreateKargoInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceCreateKargoInstance1(
        new KargoServiceCreateKargoInstance1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Body = new AkuityKargoV1CreateKargoInstanceRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1CreateKargoInstanceResponse
}
catch (ApiException<KargoServiceCreateKargoInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceCreateKargoInstance1Request](src/Akuity/Requests/KargoService/KargoServiceCreateKargoInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1CreateKargoInstanceResponse](src/Akuity/Models/AkuityKargoV1CreateKargoInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceCreateKargoInstance1Error](src/Akuity/Errors/KargoServiceCreateKargoInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceDeleteInstance(KargoServiceDeleteInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceDeleteInstance(new KargoServiceDeleteInstanceRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceDeleteInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceDeleteInstanceRequest](src/Akuity/Requests/KargoService/KargoServiceDeleteInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceDeleteInstanceError](src/Akuity/Errors/KargoServiceDeleteInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceDeleteInstanceAgent(KargoServiceDeleteInstanceAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceDeleteInstanceAgent(new KargoServiceDeleteInstanceAgentRequest
    {
        OrganizationId = "some example string",
        InstanceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceDeleteInstanceAgentError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceDeleteInstanceAgentRequest](src/Akuity/Requests/KargoService/KargoServiceDeleteInstanceAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceDeleteInstanceAgentError](src/Akuity/Errors/KargoServiceDeleteInstanceAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceDeleteInstanceAgent1(KargoServiceDeleteInstanceAgent1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceDeleteInstanceAgent1(
        new KargoServiceDeleteInstanceAgent1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceDeleteInstanceAgent1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceDeleteInstanceAgent1Request](src/Akuity/Requests/KargoService/KargoServiceDeleteInstanceAgent1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceDeleteInstanceAgent1Error](src/Akuity/Errors/KargoServiceDeleteInstanceAgent1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceDeleteInstance1(KargoServiceDeleteInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceDeleteInstance1(new KargoServiceDeleteInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceDeleteInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceDeleteInstance1Request](src/Akuity/Requests/KargoService/KargoServiceDeleteInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceDeleteInstance1Error](src/Akuity/Errors/KargoServiceDeleteInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1ExportKargoInstanceResponse&gt; KargoServiceExportKargoInstance(KargoServiceExportKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceExportKargoInstance(new KargoServiceExportKargoInstanceRequest
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type AkuityKargoV1ExportKargoInstanceResponse
}
catch (ApiException<KargoServiceExportKargoInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceExportKargoInstanceRequest](src/Akuity/Requests/KargoService/KargoServiceExportKargoInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1ExportKargoInstanceResponse](src/Akuity/Models/AkuityKargoV1ExportKargoInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceExportKargoInstanceError](src/Akuity/Errors/KargoServiceExportKargoInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetInstanceAgentCommandResponse&gt; KargoServiceGetInstanceAgentCommand(KargoServiceGetInstanceAgentCommandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetInstanceAgentCommand(
        new KargoServiceGetInstanceAgentCommandRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1GetInstanceAgentCommandResponse
}
catch (ApiException<KargoServiceGetInstanceAgentCommandError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetInstanceAgentCommandRequest](src/Akuity/Requests/KargoService/KargoServiceGetInstanceAgentCommandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetInstanceAgentCommandResponse](src/Akuity/Models/AkuityKargoV1GetInstanceAgentCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetInstanceAgentCommandError](src/Akuity/Errors/KargoServiceGetInstanceAgentCommandError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetInstanceAgentCommandResponse&gt; KargoServiceGetInstanceAgentCommand1(KargoServiceGetInstanceAgentCommand1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetInstanceAgentCommand1(
        new KargoServiceGetInstanceAgentCommand1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1GetInstanceAgentCommandResponse
}
catch (ApiException<KargoServiceGetInstanceAgentCommand1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetInstanceAgentCommand1Request](src/Akuity/Requests/KargoService/KargoServiceGetInstanceAgentCommand1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetInstanceAgentCommandResponse](src/Akuity/Models/AkuityKargoV1GetInstanceAgentCommandResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetInstanceAgentCommand1Error](src/Akuity/Errors/KargoServiceGetInstanceAgentCommand1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetKargoInstanceResponse&gt; KargoServiceGetKargoInstance(KargoServiceGetKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetKargoInstance(new KargoServiceGetKargoInstanceRequest
    {
        OrganizationId = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type AkuityKargoV1GetKargoInstanceResponse
}
catch (ApiException<KargoServiceGetKargoInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetKargoInstanceRequest](src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetKargoInstanceResponse](src/Akuity/Models/AkuityKargoV1GetKargoInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetKargoInstanceError](src/Akuity/Errors/KargoServiceGetKargoInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetKargoInstanceAgentResponse&gt; KargoServiceGetKargoInstanceAgent(KargoServiceGetKargoInstanceAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetKargoInstanceAgent(
        new KargoServiceGetKargoInstanceAgentRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1GetKargoInstanceAgentResponse
}
catch (ApiException<KargoServiceGetKargoInstanceAgentError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetKargoInstanceAgentRequest](src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetKargoInstanceAgentResponse](src/Akuity/Models/AkuityKargoV1GetKargoInstanceAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetKargoInstanceAgentError](src/Akuity/Errors/KargoServiceGetKargoInstanceAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; KargoServiceGetKargoInstanceAgentManifests(KargoServiceGetKargoInstanceAgentManifestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetKargoInstanceAgentManifests(
        new KargoServiceGetKargoInstanceAgentManifestsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type string
}
catch (ApiException<KargoServiceGetKargoInstanceAgentManifestsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetKargoInstanceAgentManifestsRequest](src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceAgentManifestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetKargoInstanceAgentManifestsError](src/Akuity/Errors/KargoServiceGetKargoInstanceAgentManifestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; KargoServiceGetKargoInstanceAgentManifests1(KargoServiceGetKargoInstanceAgentManifests1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetKargoInstanceAgentManifests1(
        new KargoServiceGetKargoInstanceAgentManifests1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type string
}
catch (ApiException<KargoServiceGetKargoInstanceAgentManifests1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetKargoInstanceAgentManifests1Request](src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceAgentManifests1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetKargoInstanceAgentManifests1Error](src/Akuity/Errors/KargoServiceGetKargoInstanceAgentManifests1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetKargoInstanceAgentResponse&gt; KargoServiceGetKargoInstanceAgent1(KargoServiceGetKargoInstanceAgent1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetKargoInstanceAgent1(
        new KargoServiceGetKargoInstanceAgent1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1GetKargoInstanceAgentResponse
}
catch (ApiException<KargoServiceGetKargoInstanceAgent1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetKargoInstanceAgent1Request](src/Akuity/Requests/KargoService/KargoServiceGetKargoInstanceAgent1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetKargoInstanceAgentResponse](src/Akuity/Models/AkuityKargoV1GetKargoInstanceAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetKargoInstanceAgent1Error](src/Akuity/Errors/KargoServiceGetKargoInstanceAgent1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetKargoInstanceResponse&gt; KargoServiceGetKargoInstance1(KargoServiceGetKargoInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetKargoInstance1(new KargoServiceGetKargoInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type AkuityKargoV1GetKargoInstanceResponse
}
catch (ApiException<KargoServiceGetKargoInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetKargoInstance1Request](src/Akuity/Requests/KargoService/KargoServiceGetKargoInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetKargoInstanceResponse](src/Akuity/Models/AkuityKargoV1GetKargoInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetKargoInstance1Error](src/Akuity/Errors/KargoServiceGetKargoInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetPromotionEventsResponse&gt; KargoServiceGetPromotionEvents(KargoServiceGetPromotionEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetPromotionEvents(new KargoServiceGetPromotionEventsRequest
    {
        OrganizationId = "some example string",
        Body = new AkuityKargoV1GetPromotionEventsRequest(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1GetPromotionEventsResponse
}
catch (ApiException<KargoServiceGetPromotionEventsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetPromotionEventsRequest](src/Akuity/Requests/KargoService/KargoServiceGetPromotionEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetPromotionEventsResponse](src/Akuity/Models/AkuityKargoV1GetPromotionEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetPromotionEventsError](src/Akuity/Errors/KargoServiceGetPromotionEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetPromotionEventsResponse&gt; KargoServiceGetPromotionEvents1(KargoServiceGetPromotionEvents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetPromotionEvents1(new KargoServiceGetPromotionEvents1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Body = new AkuityKargoV1GetPromotionEventsRequest(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1GetPromotionEventsResponse
}
catch (ApiException<KargoServiceGetPromotionEvents1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetPromotionEvents1Request](src/Akuity/Requests/KargoService/KargoServiceGetPromotionEvents1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetPromotionEventsResponse](src/Akuity/Models/AkuityKargoV1GetPromotionEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetPromotionEvents1Error](src/Akuity/Errors/KargoServiceGetPromotionEvents1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetPromotionEventsResponse&gt; KargoServiceGetPromotionEvents2(KargoServiceGetPromotionEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetPromotionEvents2(new KargoServiceGetPromotionEvents2Request
    {
        OrganizationId = "some example string",
        Body = new AkuityKargoV1GetPromotionEventsRequest(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1GetPromotionEventsResponse
}
catch (ApiException<KargoServiceGetPromotionEvents2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetPromotionEvents2Request](src/Akuity/Requests/KargoService/KargoServiceGetPromotionEvents2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetPromotionEventsResponse](src/Akuity/Models/AkuityKargoV1GetPromotionEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetPromotionEvents2Error](src/Akuity/Errors/KargoServiceGetPromotionEvents2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetPromotionStatsResponse&gt; KargoServiceGetPromotionStats(KargoServiceGetPromotionStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetPromotionStats(new KargoServiceGetPromotionStatsRequest
    {
        OrganizationId = "some example string",
        Body = new AkuityKargoV1GetPromotionStatsRequest(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1GetPromotionStatsResponse
}
catch (ApiException<KargoServiceGetPromotionStatsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetPromotionStatsRequest](src/Akuity/Requests/KargoService/KargoServiceGetPromotionStatsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetPromotionStatsResponse](src/Akuity/Models/AkuityKargoV1GetPromotionStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetPromotionStatsError](src/Akuity/Errors/KargoServiceGetPromotionStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetPromotionStatsResponse&gt; KargoServiceGetPromotionStats1(KargoServiceGetPromotionStats1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetPromotionStats1(new KargoServiceGetPromotionStats1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Body = new AkuityKargoV1GetPromotionStatsRequest(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1GetPromotionStatsResponse
}
catch (ApiException<KargoServiceGetPromotionStats1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetPromotionStats1Request](src/Akuity/Requests/KargoService/KargoServiceGetPromotionStats1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetPromotionStatsResponse](src/Akuity/Models/AkuityKargoV1GetPromotionStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetPromotionStats1Error](src/Akuity/Errors/KargoServiceGetPromotionStats1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetPromotionStatsResponse&gt; KargoServiceGetPromotionStats2(KargoServiceGetPromotionStats2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetPromotionStats2(new KargoServiceGetPromotionStats2Request
    {
        OrganizationId = "some example string",
        Body = new AkuityKargoV1GetPromotionStatsRequest(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1GetPromotionStatsResponse
}
catch (ApiException<KargoServiceGetPromotionStats2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetPromotionStats2Request](src/Akuity/Requests/KargoService/KargoServiceGetPromotionStats2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetPromotionStatsResponse](src/Akuity/Models/AkuityKargoV1GetPromotionStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetPromotionStats2Error](src/Akuity/Errors/KargoServiceGetPromotionStats2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetStageSpecificStatsResponse&gt; KargoServiceGetStageSpecificStats(KargoServiceGetStageSpecificStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetStageSpecificStats(
        new KargoServiceGetStageSpecificStatsRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityKargoV1GetStageSpecificStatsRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1GetStageSpecificStatsResponse
}
catch (ApiException<KargoServiceGetStageSpecificStatsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetStageSpecificStatsRequest](src/Akuity/Requests/KargoService/KargoServiceGetStageSpecificStatsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetStageSpecificStatsResponse](src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetStageSpecificStatsError](src/Akuity/Errors/KargoServiceGetStageSpecificStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetStageSpecificStatsResponse&gt; KargoServiceGetStageSpecificStats1(KargoServiceGetStageSpecificStats1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetStageSpecificStats1(
        new KargoServiceGetStageSpecificStats1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Body = new AkuityKargoV1GetStageSpecificStatsRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1GetStageSpecificStatsResponse
}
catch (ApiException<KargoServiceGetStageSpecificStats1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetStageSpecificStats1Request](src/Akuity/Requests/KargoService/KargoServiceGetStageSpecificStats1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetStageSpecificStatsResponse](src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetStageSpecificStats1Error](src/Akuity/Errors/KargoServiceGetStageSpecificStats1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1GetStageSpecificStatsResponse&gt; KargoServiceGetStageSpecificStats2(KargoServiceGetStageSpecificStats2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceGetStageSpecificStats2(
        new KargoServiceGetStageSpecificStats2Request
        {
            OrganizationId = "some example string",
            Body = new AkuityKargoV1GetStageSpecificStatsRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1GetStageSpecificStatsResponse
}
catch (ApiException<KargoServiceGetStageSpecificStats2Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceGetStageSpecificStats2Request](src/Akuity/Requests/KargoService/KargoServiceGetStageSpecificStats2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1GetStageSpecificStatsResponse](src/Akuity/Models/AkuityKargoV1GetStageSpecificStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceGetStageSpecificStats2Error](src/Akuity/Errors/KargoServiceGetStageSpecificStats2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1ListKargoInstanceAgentsResponse&gt; KargoServiceListKargoInstanceAgents(KargoServiceListKargoInstanceAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceListKargoInstanceAgents(
        new KargoServiceListKargoInstanceAgentsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1ListKargoInstanceAgentsResponse
}
catch (ApiException<KargoServiceListKargoInstanceAgentsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceListKargoInstanceAgentsRequest](src/Akuity/Requests/KargoService/KargoServiceListKargoInstanceAgentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1ListKargoInstanceAgentsResponse](src/Akuity/Models/AkuityKargoV1ListKargoInstanceAgentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceListKargoInstanceAgentsError](src/Akuity/Errors/KargoServiceListKargoInstanceAgentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1ListKargoInstanceAgentsResponse&gt; KargoServiceListKargoInstanceAgents1(KargoServiceListKargoInstanceAgents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceListKargoInstanceAgents1(
        new KargoServiceListKargoInstanceAgents1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1ListKargoInstanceAgentsResponse
}
catch (ApiException<KargoServiceListKargoInstanceAgents1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceListKargoInstanceAgents1Request](src/Akuity/Requests/KargoService/KargoServiceListKargoInstanceAgents1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1ListKargoInstanceAgentsResponse](src/Akuity/Models/AkuityKargoV1ListKargoInstanceAgentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceListKargoInstanceAgents1Error](src/Akuity/Errors/KargoServiceListKargoInstanceAgents1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1ListKargoInstancesResponse&gt; KargoServiceListKargoInstances(KargoServiceListKargoInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceListKargoInstances(new KargoServiceListKargoInstancesRequest
    {
        OrganizationId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityKargoV1ListKargoInstancesResponse
}
catch (ApiException<KargoServiceListKargoInstancesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceListKargoInstancesRequest](src/Akuity/Requests/KargoService/KargoServiceListKargoInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1ListKargoInstancesResponse](src/Akuity/Models/AkuityKargoV1ListKargoInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceListKargoInstancesError](src/Akuity/Errors/KargoServiceListKargoInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1ListKargoInstancesResponse&gt; KargoServiceListKargoInstances1(KargoServiceListKargoInstances1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceListKargoInstances1(new KargoServiceListKargoInstances1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityKargoV1ListKargoInstancesResponse
}
catch (ApiException<KargoServiceListKargoInstances1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceListKargoInstances1Request](src/Akuity/Requests/KargoService/KargoServiceListKargoInstances1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1ListKargoInstancesResponse](src/Akuity/Models/AkuityKargoV1ListKargoInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceListKargoInstances1Error](src/Akuity/Errors/KargoServiceListKargoInstances1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1PatchKargoInstanceResponse&gt; KargoServicePatchKargoInstance(KargoServicePatchKargoInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServicePatchKargoInstance(new KargoServicePatchKargoInstanceRequest
    {
        OrganizationId = "some example string",
        Id = "some example string",
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1PatchKargoInstanceResponse
}
catch (ApiException<KargoServicePatchKargoInstanceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServicePatchKargoInstanceRequest](src/Akuity/Requests/KargoService/KargoServicePatchKargoInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1PatchKargoInstanceResponse](src/Akuity/Models/AkuityKargoV1PatchKargoInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServicePatchKargoInstanceError](src/Akuity/Errors/KargoServicePatchKargoInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1PatchKargoInstanceResponse&gt; KargoServicePatchKargoInstance1(KargoServicePatchKargoInstance1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServicePatchKargoInstance1(new KargoServicePatchKargoInstance1Request
    {
        OrganizationId = "some example string",
        WorkspaceId = "some example string",
        Id = "some example string",
        Body = new Dictionary<string, JsonElement>(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1PatchKargoInstanceResponse
}
catch (ApiException<KargoServicePatchKargoInstance1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServicePatchKargoInstance1Request](src/Akuity/Requests/KargoService/KargoServicePatchKargoInstance1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1PatchKargoInstanceResponse](src/Akuity/Models/AkuityKargoV1PatchKargoInstanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServicePatchKargoInstance1Error](src/Akuity/Errors/KargoServicePatchKargoInstance1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1RegenerateManifestsResponse&gt; KargoServiceRegenerateManifests(KargoServiceRegenerateManifestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceRegenerateManifests(new KargoServiceRegenerateManifestsRequest
    {
        OrganizationId = "some example string",
        InstanceId = "some example string",
        Body = new AkuityKargoV1RegenerateManifestsRequest(),
    });
    // TODO: Handle 'response' of type AkuityKargoV1RegenerateManifestsResponse
}
catch (ApiException<KargoServiceRegenerateManifestsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceRegenerateManifestsRequest](src/Akuity/Requests/KargoService/KargoServiceRegenerateManifestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1RegenerateManifestsResponse](src/Akuity/Models/AkuityKargoV1RegenerateManifestsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceRegenerateManifestsError](src/Akuity/Errors/KargoServiceRegenerateManifestsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1RegenerateManifestsResponse&gt; KargoServiceRegenerateManifests1(KargoServiceRegenerateManifests1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceRegenerateManifests1(
        new KargoServiceRegenerateManifests1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1RegenerateManifestsRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1RegenerateManifestsResponse
}
catch (ApiException<KargoServiceRegenerateManifests1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceRegenerateManifests1Request](src/Akuity/Requests/KargoService/KargoServiceRegenerateManifests1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1RegenerateManifestsResponse](src/Akuity/Models/AkuityKargoV1RegenerateManifestsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceRegenerateManifests1Error](src/Akuity/Errors/KargoServiceRegenerateManifests1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1RotateInstanceAgentCredentialsResponse&gt; KargoServiceRotateInstanceAgentCredentials(KargoServiceRotateInstanceAgentCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceRotateInstanceAgentCredentials(
        new KargoServiceRotateInstanceAgentCredentialsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1RotateInstanceAgentCredentialsRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1RotateInstanceAgentCredentialsResponse
}
catch (ApiException<KargoServiceRotateInstanceAgentCredentialsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceRotateInstanceAgentCredentialsRequest](src/Akuity/Requests/KargoService/KargoServiceRotateInstanceAgentCredentialsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1RotateInstanceAgentCredentialsResponse](src/Akuity/Models/AkuityKargoV1RotateInstanceAgentCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceRotateInstanceAgentCredentialsError](src/Akuity/Errors/KargoServiceRotateInstanceAgentCredentialsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1RotateInstanceAgentCredentialsResponse&gt; KargoServiceRotateInstanceAgentCredentials1(KargoServiceRotateInstanceAgentCredentials1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceRotateInstanceAgentCredentials1(
        new KargoServiceRotateInstanceAgentCredentials1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1RotateInstanceAgentCredentialsRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1RotateInstanceAgentCredentialsResponse
}
catch (ApiException<KargoServiceRotateInstanceAgentCredentials1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceRotateInstanceAgentCredentials1Request](src/Akuity/Requests/KargoService/KargoServiceRotateInstanceAgentCredentials1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1RotateInstanceAgentCredentialsResponse](src/Akuity/Models/AkuityKargoV1RotateInstanceAgentCredentialsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceRotateInstanceAgentCredentials1Error](src/Akuity/Errors/KargoServiceRotateInstanceAgentCredentials1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceSetAgentMaintenanceMode(KargoServiceSetAgentMaintenanceModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceSetAgentMaintenanceMode(
        new KargoServiceSetAgentMaintenanceModeRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1SetAgentMaintenanceModeRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceSetAgentMaintenanceModeError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceSetAgentMaintenanceModeRequest](src/Akuity/Requests/KargoService/KargoServiceSetAgentMaintenanceModeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceSetAgentMaintenanceModeError](src/Akuity/Errors/KargoServiceSetAgentMaintenanceModeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceSetAgentMaintenanceMode1(KargoServiceSetAgentMaintenanceMode1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceSetAgentMaintenanceMode1(
        new KargoServiceSetAgentMaintenanceMode1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1SetAgentMaintenanceModeRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceSetAgentMaintenanceMode1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceSetAgentMaintenanceMode1Request](src/Akuity/Requests/KargoService/KargoServiceSetAgentMaintenanceMode1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceSetAgentMaintenanceMode1Error](src/Akuity/Errors/KargoServiceSetAgentMaintenanceMode1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceUpdateInstanceAgentVersion(KargoServiceUpdateInstanceAgentVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceUpdateInstanceAgentVersion(
        new KargoServiceUpdateInstanceAgentVersionRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1UpdateInstanceAgentVersionRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceUpdateInstanceAgentVersionError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceUpdateInstanceAgentVersionRequest](src/Akuity/Requests/KargoService/KargoServiceUpdateInstanceAgentVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceUpdateInstanceAgentVersionError](src/Akuity/Errors/KargoServiceUpdateInstanceAgentVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceUpdateInstanceAgentVersion1(KargoServiceUpdateInstanceAgentVersion1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceUpdateInstanceAgentVersion1(
        new KargoServiceUpdateInstanceAgentVersion1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1UpdateInstanceAgentVersionRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceUpdateInstanceAgentVersion1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceUpdateInstanceAgentVersion1Request](src/Akuity/Requests/KargoService/KargoServiceUpdateInstanceAgentVersion1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceUpdateInstanceAgentVersion1Error](src/Akuity/Errors/KargoServiceUpdateInstanceAgentVersion1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1UpdateKargoInstanceAgentResponse&gt; KargoServiceUpdateKargoInstanceAgent(KargoServiceUpdateKargoInstanceAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceUpdateKargoInstanceAgent(
        new KargoServiceUpdateKargoInstanceAgentRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityKargoV1UpdateKargoInstanceAgentRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1UpdateKargoInstanceAgentResponse
}
catch (ApiException<KargoServiceUpdateKargoInstanceAgentError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceUpdateKargoInstanceAgentRequest](src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceAgentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1UpdateKargoInstanceAgentResponse](src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceUpdateKargoInstanceAgentError](src/Akuity/Errors/KargoServiceUpdateKargoInstanceAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1UpdateKargoInstanceAgentResponse&gt; KargoServiceUpdateKargoInstanceAgent1(KargoServiceUpdateKargoInstanceAgent1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceUpdateKargoInstanceAgent1(
        new KargoServiceUpdateKargoInstanceAgent1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Id = "some example string",
            Body = new AkuityKargoV1UpdateKargoInstanceAgentRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1UpdateKargoInstanceAgentResponse
}
catch (ApiException<KargoServiceUpdateKargoInstanceAgent1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceUpdateKargoInstanceAgent1Request](src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceAgent1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1UpdateKargoInstanceAgentResponse](src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceAgentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceUpdateKargoInstanceAgent1Error](src/Akuity/Errors/KargoServiceUpdateKargoInstanceAgent1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceUpdateKargoInstanceAgents(KargoServiceUpdateKargoInstanceAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceUpdateKargoInstanceAgents(
        new KargoServiceUpdateKargoInstanceAgentsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1UpdateKargoInstanceAgentsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceUpdateKargoInstanceAgentsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceUpdateKargoInstanceAgentsRequest](src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceAgentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceUpdateKargoInstanceAgentsError](src/Akuity/Errors/KargoServiceUpdateKargoInstanceAgentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; KargoServiceUpdateKargoInstanceAgents1(KargoServiceUpdateKargoInstanceAgents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceUpdateKargoInstanceAgents1(
        new KargoServiceUpdateKargoInstanceAgents1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
            Body = new AkuityKargoV1UpdateKargoInstanceAgentsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<KargoServiceUpdateKargoInstanceAgents1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceUpdateKargoInstanceAgents1Request](src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceAgents1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceUpdateKargoInstanceAgents1Error](src/Akuity/Errors/KargoServiceUpdateKargoInstanceAgents1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1UpdateKargoInstanceWorkspaceResponse&gt; KargoServiceUpdateKargoInstanceWorkspace(KargoServiceUpdateKargoInstanceWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceUpdateKargoInstanceWorkspace(
        new KargoServiceUpdateKargoInstanceWorkspaceRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityKargoV1UpdateKargoInstanceWorkspaceRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1UpdateKargoInstanceWorkspaceResponse
}
catch (ApiException<KargoServiceUpdateKargoInstanceWorkspaceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceUpdateKargoInstanceWorkspaceRequest](src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1UpdateKargoInstanceWorkspaceResponse](src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceUpdateKargoInstanceWorkspaceError](src/Akuity/Errors/KargoServiceUpdateKargoInstanceWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1UpdateKargoInstanceWorkspaceResponse&gt; KargoServiceUpdateKargoInstanceWorkspace1(KargoServiceUpdateKargoInstanceWorkspace1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceUpdateKargoInstanceWorkspace1(
        new KargoServiceUpdateKargoInstanceWorkspace1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityKargoV1UpdateKargoInstanceWorkspaceRequest(),
        });
    // TODO: Handle 'response' of type AkuityKargoV1UpdateKargoInstanceWorkspaceResponse
}
catch (ApiException<KargoServiceUpdateKargoInstanceWorkspace1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceUpdateKargoInstanceWorkspace1Request](src/Akuity/Requests/KargoService/KargoServiceUpdateKargoInstanceWorkspace1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1UpdateKargoInstanceWorkspaceResponse](src/Akuity/Models/AkuityKargoV1UpdateKargoInstanceWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceUpdateKargoInstanceWorkspace1Error](src/Akuity/Errors/KargoServiceUpdateKargoInstanceWorkspace1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1WatchKargoInstanceAgentsResponse&gt; KargoServiceWatchKargoInstanceAgents(KargoServiceWatchKargoInstanceAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceWatchKargoInstanceAgents(
        new KargoServiceWatchKargoInstanceAgentsRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1WatchKargoInstanceAgentsResponse
}
catch (ApiException<KargoServiceWatchKargoInstanceAgentsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceWatchKargoInstanceAgentsRequest](src/Akuity/Requests/KargoService/KargoServiceWatchKargoInstanceAgentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1WatchKargoInstanceAgentsResponse](src/Akuity/Models/AkuityKargoV1WatchKargoInstanceAgentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceWatchKargoInstanceAgentsError](src/Akuity/Errors/KargoServiceWatchKargoInstanceAgentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1WatchKargoInstanceAgentsResponse&gt; KargoServiceWatchKargoInstanceAgents1(KargoServiceWatchKargoInstanceAgents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceWatchKargoInstanceAgents1(
        new KargoServiceWatchKargoInstanceAgents1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            InstanceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1WatchKargoInstanceAgentsResponse
}
catch (ApiException<KargoServiceWatchKargoInstanceAgents1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceWatchKargoInstanceAgents1Request](src/Akuity/Requests/KargoService/KargoServiceWatchKargoInstanceAgents1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1WatchKargoInstanceAgentsResponse](src/Akuity/Models/AkuityKargoV1WatchKargoInstanceAgentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceWatchKargoInstanceAgents1Error](src/Akuity/Errors/KargoServiceWatchKargoInstanceAgents1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1WatchKargoInstancesResponse&gt; KargoServiceWatchKargoInstances(KargoServiceWatchKargoInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceWatchKargoInstances(new KargoServiceWatchKargoInstancesRequest
    {
        OrganizationId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityKargoV1WatchKargoInstancesResponse
}
catch (ApiException<KargoServiceWatchKargoInstancesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceWatchKargoInstancesRequest](src/Akuity/Requests/KargoService/KargoServiceWatchKargoInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1WatchKargoInstancesResponse](src/Akuity/Models/AkuityKargoV1WatchKargoInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceWatchKargoInstancesError](src/Akuity/Errors/KargoServiceWatchKargoInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityKargoV1WatchKargoInstancesResponse&gt; KargoServiceWatchKargoInstances1(KargoServiceWatchKargoInstances1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.KargoService.KargoServiceWatchKargoInstances1(
        new KargoServiceWatchKargoInstances1Request
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityKargoV1WatchKargoInstancesResponse
}
catch (ApiException<KargoServiceWatchKargoInstances1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[KargoServiceWatchKargoInstances1Request](src/Akuity/Requests/KargoService/KargoServiceWatchKargoInstances1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityKargoV1WatchKargoInstancesResponse](src/Akuity/Models/AkuityKargoV1WatchKargoInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[KargoServiceWatchKargoInstances1Error](src/Akuity/Errors/KargoServiceWatchKargoInstances1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OrganizationService

> Source: [OrganizationService](src/Akuity/Api/OrganizationService.cs)

<details>
<summary><code>Task&lt;AkuityOrganizationV1AddTeamMemberResponse&gt; OrganizationServiceAddTeamMember(OrganizationServiceAddTeamMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceAddTeamMember(
        new OrganizationServiceAddTeamMemberRequest
        {
            OrganizationId = "some example string",
            TeamName = "some example string",
            Body = new AkuityOrganizationV1AddTeamMemberRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1AddTeamMemberResponse
}
catch (ApiException<OrganizationServiceAddTeamMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceAddTeamMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceAddTeamMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1AddTeamMemberResponse](src/Akuity/Models/AkuityOrganizationV1AddTeamMemberResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceAddTeamMemberError](src/Akuity/Errors/OrganizationServiceAddTeamMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1AddWorkspaceMemberResponse&gt; OrganizationServiceAddWorkspaceMember(OrganizationServiceAddWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceAddWorkspaceMember(
        new OrganizationServiceAddWorkspaceMemberRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Body = new AkuityOrganizationV1AddWorkspaceMemberRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1AddWorkspaceMemberResponse
}
catch (ApiException<OrganizationServiceAddWorkspaceMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceAddWorkspaceMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceAddWorkspaceMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1AddWorkspaceMemberResponse](src/Akuity/Models/AkuityOrganizationV1AddWorkspaceMemberResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceAddWorkspaceMemberError](src/Akuity/Errors/OrganizationServiceAddWorkspaceMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1BillingCheckoutResponse&gt; OrganizationServiceBillingCheckout(OrganizationServiceBillingCheckoutRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceBillingCheckout(
        new OrganizationServiceBillingCheckoutRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1BillingCheckoutRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1BillingCheckoutResponse
}
catch (ApiException<OrganizationServiceBillingCheckoutError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceBillingCheckoutRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceBillingCheckoutRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1BillingCheckoutResponse](src/Akuity/Models/AkuityOrganizationV1BillingCheckoutResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceBillingCheckoutError](src/Akuity/Errors/OrganizationServiceBillingCheckoutError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceCancelSubscription(OrganizationServiceCancelSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCancelSubscription(
        new OrganizationServiceCancelSubscriptionRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1CancelSubscriptionRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceCancelSubscriptionError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCancelSubscriptionRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCancelSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCancelSubscriptionError](src/Akuity/Errors/OrganizationServiceCancelSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateAiConversationResponse&gt; OrganizationServiceCreateAiConversation(OrganizationServiceCreateAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateAiConversation(
        new OrganizationServiceCreateAiConversationRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1CreateAiConversationRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateAiConversationResponse
}
catch (ApiException<OrganizationServiceCreateAiConversationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateAiConversationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateAiConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateAiConversationResponse](src/Akuity/Models/AkuityOrganizationV1CreateAiConversationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateAiConversationError](src/Akuity/Errors/OrganizationServiceCreateAiConversationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateAiConversationResponse&gt; OrganizationServiceCreateAiConversation1(OrganizationServiceCreateAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateAiConversation1(
        new OrganizationServiceCreateAiConversation1Request
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1CreateAiConversationRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateAiConversationResponse
}
catch (ApiException<OrganizationServiceCreateAiConversation1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateAiConversation1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateAiConversation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateAiConversationResponse](src/Akuity/Models/AkuityOrganizationV1CreateAiConversationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateAiConversation1Error](src/Akuity/Errors/OrganizationServiceCreateAiConversation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceCreateAiMessage(OrganizationServiceCreateAiMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateAiMessage(
        new OrganizationServiceCreateAiMessageRequest
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            Body = new AkuityOrganizationV1CreateAiMessageRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceCreateAiMessageError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateAiMessageRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateAiMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateAiMessageError](src/Akuity/Errors/OrganizationServiceCreateAiMessageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceCreateAiMessage1(OrganizationServiceCreateAiMessage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateAiMessage1(
        new OrganizationServiceCreateAiMessage1Request
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            Body = new AkuityOrganizationV1CreateAiMessageRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceCreateAiMessage1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateAiMessage1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateAiMessage1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateAiMessage1Error](src/Akuity/Errors/OrganizationServiceCreateAiMessage1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateCustomRoleResponse&gt; OrganizationServiceCreateCustomRole(OrganizationServiceCreateCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateCustomRole(
        new OrganizationServiceCreateCustomRoleRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1CreateCustomRoleRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateCustomRoleResponse
}
catch (ApiException<OrganizationServiceCreateCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateCustomRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateCustomRoleResponse](src/Akuity/Models/AkuityOrganizationV1CreateCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateCustomRoleError](src/Akuity/Errors/OrganizationServiceCreateCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceCreateIncident(OrganizationServiceCreateIncidentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateIncident(
        new OrganizationServiceCreateIncidentRequest
        {
            OrganizationId = "some example string",
            Body = new Dictionary<string, JsonElement>(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceCreateIncidentError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateIncidentRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateIncidentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateIncidentError](src/Akuity/Errors/OrganizationServiceCreateIncidentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateNotificationConfigResponse&gt; OrganizationServiceCreateNotificationConfig(OrganizationServiceCreateNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateNotificationConfig(
        new OrganizationServiceCreateNotificationConfigRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1CreateNotificationConfigRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateNotificationConfigResponse
}
catch (ApiException<OrganizationServiceCreateNotificationConfigError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateNotificationConfigRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateNotificationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateNotificationConfigResponse](src/Akuity/Models/AkuityOrganizationV1CreateNotificationConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateNotificationConfigError](src/Akuity/Errors/OrganizationServiceCreateNotificationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateOrganizationResponse&gt; OrganizationServiceCreateOrganization(OrganizationServiceCreateOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateOrganization(
        new OrganizationServiceCreateOrganizationRequest
        {
            Body = new AkuityOrganizationV1CreateOrganizationRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateOrganizationResponse
}
catch (ApiException<OrganizationServiceCreateOrganizationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateOrganizationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateOrganizationResponse](src/Akuity/Models/AkuityOrganizationV1CreateOrganizationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateOrganizationError](src/Akuity/Errors/OrganizationServiceCreateOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateOrganizationApiKeyResponse&gt; OrganizationServiceCreateOrganizationApiKey(OrganizationServiceCreateOrganizationApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateOrganizationApiKey(
        new OrganizationServiceCreateOrganizationApiKeyRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1CreateOrganizationApiKeyRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateOrganizationApiKeyResponse
}
catch (ApiException<OrganizationServiceCreateOrganizationApiKeyError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateOrganizationApiKeyRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateOrganizationApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateOrganizationApiKeyResponse](src/Akuity/Models/AkuityOrganizationV1CreateOrganizationApiKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateOrganizationApiKeyError](src/Akuity/Errors/OrganizationServiceCreateOrganizationApiKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateTeamResponse&gt; OrganizationServiceCreateTeam(OrganizationServiceCreateTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateTeam(
        new OrganizationServiceCreateTeamRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1CreateTeamRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateTeamResponse
}
catch (ApiException<OrganizationServiceCreateTeamError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateTeamRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateTeamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateTeamResponse](src/Akuity/Models/AkuityOrganizationV1CreateTeamResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateTeamError](src/Akuity/Errors/OrganizationServiceCreateTeamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateWorkspaceResponse&gt; OrganizationServiceCreateWorkspace(OrganizationServiceCreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateWorkspace(
        new OrganizationServiceCreateWorkspaceRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1CreateWorkspaceRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateWorkspaceResponse
}
catch (ApiException<OrganizationServiceCreateWorkspaceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateWorkspaceRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateWorkspaceResponse](src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateWorkspaceError](src/Akuity/Errors/OrganizationServiceCreateWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateWorkspaceApiKeyResponse&gt; OrganizationServiceCreateWorkspaceApiKey(OrganizationServiceCreateWorkspaceApiKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateWorkspaceApiKey(
        new OrganizationServiceCreateWorkspaceApiKeyRequest
        {
            Id = "some example string",
            WorkspaceId = "some example string",
            Body = new AkuityOrganizationV1CreateWorkspaceApiKeyRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateWorkspaceApiKeyResponse
}
catch (ApiException<OrganizationServiceCreateWorkspaceApiKeyError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateWorkspaceApiKeyRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateWorkspaceApiKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateWorkspaceApiKeyResponse](src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceApiKeyResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateWorkspaceApiKeyError](src/Akuity/Errors/OrganizationServiceCreateWorkspaceApiKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1CreateWorkspaceCustomRoleResponse&gt; OrganizationServiceCreateWorkspaceCustomRole(OrganizationServiceCreateWorkspaceCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceCreateWorkspaceCustomRole(
        new OrganizationServiceCreateWorkspaceCustomRoleRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Body = new AkuityOrganizationV1CreateWorkspaceCustomRoleRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1CreateWorkspaceCustomRoleResponse
}
catch (ApiException<OrganizationServiceCreateWorkspaceCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceCreateWorkspaceCustomRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceCreateWorkspaceCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1CreateWorkspaceCustomRoleResponse](src/Akuity/Models/AkuityOrganizationV1CreateWorkspaceCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceCreateWorkspaceCustomRoleError](src/Akuity/Errors/OrganizationServiceCreateWorkspaceCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteAiConversation(OrganizationServiceDeleteAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteAiConversation(
        new OrganizationServiceDeleteAiConversationRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteAiConversationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteAiConversationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteAiConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteAiConversationError](src/Akuity/Errors/OrganizationServiceDeleteAiConversationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteAiConversation1(OrganizationServiceDeleteAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteAiConversation1(
        new OrganizationServiceDeleteAiConversation1Request
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteAiConversation1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteAiConversation1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteAiConversation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteAiConversation1Error](src/Akuity/Errors/OrganizationServiceDeleteAiConversation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteCustomRole(OrganizationServiceDeleteCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteCustomRole(
        new OrganizationServiceDeleteCustomRoleRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteCustomRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteCustomRoleError](src/Akuity/Errors/OrganizationServiceDeleteCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteKubernetesResource(OrganizationServiceDeleteKubernetesResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteKubernetesResource(
        new OrganizationServiceDeleteKubernetesResourceRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            ClusterId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteKubernetesResourceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteKubernetesResourceRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteKubernetesResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteKubernetesResourceError](src/Akuity/Errors/OrganizationServiceDeleteKubernetesResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteKubernetesResource1(OrganizationServiceDeleteKubernetesResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteKubernetesResource1(
        new OrganizationServiceDeleteKubernetesResource1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            ClusterId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteKubernetesResource1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteKubernetesResource1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteKubernetesResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteKubernetesResource1Error](src/Akuity/Errors/OrganizationServiceDeleteKubernetesResource1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteNotificationConfig(OrganizationServiceDeleteNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteNotificationConfig(
        new OrganizationServiceDeleteNotificationConfigRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteNotificationConfigError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteNotificationConfigRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteNotificationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteNotificationConfigError](src/Akuity/Errors/OrganizationServiceDeleteNotificationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteOrganization(OrganizationServiceDeleteOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteOrganization(
        new OrganizationServiceDeleteOrganizationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteOrganizationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteOrganizationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteOrganizationError](src/Akuity/Errors/OrganizationServiceDeleteOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteOrganizationDomain(OrganizationServiceDeleteOrganizationDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteOrganizationDomain(
        new OrganizationServiceDeleteOrganizationDomainRequest
        {
            OrganizationId = "some example string",
            Domain = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteOrganizationDomainError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteOrganizationDomainRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteOrganizationDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteOrganizationDomainError](src/Akuity/Errors/OrganizationServiceDeleteOrganizationDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteSsoConfiguration(OrganizationServiceDeleteSsoConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteSsoConfiguration(
        new OrganizationServiceDeleteSsoConfigurationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteSsoConfigurationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteSsoConfigurationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteSsoConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteSsoConfigurationError](src/Akuity/Errors/OrganizationServiceDeleteSsoConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteTeam(OrganizationServiceDeleteTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteTeam(
        new OrganizationServiceDeleteTeamRequest
        {
            OrganizationId = "some example string",
            Name = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteTeamError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteTeamRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteTeamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteTeamError](src/Akuity/Errors/OrganizationServiceDeleteTeamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteWorkspace(OrganizationServiceDeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteWorkspace(
        new OrganizationServiceDeleteWorkspaceRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteWorkspaceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteWorkspaceRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteWorkspaceError](src/Akuity/Errors/OrganizationServiceDeleteWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceDeleteWorkspaceCustomRole(OrganizationServiceDeleteWorkspaceCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceDeleteWorkspaceCustomRole(
        new OrganizationServiceDeleteWorkspaceCustomRoleRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceDeleteWorkspaceCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceDeleteWorkspaceCustomRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceDeleteWorkspaceCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceDeleteWorkspaceCustomRoleError](src/Akuity/Errors/OrganizationServiceDeleteWorkspaceCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1EnsureSsoConfigurationResponse&gt; OrganizationServiceEnsureSsoConfiguration(OrganizationServiceEnsureSsoConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceEnsureSsoConfiguration(
        new OrganizationServiceEnsureSsoConfigurationRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1EnsureSsoConfigurationRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1EnsureSsoConfigurationResponse
}
catch (ApiException<OrganizationServiceEnsureSsoConfigurationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceEnsureSsoConfigurationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceEnsureSsoConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1EnsureSsoConfigurationResponse](src/Akuity/Models/AkuityOrganizationV1EnsureSsoConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceEnsureSsoConfigurationError](src/Akuity/Errors/OrganizationServiceEnsureSsoConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAiConversationResponse&gt; OrganizationServiceGetAiConversation(OrganizationServiceGetAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAiConversation(
        new OrganizationServiceGetAiConversationRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAiConversationResponse
}
catch (ApiException<OrganizationServiceGetAiConversationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAiConversationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAiConversationResponse](src/Akuity/Models/AkuityOrganizationV1GetAiConversationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAiConversationError](src/Akuity/Errors/OrganizationServiceGetAiConversationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAiConversationStreamResponse&gt; OrganizationServiceGetAiConversationStream(OrganizationServiceGetAiConversationStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAiConversationStream(
        new OrganizationServiceGetAiConversationStreamRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAiConversationStreamResponse
}
catch (ApiException<OrganizationServiceGetAiConversationStreamError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAiConversationStreamRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiConversationStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAiConversationStreamResponse](src/Akuity/Models/AkuityOrganizationV1GetAiConversationStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAiConversationStreamError](src/Akuity/Errors/OrganizationServiceGetAiConversationStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAiConversationStreamResponse&gt; OrganizationServiceGetAiConversationStream1(OrganizationServiceGetAiConversationStream1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAiConversationStream1(
        new OrganizationServiceGetAiConversationStream1Request
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAiConversationStreamResponse
}
catch (ApiException<OrganizationServiceGetAiConversationStream1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAiConversationStream1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiConversationStream1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAiConversationStreamResponse](src/Akuity/Models/AkuityOrganizationV1GetAiConversationStreamResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAiConversationStream1Error](src/Akuity/Errors/OrganizationServiceGetAiConversationStream1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAiConversationResponse&gt; OrganizationServiceGetAiConversation1(OrganizationServiceGetAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAiConversation1(
        new OrganizationServiceGetAiConversation1Request
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAiConversationResponse
}
catch (ApiException<OrganizationServiceGetAiConversation1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAiConversation1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiConversation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAiConversationResponse](src/Akuity/Models/AkuityOrganizationV1GetAiConversationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAiConversation1Error](src/Akuity/Errors/OrganizationServiceGetAiConversation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAiModelsResponse&gt; OrganizationServiceGetAiModels(OrganizationServiceGetAiModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAiModels(
        new OrganizationServiceGetAiModelsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAiModelsResponse
}
catch (ApiException<OrganizationServiceGetAiModelsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAiModelsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAiModelsResponse](src/Akuity/Models/AkuityOrganizationV1GetAiModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAiModelsError](src/Akuity/Errors/OrganizationServiceGetAiModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAiModelsResponse&gt; OrganizationServiceGetAiModels1(OrganizationServiceGetAiModels1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAiModels1(
        new OrganizationServiceGetAiModels1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAiModelsResponse
}
catch (ApiException<OrganizationServiceGetAiModels1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAiModels1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiModels1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAiModelsResponse](src/Akuity/Models/AkuityOrganizationV1GetAiModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAiModels1Error](src/Akuity/Errors/OrganizationServiceGetAiModels1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAiProviderModelsResponse&gt; OrganizationServiceGetAiProviderModels(OrganizationServiceGetAiProviderModelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAiProviderModels(
        new OrganizationServiceGetAiProviderModelsRequest
        {
            OrganizationId = "some example string",
            Provider = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAiProviderModelsResponse
}
catch (ApiException<OrganizationServiceGetAiProviderModelsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAiProviderModelsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiProviderModelsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAiProviderModelsResponse](src/Akuity/Models/AkuityOrganizationV1GetAiProviderModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAiProviderModelsError](src/Akuity/Errors/OrganizationServiceGetAiProviderModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAiProviderModelsResponse&gt; OrganizationServiceGetAiProviderModels1(OrganizationServiceGetAiProviderModels1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAiProviderModels1(
        new OrganizationServiceGetAiProviderModels1Request
        {
            OrganizationId = "some example string",
            Provider = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAiProviderModelsResponse
}
catch (ApiException<OrganizationServiceGetAiProviderModels1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAiProviderModels1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAiProviderModels1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAiProviderModelsResponse](src/Akuity/Models/AkuityOrganizationV1GetAiProviderModelsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAiProviderModels1Error](src/Akuity/Errors/OrganizationServiceGetAiProviderModels1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAuditLogsResponse&gt; OrganizationServiceGetAuditLogs(OrganizationServiceGetAuditLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAuditLogs(
        new OrganizationServiceGetAuditLogsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAuditLogsResponse
}
catch (ApiException<OrganizationServiceGetAuditLogsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAuditLogsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAuditLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAuditLogsResponse](src/Akuity/Models/AkuityOrganizationV1GetAuditLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAuditLogsError](src/Akuity/Errors/OrganizationServiceGetAuditLogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceGetAuditLogsInCsv(OrganizationServiceGetAuditLogsInCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAuditLogsInCsv(
        new OrganizationServiceGetAuditLogsInCsvRequest { Id = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceGetAuditLogsInCsvError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAuditLogsInCsvRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAuditLogsInCsvRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAuditLogsInCsvError](src/Akuity/Errors/OrganizationServiceGetAuditLogsInCsvError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetAvailableAddonsResponse&gt; OrganizationServiceGetAvailableAddons(OrganizationServiceGetAvailableAddonsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetAvailableAddons(
        new OrganizationServiceGetAvailableAddonsRequest { Id = "some example string", Plan = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetAvailableAddonsResponse
}
catch (ApiException<OrganizationServiceGetAvailableAddonsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetAvailableAddonsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetAvailableAddonsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetAvailableAddonsResponse](src/Akuity/Models/AkuityOrganizationV1GetAvailableAddonsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetAvailableAddonsError](src/Akuity/Errors/OrganizationServiceGetAvailableAddonsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetCustomRoleResponse&gt; OrganizationServiceGetCustomRole(OrganizationServiceGetCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetCustomRole(
        new OrganizationServiceGetCustomRoleRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetCustomRoleResponse
}
catch (ApiException<OrganizationServiceGetCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetCustomRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetCustomRoleResponse](src/Akuity/Models/AkuityOrganizationV1GetCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetCustomRoleError](src/Akuity/Errors/OrganizationServiceGetCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetCustomerDetailsResponse&gt; OrganizationServiceGetCustomerDetails(OrganizationServiceGetCustomerDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetCustomerDetails(
        new OrganizationServiceGetCustomerDetailsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetCustomerDetailsResponse
}
catch (ApiException<OrganizationServiceGetCustomerDetailsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetCustomerDetailsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetCustomerDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetCustomerDetailsResponse](src/Akuity/Models/AkuityOrganizationV1GetCustomerDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetCustomerDetailsError](src/Akuity/Errors/OrganizationServiceGetCustomerDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetFeatureStatusesResponse&gt; OrganizationServiceGetFeatureStatuses(OrganizationServiceGetFeatureStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetFeatureStatuses(
        new OrganizationServiceGetFeatureStatusesRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetFeatureStatusesResponse
}
catch (ApiException<OrganizationServiceGetFeatureStatusesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetFeatureStatusesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetFeatureStatusesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetFeatureStatusesResponse](src/Akuity/Models/AkuityOrganizationV1GetFeatureStatusesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetFeatureStatusesError](src/Akuity/Errors/OrganizationServiceGetFeatureStatusesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubeVisionUsageResponse&gt; OrganizationServiceGetKubeVisionUsage(OrganizationServiceGetKubeVisionUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubeVisionUsage(
        new OrganizationServiceGetKubeVisionUsageRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubeVisionUsageResponse
}
catch (ApiException<OrganizationServiceGetKubeVisionUsageError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubeVisionUsageRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubeVisionUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubeVisionUsageResponse](src/Akuity/Models/AkuityOrganizationV1GetKubeVisionUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubeVisionUsageError](src/Akuity/Errors/OrganizationServiceGetKubeVisionUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceGetKubeVisionUsageToCsv(OrganizationServiceGetKubeVisionUsageToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubeVisionUsageToCsv(
        new OrganizationServiceGetKubeVisionUsageToCsvRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceGetKubeVisionUsageToCsvError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubeVisionUsageToCsvRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubeVisionUsageToCsvRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubeVisionUsageToCsvError](src/Akuity/Errors/OrganizationServiceGetKubeVisionUsageToCsvError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse&gt; OrganizationServiceGetKubernetesAssistantSuggestion(OrganizationServiceGetKubernetesAssistantSuggestionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesAssistantSuggestion(
        new OrganizationServiceGetKubernetesAssistantSuggestionRequest
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
            Body = new AkuityOrganizationV1GetKubernetesAssistantSuggestionRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse
}
catch (ApiException<OrganizationServiceGetKubernetesAssistantSuggestionError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesAssistantSuggestionRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesAssistantSuggestionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesAssistantSuggestionError](src/Akuity/Errors/OrganizationServiceGetKubernetesAssistantSuggestionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse&gt; OrganizationServiceGetKubernetesAssistantSuggestion1(OrganizationServiceGetKubernetesAssistantSuggestion1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesAssistantSuggestion1(
        new OrganizationServiceGetKubernetesAssistantSuggestion1Request
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
            Body = new AkuityOrganizationV1GetKubernetesAssistantSuggestionRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse
}
catch (ApiException<OrganizationServiceGetKubernetesAssistantSuggestion1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesAssistantSuggestion1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesAssistantSuggestion1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesAssistantSuggestion1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesAssistantSuggestion1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesClusterDetailResponse&gt; OrganizationServiceGetKubernetesClusterDetail(OrganizationServiceGetKubernetesClusterDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesClusterDetail(
        new OrganizationServiceGetKubernetesClusterDetailRequest
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            ClusterId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesClusterDetailResponse
}
catch (ApiException<OrganizationServiceGetKubernetesClusterDetailError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesClusterDetailRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesClusterDetailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesClusterDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesClusterDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesClusterDetailError](src/Akuity/Errors/OrganizationServiceGetKubernetesClusterDetailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesClusterDetailResponse&gt; OrganizationServiceGetKubernetesClusterDetail1(OrganizationServiceGetKubernetesClusterDetail1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesClusterDetail1(
        new OrganizationServiceGetKubernetesClusterDetail1Request
        {
            OrganizationId = "some example string",
            InstanceId = "some example string",
            ClusterId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesClusterDetailResponse
}
catch (ApiException<OrganizationServiceGetKubernetesClusterDetail1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesClusterDetail1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesClusterDetail1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesClusterDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesClusterDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesClusterDetail1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesClusterDetail1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesContainerResponse&gt; OrganizationServiceGetKubernetesContainer(OrganizationServiceGetKubernetesContainerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesContainer(
        new OrganizationServiceGetKubernetesContainerRequest
        {
            OrganizationId = "some example string",
            ContainerId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesContainerResponse
}
catch (ApiException<OrganizationServiceGetKubernetesContainerError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesContainerRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesContainerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesContainerResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesContainerResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesContainerError](src/Akuity/Errors/OrganizationServiceGetKubernetesContainerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesContainerResponse&gt; OrganizationServiceGetKubernetesContainer1(OrganizationServiceGetKubernetesContainer1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesContainer1(
        new OrganizationServiceGetKubernetesContainer1Request
        {
            OrganizationId = "some example string",
            ContainerId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesContainerResponse
}
catch (ApiException<OrganizationServiceGetKubernetesContainer1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesContainer1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesContainer1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesContainerResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesContainerResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesContainer1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesContainer1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesEventsResponse&gt; OrganizationServiceGetKubernetesEvents(OrganizationServiceGetKubernetesEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesEvents(
        new OrganizationServiceGetKubernetesEventsRequest
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesEventsResponse
}
catch (ApiException<OrganizationServiceGetKubernetesEventsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesEventsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesEventsResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesEventsError](src/Akuity/Errors/OrganizationServiceGetKubernetesEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesEventsResponse&gt; OrganizationServiceGetKubernetesEvents1(OrganizationServiceGetKubernetesEvents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesEvents1(
        new OrganizationServiceGetKubernetesEvents1Request
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesEventsResponse
}
catch (ApiException<OrganizationServiceGetKubernetesEvents1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesEvents1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesEvents1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesEventsResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesEvents1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesEvents1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesImageDetailResponse&gt; OrganizationServiceGetKubernetesImageDetail(OrganizationServiceGetKubernetesImageDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesImageDetail(
        new OrganizationServiceGetKubernetesImageDetailRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesImageDetailResponse
}
catch (ApiException<OrganizationServiceGetKubernetesImageDetailError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesImageDetailRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesImageDetailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesImageDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesImageDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesImageDetailError](src/Akuity/Errors/OrganizationServiceGetKubernetesImageDetailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesImageDetailResponse&gt; OrganizationServiceGetKubernetesImageDetail1(OrganizationServiceGetKubernetesImageDetail1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesImageDetail1(
        new OrganizationServiceGetKubernetesImageDetail1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesImageDetailResponse
}
catch (ApiException<OrganizationServiceGetKubernetesImageDetail1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesImageDetail1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesImageDetail1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesImageDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesImageDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesImageDetail1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesImageDetail1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesLogsResponse&gt; OrganizationServiceGetKubernetesLogs(OrganizationServiceGetKubernetesLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesLogs(
        new OrganizationServiceGetKubernetesLogsRequest
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesLogsResponse
}
catch (ApiException<OrganizationServiceGetKubernetesLogsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesLogsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesLogsResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesLogsError](src/Akuity/Errors/OrganizationServiceGetKubernetesLogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesLogsResponse&gt; OrganizationServiceGetKubernetesLogs1(OrganizationServiceGetKubernetesLogs1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesLogs1(
        new OrganizationServiceGetKubernetesLogs1Request
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesLogsResponse
}
catch (ApiException<OrganizationServiceGetKubernetesLogs1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesLogs1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesLogs1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesLogsResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesLogs1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesLogs1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesManifestResponse&gt; OrganizationServiceGetKubernetesManifest(OrganizationServiceGetKubernetesManifestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesManifest(
        new OrganizationServiceGetKubernetesManifestRequest
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesManifestResponse
}
catch (ApiException<OrganizationServiceGetKubernetesManifestError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesManifestRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesManifestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesManifestResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesManifestResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesManifestError](src/Akuity/Errors/OrganizationServiceGetKubernetesManifestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesManifestResponse&gt; OrganizationServiceGetKubernetesManifest1(OrganizationServiceGetKubernetesManifest1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesManifest1(
        new OrganizationServiceGetKubernetesManifest1Request
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesManifestResponse
}
catch (ApiException<OrganizationServiceGetKubernetesManifest1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesManifest1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesManifest1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesManifestResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesManifestResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesManifest1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesManifest1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesNamespaceDetailResponse&gt; OrganizationServiceGetKubernetesNamespaceDetail(OrganizationServiceGetKubernetesNamespaceDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesNamespaceDetail(
        new OrganizationServiceGetKubernetesNamespaceDetailRequest
        {
            OrganizationId = "some example string",
            NamespaceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesNamespaceDetailResponse
}
catch (ApiException<OrganizationServiceGetKubernetesNamespaceDetailError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesNamespaceDetailRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesNamespaceDetailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesNamespaceDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesNamespaceDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesNamespaceDetailError](src/Akuity/Errors/OrganizationServiceGetKubernetesNamespaceDetailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesNamespaceDetailResponse&gt; OrganizationServiceGetKubernetesNamespaceDetail1(OrganizationServiceGetKubernetesNamespaceDetail1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesNamespaceDetail1(
        new OrganizationServiceGetKubernetesNamespaceDetail1Request
        {
            OrganizationId = "some example string",
            NamespaceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesNamespaceDetailResponse
}
catch (ApiException<OrganizationServiceGetKubernetesNamespaceDetail1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesNamespaceDetail1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesNamespaceDetail1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesNamespaceDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesNamespaceDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesNamespaceDetail1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesNamespaceDetail1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesNodeResponse&gt; OrganizationServiceGetKubernetesNode(OrganizationServiceGetKubernetesNodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesNode(
        new OrganizationServiceGetKubernetesNodeRequest
        {
            OrganizationId = "some example string",
            NodeId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesNodeResponse
}
catch (ApiException<OrganizationServiceGetKubernetesNodeError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesNodeRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesNodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesNodeResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesNodeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesNodeError](src/Akuity/Errors/OrganizationServiceGetKubernetesNodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesNodeResponse&gt; OrganizationServiceGetKubernetesNode1(OrganizationServiceGetKubernetesNode1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesNode1(
        new OrganizationServiceGetKubernetesNode1Request
        {
            OrganizationId = "some example string",
            NodeId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesNodeResponse
}
catch (ApiException<OrganizationServiceGetKubernetesNode1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesNode1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesNode1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesNodeResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesNodeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesNode1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesNode1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesPodResponse&gt; OrganizationServiceGetKubernetesPod(OrganizationServiceGetKubernetesPodRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesPod(
        new OrganizationServiceGetKubernetesPodRequest
        {
            OrganizationId = "some example string",
            PodId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesPodResponse
}
catch (ApiException<OrganizationServiceGetKubernetesPodError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesPodRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesPodRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesPodResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesPodResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesPodError](src/Akuity/Errors/OrganizationServiceGetKubernetesPodError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesPodResponse&gt; OrganizationServiceGetKubernetesPod1(OrganizationServiceGetKubernetesPod1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesPod1(
        new OrganizationServiceGetKubernetesPod1Request
        {
            OrganizationId = "some example string",
            PodId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesPodResponse
}
catch (ApiException<OrganizationServiceGetKubernetesPod1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesPod1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesPod1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesPodResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesPodResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesPod1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesPod1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesResourceDetailResponse&gt; OrganizationServiceGetKubernetesResourceDetail(OrganizationServiceGetKubernetesResourceDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesResourceDetail(
        new OrganizationServiceGetKubernetesResourceDetailRequest
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesResourceDetailResponse
}
catch (ApiException<OrganizationServiceGetKubernetesResourceDetailError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesResourceDetailRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesResourceDetailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesResourceDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesResourceDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesResourceDetailError](src/Akuity/Errors/OrganizationServiceGetKubernetesResourceDetailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesResourceDetailResponse&gt; OrganizationServiceGetKubernetesResourceDetail1(OrganizationServiceGetKubernetesResourceDetail1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesResourceDetail1(
        new OrganizationServiceGetKubernetesResourceDetail1Request
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesResourceDetailResponse
}
catch (ApiException<OrganizationServiceGetKubernetesResourceDetail1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesResourceDetail1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesResourceDetail1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesResourceDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesResourceDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesResourceDetail1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesResourceDetail1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesResourceDiffResponse&gt; OrganizationServiceGetKubernetesResourceDiff(OrganizationServiceGetKubernetesResourceDiffRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesResourceDiff(
        new OrganizationServiceGetKubernetesResourceDiffRequest
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesResourceDiffResponse
}
catch (ApiException<OrganizationServiceGetKubernetesResourceDiffError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesResourceDiffRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesResourceDiffRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesResourceDiffResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesResourceDiffResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesResourceDiffError](src/Akuity/Errors/OrganizationServiceGetKubernetesResourceDiffError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesResourceDiffResponse&gt; OrganizationServiceGetKubernetesResourceDiff1(OrganizationServiceGetKubernetesResourceDiff1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesResourceDiff1(
        new OrganizationServiceGetKubernetesResourceDiff1Request
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesResourceDiffResponse
}
catch (ApiException<OrganizationServiceGetKubernetesResourceDiff1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesResourceDiff1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesResourceDiff1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesResourceDiffResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesResourceDiffResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesResourceDiff1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesResourceDiff1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesSummaryResponse&gt; OrganizationServiceGetKubernetesSummary(OrganizationServiceGetKubernetesSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesSummary(
        new OrganizationServiceGetKubernetesSummaryRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesSummaryResponse
}
catch (ApiException<OrganizationServiceGetKubernetesSummaryError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesSummaryRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesSummaryResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesSummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesSummaryError](src/Akuity/Errors/OrganizationServiceGetKubernetesSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetKubernetesSummaryResponse&gt; OrganizationServiceGetKubernetesSummary1(OrganizationServiceGetKubernetesSummary1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetKubernetesSummary1(
        new OrganizationServiceGetKubernetesSummary1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetKubernetesSummaryResponse
}
catch (ApiException<OrganizationServiceGetKubernetesSummary1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetKubernetesSummary1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceGetKubernetesSummary1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetKubernetesSummaryResponse](src/Akuity/Models/AkuityOrganizationV1GetKubernetesSummaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetKubernetesSummary1Error](src/Akuity/Errors/OrganizationServiceGetKubernetesSummary1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetNotificationConfigResponse&gt; OrganizationServiceGetNotificationConfig(OrganizationServiceGetNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetNotificationConfig(
        new OrganizationServiceGetNotificationConfigRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetNotificationConfigResponse
}
catch (ApiException<OrganizationServiceGetNotificationConfigError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetNotificationConfigRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetNotificationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetNotificationConfigResponse](src/Akuity/Models/AkuityOrganizationV1GetNotificationConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetNotificationConfigError](src/Akuity/Errors/OrganizationServiceGetNotificationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse&gt; OrganizationServiceGetNotificationDeliveryHistoryDetail(OrganizationServiceGetNotificationDeliveryHistoryDetailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetNotificationDeliveryHistoryDetail(
        new OrganizationServiceGetNotificationDeliveryHistoryDetailRequest
        {
            OrganizationId = "some example string",
            ConfigId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse
}
catch (ApiException<OrganizationServiceGetNotificationDeliveryHistoryDetailError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetNotificationDeliveryHistoryDetailRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetNotificationDeliveryHistoryDetailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse](src/Akuity/Models/AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetNotificationDeliveryHistoryDetailError](src/Akuity/Errors/OrganizationServiceGetNotificationDeliveryHistoryDetailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetOidcMapResponse&gt; OrganizationServiceGetOidcMap(OrganizationServiceGetOidcMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetOidcMap(
        new OrganizationServiceGetOidcMapRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetOidcMapResponse
}
catch (ApiException<OrganizationServiceGetOidcMapError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetOidcMapRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetOidcMapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetOidcMapResponse](src/Akuity/Models/AkuityOrganizationV1GetOidcMapResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetOidcMapError](src/Akuity/Errors/OrganizationServiceGetOidcMapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetOrganizationResponse&gt; OrganizationServiceGetOrganization(OrganizationServiceGetOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetOrganization(
        new OrganizationServiceGetOrganizationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetOrganizationResponse
}
catch (ApiException<OrganizationServiceGetOrganizationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetOrganizationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetOrganizationResponse](src/Akuity/Models/AkuityOrganizationV1GetOrganizationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetOrganizationError](src/Akuity/Errors/OrganizationServiceGetOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetOrganizationPermissionsResponse&gt; OrganizationServiceGetOrganizationPermissions(OrganizationServiceGetOrganizationPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetOrganizationPermissions(
        new OrganizationServiceGetOrganizationPermissionsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetOrganizationPermissionsResponse
}
catch (ApiException<OrganizationServiceGetOrganizationPermissionsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetOrganizationPermissionsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetOrganizationPermissionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetOrganizationPermissionsResponse](src/Akuity/Models/AkuityOrganizationV1GetOrganizationPermissionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetOrganizationPermissionsError](src/Akuity/Errors/OrganizationServiceGetOrganizationPermissionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetSsoConfigurationResponse&gt; OrganizationServiceGetSsoConfiguration(OrganizationServiceGetSsoConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetSsoConfiguration(
        new OrganizationServiceGetSsoConfigurationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetSsoConfigurationResponse
}
catch (ApiException<OrganizationServiceGetSsoConfigurationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetSsoConfigurationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetSsoConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetSsoConfigurationResponse](src/Akuity/Models/AkuityOrganizationV1GetSsoConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetSsoConfigurationError](src/Akuity/Errors/OrganizationServiceGetSsoConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetTeamResponse&gt; OrganizationServiceGetTeam(OrganizationServiceGetTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetTeam(new OrganizationServiceGetTeamRequest
    {
        OrganizationId = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetTeamResponse
}
catch (ApiException<OrganizationServiceGetTeamError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetTeamRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetTeamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetTeamResponse](src/Akuity/Models/AkuityOrganizationV1GetTeamResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetTeamError](src/Akuity/Errors/OrganizationServiceGetTeamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetTeamMemberResponse&gt; OrganizationServiceGetTeamMember(OrganizationServiceGetTeamMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetTeamMember(
        new OrganizationServiceGetTeamMemberRequest
        {
            OrganizationId = "some example string",
            TeamName = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetTeamMemberResponse
}
catch (ApiException<OrganizationServiceGetTeamMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetTeamMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetTeamMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetTeamMemberResponse](src/Akuity/Models/AkuityOrganizationV1GetTeamMemberResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetTeamMemberError](src/Akuity/Errors/OrganizationServiceGetTeamMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetTeamOidcMapResponse&gt; OrganizationServiceGetTeamOidcMap(OrganizationServiceGetTeamOidcMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetTeamOidcMap(
        new OrganizationServiceGetTeamOidcMapRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetTeamOidcMapResponse
}
catch (ApiException<OrganizationServiceGetTeamOidcMapError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetTeamOidcMapRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetTeamOidcMapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetTeamOidcMapResponse](src/Akuity/Models/AkuityOrganizationV1GetTeamOidcMapResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetTeamOidcMapError](src/Akuity/Errors/OrganizationServiceGetTeamOidcMapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetUserRoleInOrganizationResponse&gt; OrganizationServiceGetUserRoleInOrganization(OrganizationServiceGetUserRoleInOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetUserRoleInOrganization(
        new OrganizationServiceGetUserRoleInOrganizationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetUserRoleInOrganizationResponse
}
catch (ApiException<OrganizationServiceGetUserRoleInOrganizationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetUserRoleInOrganizationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetUserRoleInOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetUserRoleInOrganizationResponse](src/Akuity/Models/AkuityOrganizationV1GetUserRoleInOrganizationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetUserRoleInOrganizationError](src/Akuity/Errors/OrganizationServiceGetUserRoleInOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetWorkspaceResponse&gt; OrganizationServiceGetWorkspace(OrganizationServiceGetWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetWorkspace(
        new OrganizationServiceGetWorkspaceRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetWorkspaceResponse
}
catch (ApiException<OrganizationServiceGetWorkspaceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetWorkspaceRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetWorkspaceResponse](src/Akuity/Models/AkuityOrganizationV1GetWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetWorkspaceError](src/Akuity/Errors/OrganizationServiceGetWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetWorkspaceCustomRoleResponse&gt; OrganizationServiceGetWorkspaceCustomRole(OrganizationServiceGetWorkspaceCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetWorkspaceCustomRole(
        new OrganizationServiceGetWorkspaceCustomRoleRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetWorkspaceCustomRoleResponse
}
catch (ApiException<OrganizationServiceGetWorkspaceCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetWorkspaceCustomRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetWorkspaceCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetWorkspaceCustomRoleResponse](src/Akuity/Models/AkuityOrganizationV1GetWorkspaceCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetWorkspaceCustomRoleError](src/Akuity/Errors/OrganizationServiceGetWorkspaceCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1GetWorkspaceMemberResponse&gt; OrganizationServiceGetWorkspaceMember(OrganizationServiceGetWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceGetWorkspaceMember(
        new OrganizationServiceGetWorkspaceMemberRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1GetWorkspaceMemberResponse
}
catch (ApiException<OrganizationServiceGetWorkspaceMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceGetWorkspaceMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceGetWorkspaceMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1GetWorkspaceMemberResponse](src/Akuity/Models/AkuityOrganizationV1GetWorkspaceMemberResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceGetWorkspaceMemberError](src/Akuity/Errors/OrganizationServiceGetWorkspaceMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceInviteMembers(OrganizationServiceInviteMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceInviteMembers(
        new OrganizationServiceInviteMembersRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1InviteMembersRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceInviteMembersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceInviteMembersRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceInviteMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceInviteMembersError](src/Akuity/Errors/OrganizationServiceInviteMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1JoinOrganizationResponse&gt; OrganizationServiceJoinOrganization(OrganizationServiceJoinOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceJoinOrganization(
        new OrganizationServiceJoinOrganizationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1JoinOrganizationResponse
}
catch (ApiException<OrganizationServiceJoinOrganizationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceJoinOrganizationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceJoinOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1JoinOrganizationResponse](src/Akuity/Models/AkuityOrganizationV1JoinOrganizationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceJoinOrganizationError](src/Akuity/Errors/OrganizationServiceJoinOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAiConversationSuggestionsResponse&gt; OrganizationServiceListAiConversationSuggestions(OrganizationServiceListAiConversationSuggestionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAiConversationSuggestions(
        new OrganizationServiceListAiConversationSuggestionsRequest
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            Body = new AkuityOrganizationV1ListAiConversationSuggestionsRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAiConversationSuggestionsResponse
}
catch (ApiException<OrganizationServiceListAiConversationSuggestionsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListAiConversationSuggestionsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListAiConversationSuggestionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAiConversationSuggestionsResponse](src/Akuity/Models/AkuityOrganizationV1ListAiConversationSuggestionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAiConversationSuggestionsError](src/Akuity/Errors/OrganizationServiceListAiConversationSuggestionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAiConversationSuggestionsResponse&gt; OrganizationServiceListAiConversationSuggestions1(OrganizationServiceListAiConversationSuggestions1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAiConversationSuggestions1(
        new OrganizationServiceListAiConversationSuggestions1Request
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            Body = new AkuityOrganizationV1ListAiConversationSuggestionsRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAiConversationSuggestionsResponse
}
catch (ApiException<OrganizationServiceListAiConversationSuggestions1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListAiConversationSuggestions1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListAiConversationSuggestions1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAiConversationSuggestionsResponse](src/Akuity/Models/AkuityOrganizationV1ListAiConversationSuggestionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAiConversationSuggestions1Error](src/Akuity/Errors/OrganizationServiceListAiConversationSuggestions1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAiConversationsResponse&gt; OrganizationServiceListAiConversations(OrganizationServiceListAiConversationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAiConversations(
        new OrganizationServiceListAiConversationsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAiConversationsResponse
}
catch (ApiException<OrganizationServiceListAiConversationsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListAiConversationsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListAiConversationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAiConversationsResponse](src/Akuity/Models/AkuityOrganizationV1ListAiConversationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAiConversationsError](src/Akuity/Errors/OrganizationServiceListAiConversationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAiConversationsResponse&gt; OrganizationServiceListAiConversations1(OrganizationServiceListAiConversations1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAiConversations1(
        new OrganizationServiceListAiConversations1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAiConversationsResponse
}
catch (ApiException<OrganizationServiceListAiConversations1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListAiConversations1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListAiConversations1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAiConversationsResponse](src/Akuity/Models/AkuityOrganizationV1ListAiConversationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAiConversations1Error](src/Akuity/Errors/OrganizationServiceListAiConversations1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAiToolsResponse&gt; OrganizationServiceListAiTools(OrganizationServiceListAiToolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAiTools(
        new OrganizationServiceListAiToolsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAiToolsResponse
}
catch (ApiException<OrganizationServiceListAiToolsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListAiToolsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListAiToolsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAiToolsResponse](src/Akuity/Models/AkuityOrganizationV1ListAiToolsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAiToolsError](src/Akuity/Errors/OrganizationServiceListAiToolsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAiToolsResponse&gt; OrganizationServiceListAiTools1(OrganizationServiceListAiTools1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAiTools1(
        new OrganizationServiceListAiTools1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAiToolsResponse
}
catch (ApiException<OrganizationServiceListAiTools1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListAiTools1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListAiTools1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAiToolsResponse](src/Akuity/Models/AkuityOrganizationV1ListAiToolsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAiTools1Error](src/Akuity/Errors/OrganizationServiceListAiTools1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListArgoCdApplicationsResponse&gt; OrganizationServiceListArgoCdApplications(OrganizationServiceListArgoCdApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListArgoCdApplications(
        new OrganizationServiceListArgoCdApplicationsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListArgoCdApplicationsResponse
}
catch (ApiException<OrganizationServiceListArgoCdApplicationsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListArgoCdApplicationsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListArgoCdApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListArgoCdApplicationsResponse](src/Akuity/Models/AkuityOrganizationV1ListArgoCdApplicationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListArgoCdApplicationsError](src/Akuity/Errors/OrganizationServiceListArgoCdApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListArgoCdApplicationsResponse&gt; OrganizationServiceListArgoCdApplications1(OrganizationServiceListArgoCdApplications1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListArgoCdApplications1(
        new OrganizationServiceListArgoCdApplications1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListArgoCdApplicationsResponse
}
catch (ApiException<OrganizationServiceListArgoCdApplications1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListArgoCdApplications1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListArgoCdApplications1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListArgoCdApplicationsResponse](src/Akuity/Models/AkuityOrganizationV1ListArgoCdApplicationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListArgoCdApplications1Error](src/Akuity/Errors/OrganizationServiceListArgoCdApplications1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListArgocdInstancesQuotaResponse&gt; OrganizationServiceListArgocdInstancesQuota(OrganizationServiceListArgocdInstancesQuotaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListArgocdInstancesQuota(
        new OrganizationServiceListArgocdInstancesQuotaRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListArgocdInstancesQuotaResponse
}
catch (ApiException<OrganizationServiceListArgocdInstancesQuotaError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListArgocdInstancesQuotaRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListArgocdInstancesQuotaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListArgocdInstancesQuotaResponse](src/Akuity/Models/AkuityOrganizationV1ListArgocdInstancesQuotaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListArgocdInstancesQuotaError](src/Akuity/Errors/OrganizationServiceListArgocdInstancesQuotaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAuditLogsArchivesResponse&gt; OrganizationServiceListAuditLogsArchives(OrganizationServiceListAuditLogsArchivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAuditLogsArchives(
        new OrganizationServiceListAuditLogsArchivesRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAuditLogsArchivesResponse
}
catch (ApiException<OrganizationServiceListAuditLogsArchivesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListAuditLogsArchivesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListAuditLogsArchivesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAuditLogsArchivesResponse](src/Akuity/Models/AkuityOrganizationV1ListAuditLogsArchivesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAuditLogsArchivesError](src/Akuity/Errors/OrganizationServiceListAuditLogsArchivesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse&gt; OrganizationServiceListAuthenticatedUserOrganizations(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAuthenticatedUserOrganizations();
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse
}
catch (ApiException<OrganizationServiceListAuthenticatedUserOrganizationsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse](src/Akuity/Models/AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAuthenticatedUserOrganizationsError](src/Akuity/Errors/OrganizationServiceListAuthenticatedUserOrganizationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListAvailablePlansResponse&gt; OrganizationServiceListAvailablePlans(OrganizationServiceListAvailablePlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListAvailablePlans(
        new OrganizationServiceListAvailablePlansRequest());
    // TODO: Handle 'response' of type AkuityOrganizationV1ListAvailablePlansResponse
}
catch (ApiException<OrganizationServiceListAvailablePlansError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListAvailablePlansRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListAvailablePlansRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListAvailablePlansResponse](src/Akuity/Models/AkuityOrganizationV1ListAvailablePlansResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListAvailablePlansError](src/Akuity/Errors/OrganizationServiceListAvailablePlansError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListCustomRolesResponse&gt; OrganizationServiceListCustomRoles(OrganizationServiceListCustomRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListCustomRoles(
        new OrganizationServiceListCustomRolesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListCustomRolesResponse
}
catch (ApiException<OrganizationServiceListCustomRolesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListCustomRolesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListCustomRolesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListCustomRolesResponse](src/Akuity/Models/AkuityOrganizationV1ListCustomRolesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListCustomRolesError](src/Akuity/Errors/OrganizationServiceListCustomRolesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKargoInstancesQuotaResponse&gt; OrganizationServiceListKargoInstancesQuota(OrganizationServiceListKargoInstancesQuotaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKargoInstancesQuota(
        new OrganizationServiceListKargoInstancesQuotaRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKargoInstancesQuotaResponse
}
catch (ApiException<OrganizationServiceListKargoInstancesQuotaError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKargoInstancesQuotaRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKargoInstancesQuotaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKargoInstancesQuotaResponse](src/Akuity/Models/AkuityOrganizationV1ListKargoInstancesQuotaResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKargoInstancesQuotaError](src/Akuity/Errors/OrganizationServiceListKargoInstancesQuotaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesAuditLogsResponse&gt; OrganizationServiceListKubernetesAuditLogs(OrganizationServiceListKubernetesAuditLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesAuditLogs(
        new OrganizationServiceListKubernetesAuditLogsRequest
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesAuditLogsResponse
}
catch (ApiException<OrganizationServiceListKubernetesAuditLogsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesAuditLogsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesAuditLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesAuditLogsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesAuditLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesAuditLogsError](src/Akuity/Errors/OrganizationServiceListKubernetesAuditLogsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesAuditLogsResponse&gt; OrganizationServiceListKubernetesAuditLogs1(OrganizationServiceListKubernetesAuditLogs1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesAuditLogs1(
        new OrganizationServiceListKubernetesAuditLogs1Request
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesAuditLogsResponse
}
catch (ApiException<OrganizationServiceListKubernetesAuditLogs1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesAuditLogs1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesAuditLogs1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesAuditLogsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesAuditLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesAuditLogs1Error](src/Akuity/Errors/OrganizationServiceListKubernetesAuditLogs1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesContainersResponse&gt; OrganizationServiceListKubernetesContainers(OrganizationServiceListKubernetesContainersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesContainers(
        new OrganizationServiceListKubernetesContainersRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesContainersResponse
}
catch (ApiException<OrganizationServiceListKubernetesContainersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesContainersRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesContainersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesContainersResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesContainersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesContainersError](src/Akuity/Errors/OrganizationServiceListKubernetesContainersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceListKubernetesContainersToCsv(OrganizationServiceListKubernetesContainersToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesContainersToCsv(
        new OrganizationServiceListKubernetesContainersToCsvRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceListKubernetesContainersToCsvError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesContainersToCsvRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesContainersToCsvRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesContainersToCsvError](src/Akuity/Errors/OrganizationServiceListKubernetesContainersToCsvError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceListKubernetesContainersToCsv1(OrganizationServiceListKubernetesContainersToCsv1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesContainersToCsv1(
        new OrganizationServiceListKubernetesContainersToCsv1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceListKubernetesContainersToCsv1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesContainersToCsv1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesContainersToCsv1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesContainersToCsv1Error](src/Akuity/Errors/OrganizationServiceListKubernetesContainersToCsv1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesContainersResponse&gt; OrganizationServiceListKubernetesContainers1(OrganizationServiceListKubernetesContainers1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesContainers1(
        new OrganizationServiceListKubernetesContainers1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesContainersResponse
}
catch (ApiException<OrganizationServiceListKubernetesContainers1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesContainers1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesContainers1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesContainersResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesContainersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesContainers1Error](src/Akuity/Errors/OrganizationServiceListKubernetesContainers1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse&gt; OrganizationServiceListKubernetesDeprecatedApIs(OrganizationServiceListKubernetesDeprecatedApIsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesDeprecatedApIs(
        new OrganizationServiceListKubernetesDeprecatedApIsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse
}
catch (ApiException<OrganizationServiceListKubernetesDeprecatedApIsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesDeprecatedApIsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesDeprecatedApIsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesDeprecatedApIsError](src/Akuity/Errors/OrganizationServiceListKubernetesDeprecatedApIsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceListKubernetesDeprecatedApIsToCsv(OrganizationServiceListKubernetesDeprecatedApIsToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesDeprecatedApIsToCsv(
        new OrganizationServiceListKubernetesDeprecatedApIsToCsvRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceListKubernetesDeprecatedApIsToCsvError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesDeprecatedApIsToCsvRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesDeprecatedApIsToCsvRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesDeprecatedApIsToCsvError](src/Akuity/Errors/OrganizationServiceListKubernetesDeprecatedApIsToCsvError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceListKubernetesDeprecatedApIsToCsv1(OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesDeprecatedApIsToCsv1(
        new OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceListKubernetesDeprecatedApIsToCsv1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesDeprecatedApIsToCsv1Error](src/Akuity/Errors/OrganizationServiceListKubernetesDeprecatedApIsToCsv1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse&gt; OrganizationServiceListKubernetesDeprecatedApIs1(OrganizationServiceListKubernetesDeprecatedApIs1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesDeprecatedApIs1(
        new OrganizationServiceListKubernetesDeprecatedApIs1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse
}
catch (ApiException<OrganizationServiceListKubernetesDeprecatedApIs1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesDeprecatedApIs1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesDeprecatedApIs1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesDeprecatedApIs1Error](src/Akuity/Errors/OrganizationServiceListKubernetesDeprecatedApIs1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesEnabledClustersResponse&gt; OrganizationServiceListKubernetesEnabledClusters(OrganizationServiceListKubernetesEnabledClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesEnabledClusters(
        new OrganizationServiceListKubernetesEnabledClustersRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesEnabledClustersResponse
}
catch (ApiException<OrganizationServiceListKubernetesEnabledClustersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesEnabledClustersRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesEnabledClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesEnabledClustersResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesEnabledClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesEnabledClustersError](src/Akuity/Errors/OrganizationServiceListKubernetesEnabledClustersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesEnabledClustersResponse&gt; OrganizationServiceListKubernetesEnabledClusters1(OrganizationServiceListKubernetesEnabledClusters1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesEnabledClusters1(
        new OrganizationServiceListKubernetesEnabledClusters1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesEnabledClustersResponse
}
catch (ApiException<OrganizationServiceListKubernetesEnabledClusters1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesEnabledClusters1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesEnabledClusters1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesEnabledClustersResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesEnabledClustersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesEnabledClusters1Error](src/Akuity/Errors/OrganizationServiceListKubernetesEnabledClusters1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesImagesResponse&gt; OrganizationServiceListKubernetesImages(OrganizationServiceListKubernetesImagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesImages(
        new OrganizationServiceListKubernetesImagesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesImagesResponse
}
catch (ApiException<OrganizationServiceListKubernetesImagesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesImagesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesImagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesImagesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesImagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesImagesError](src/Akuity/Errors/OrganizationServiceListKubernetesImagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceListKubernetesImagesToCsv(OrganizationServiceListKubernetesImagesToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesImagesToCsv(
        new OrganizationServiceListKubernetesImagesToCsvRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceListKubernetesImagesToCsvError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesImagesToCsvRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesImagesToCsvRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesImagesToCsvError](src/Akuity/Errors/OrganizationServiceListKubernetesImagesToCsvError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceListKubernetesImagesToCsv1(OrganizationServiceListKubernetesImagesToCsv1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesImagesToCsv1(
        new OrganizationServiceListKubernetesImagesToCsv1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceListKubernetesImagesToCsv1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesImagesToCsv1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesImagesToCsv1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesImagesToCsv1Error](src/Akuity/Errors/OrganizationServiceListKubernetesImagesToCsv1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesImagesResponse&gt; OrganizationServiceListKubernetesImages1(OrganizationServiceListKubernetesImages1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesImages1(
        new OrganizationServiceListKubernetesImages1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesImagesResponse
}
catch (ApiException<OrganizationServiceListKubernetesImages1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesImages1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesImages1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesImagesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesImagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesImages1Error](src/Akuity/Errors/OrganizationServiceListKubernetesImages1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesNamespacesResponse&gt; OrganizationServiceListKubernetesNamespaces(OrganizationServiceListKubernetesNamespacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesNamespaces(
        new OrganizationServiceListKubernetesNamespacesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesNamespacesResponse
}
catch (ApiException<OrganizationServiceListKubernetesNamespacesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesNamespacesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNamespacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesNamespacesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesNamespacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesNamespacesError](src/Akuity/Errors/OrganizationServiceListKubernetesNamespacesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse&gt; OrganizationServiceListKubernetesNamespacesDetails(OrganizationServiceListKubernetesNamespacesDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesNamespacesDetails(
        new OrganizationServiceListKubernetesNamespacesDetailsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse
}
catch (ApiException<OrganizationServiceListKubernetesNamespacesDetailsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesNamespacesDetailsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNamespacesDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesNamespacesDetailsError](src/Akuity/Errors/OrganizationServiceListKubernetesNamespacesDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse&gt; OrganizationServiceListKubernetesNamespacesDetails1(OrganizationServiceListKubernetesNamespacesDetails1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesNamespacesDetails1(
        new OrganizationServiceListKubernetesNamespacesDetails1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse
}
catch (ApiException<OrganizationServiceListKubernetesNamespacesDetails1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesNamespacesDetails1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNamespacesDetails1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesNamespacesDetails1Error](src/Akuity/Errors/OrganizationServiceListKubernetesNamespacesDetails1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesNamespacesResponse&gt; OrganizationServiceListKubernetesNamespaces1(OrganizationServiceListKubernetesNamespaces1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesNamespaces1(
        new OrganizationServiceListKubernetesNamespaces1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesNamespacesResponse
}
catch (ApiException<OrganizationServiceListKubernetesNamespaces1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesNamespaces1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNamespaces1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesNamespacesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesNamespacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesNamespaces1Error](src/Akuity/Errors/OrganizationServiceListKubernetesNamespaces1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesNodesResponse&gt; OrganizationServiceListKubernetesNodes(OrganizationServiceListKubernetesNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesNodes(
        new OrganizationServiceListKubernetesNodesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesNodesResponse
}
catch (ApiException<OrganizationServiceListKubernetesNodesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesNodesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNodesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesNodesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesNodesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesNodesError](src/Akuity/Errors/OrganizationServiceListKubernetesNodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesNodesResponse&gt; OrganizationServiceListKubernetesNodes1(OrganizationServiceListKubernetesNodes1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesNodes1(
        new OrganizationServiceListKubernetesNodes1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesNodesResponse
}
catch (ApiException<OrganizationServiceListKubernetesNodes1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesNodes1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesNodes1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesNodesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesNodesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesNodes1Error](src/Akuity/Errors/OrganizationServiceListKubernetesNodes1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesPodsResponse&gt; OrganizationServiceListKubernetesPods(OrganizationServiceListKubernetesPodsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesPods(
        new OrganizationServiceListKubernetesPodsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesPodsResponse
}
catch (ApiException<OrganizationServiceListKubernetesPodsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesPodsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesPodsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesPodsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesPodsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesPodsError](src/Akuity/Errors/OrganizationServiceListKubernetesPodsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesPodsResponse&gt; OrganizationServiceListKubernetesPods1(OrganizationServiceListKubernetesPods1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesPods1(
        new OrganizationServiceListKubernetesPods1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesPodsResponse
}
catch (ApiException<OrganizationServiceListKubernetesPods1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesPods1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesPods1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesPodsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesPodsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesPods1Error](src/Akuity/Errors/OrganizationServiceListKubernetesPods1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesResourceTypesResponse&gt; OrganizationServiceListKubernetesResourceTypes(OrganizationServiceListKubernetesResourceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesResourceTypes(
        new OrganizationServiceListKubernetesResourceTypesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesResourceTypesResponse
}
catch (ApiException<OrganizationServiceListKubernetesResourceTypesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesResourceTypesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesResourceTypesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesResourceTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesResourceTypesError](src/Akuity/Errors/OrganizationServiceListKubernetesResourceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesResourceTypesResponse&gt; OrganizationServiceListKubernetesResourceTypes1(OrganizationServiceListKubernetesResourceTypes1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesResourceTypes1(
        new OrganizationServiceListKubernetesResourceTypes1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesResourceTypesResponse
}
catch (ApiException<OrganizationServiceListKubernetesResourceTypes1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesResourceTypes1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourceTypes1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesResourceTypesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesResourceTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesResourceTypes1Error](src/Akuity/Errors/OrganizationServiceListKubernetesResourceTypes1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesResourcesResponse&gt; OrganizationServiceListKubernetesResources(OrganizationServiceListKubernetesResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesResources(
        new OrganizationServiceListKubernetesResourcesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesResourcesResponse
}
catch (ApiException<OrganizationServiceListKubernetesResourcesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesResourcesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesResourcesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesResourcesError](src/Akuity/Errors/OrganizationServiceListKubernetesResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceListKubernetesResourcesToCsv(OrganizationServiceListKubernetesResourcesToCsvRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesResourcesToCsv(
        new OrganizationServiceListKubernetesResourcesToCsvRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceListKubernetesResourcesToCsvError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesResourcesToCsvRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourcesToCsvRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesResourcesToCsvError](src/Akuity/Errors/OrganizationServiceListKubernetesResourcesToCsvError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; OrganizationServiceListKubernetesResourcesToCsv1(OrganizationServiceListKubernetesResourcesToCsv1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesResourcesToCsv1(
        new OrganizationServiceListKubernetesResourcesToCsv1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<OrganizationServiceListKubernetesResourcesToCsv1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesResourcesToCsv1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResourcesToCsv1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesResourcesToCsv1Error](src/Akuity/Errors/OrganizationServiceListKubernetesResourcesToCsv1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesResourcesResponse&gt; OrganizationServiceListKubernetesResources1(OrganizationServiceListKubernetesResources1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesResources1(
        new OrganizationServiceListKubernetesResources1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesResourcesResponse
}
catch (ApiException<OrganizationServiceListKubernetesResources1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesResources1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesResources1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesResourcesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesResources1Error](src/Akuity/Errors/OrganizationServiceListKubernetesResources1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesTimelineEventsResponse&gt; OrganizationServiceListKubernetesTimelineEvents(OrganizationServiceListKubernetesTimelineEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesTimelineEvents(
        new OrganizationServiceListKubernetesTimelineEventsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesTimelineEventsResponse
}
catch (ApiException<OrganizationServiceListKubernetesTimelineEventsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesTimelineEventsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesTimelineEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesTimelineEventsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesTimelineEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesTimelineEventsError](src/Akuity/Errors/OrganizationServiceListKubernetesTimelineEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesTimelineEventsResponse&gt; OrganizationServiceListKubernetesTimelineEvents1(OrganizationServiceListKubernetesTimelineEvents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesTimelineEvents1(
        new OrganizationServiceListKubernetesTimelineEvents1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesTimelineEventsResponse
}
catch (ApiException<OrganizationServiceListKubernetesTimelineEvents1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesTimelineEvents1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesTimelineEvents1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesTimelineEventsResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesTimelineEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesTimelineEvents1Error](src/Akuity/Errors/OrganizationServiceListKubernetesTimelineEvents1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesTimelineResourcesResponse&gt; OrganizationServiceListKubernetesTimelineResources(OrganizationServiceListKubernetesTimelineResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesTimelineResources(
        new OrganizationServiceListKubernetesTimelineResourcesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesTimelineResourcesResponse
}
catch (ApiException<OrganizationServiceListKubernetesTimelineResourcesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesTimelineResourcesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesTimelineResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesTimelineResourcesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesTimelineResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesTimelineResourcesError](src/Akuity/Errors/OrganizationServiceListKubernetesTimelineResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListKubernetesTimelineResourcesResponse&gt; OrganizationServiceListKubernetesTimelineResources1(OrganizationServiceListKubernetesTimelineResources1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListKubernetesTimelineResources1(
        new OrganizationServiceListKubernetesTimelineResources1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListKubernetesTimelineResourcesResponse
}
catch (ApiException<OrganizationServiceListKubernetesTimelineResources1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListKubernetesTimelineResources1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceListKubernetesTimelineResources1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListKubernetesTimelineResourcesResponse](src/Akuity/Models/AkuityOrganizationV1ListKubernetesTimelineResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListKubernetesTimelineResources1Error](src/Akuity/Errors/OrganizationServiceListKubernetesTimelineResources1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListNotificationConfigsResponse&gt; OrganizationServiceListNotificationConfigs(OrganizationServiceListNotificationConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListNotificationConfigs(
        new OrganizationServiceListNotificationConfigsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListNotificationConfigsResponse
}
catch (ApiException<OrganizationServiceListNotificationConfigsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListNotificationConfigsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListNotificationConfigsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListNotificationConfigsResponse](src/Akuity/Models/AkuityOrganizationV1ListNotificationConfigsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListNotificationConfigsError](src/Akuity/Errors/OrganizationServiceListNotificationConfigsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListNotificationDeliveryHistoryResponse&gt; OrganizationServiceListNotificationDeliveryHistory(OrganizationServiceListNotificationDeliveryHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListNotificationDeliveryHistory(
        new OrganizationServiceListNotificationDeliveryHistoryRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListNotificationDeliveryHistoryResponse
}
catch (ApiException<OrganizationServiceListNotificationDeliveryHistoryError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListNotificationDeliveryHistoryRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListNotificationDeliveryHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListNotificationDeliveryHistoryResponse](src/Akuity/Models/AkuityOrganizationV1ListNotificationDeliveryHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListNotificationDeliveryHistoryError](src/Akuity/Errors/OrganizationServiceListNotificationDeliveryHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListOrganizationApiKeysResponse&gt; OrganizationServiceListOrganizationApiKeys(OrganizationServiceListOrganizationApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListOrganizationApiKeys(
        new OrganizationServiceListOrganizationApiKeysRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListOrganizationApiKeysResponse
}
catch (ApiException<OrganizationServiceListOrganizationApiKeysError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListOrganizationApiKeysRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListOrganizationApiKeysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListOrganizationApiKeysResponse](src/Akuity/Models/AkuityOrganizationV1ListOrganizationApiKeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListOrganizationApiKeysError](src/Akuity/Errors/OrganizationServiceListOrganizationApiKeysError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListOrganizationDomainsResponse&gt; OrganizationServiceListOrganizationDomains(OrganizationServiceListOrganizationDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListOrganizationDomains(
        new OrganizationServiceListOrganizationDomainsRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListOrganizationDomainsResponse
}
catch (ApiException<OrganizationServiceListOrganizationDomainsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListOrganizationDomainsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListOrganizationDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListOrganizationDomainsResponse](src/Akuity/Models/AkuityOrganizationV1ListOrganizationDomainsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListOrganizationDomainsError](src/Akuity/Errors/OrganizationServiceListOrganizationDomainsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListOrganizationInviteesResponse&gt; OrganizationServiceListOrganizationInvitees(OrganizationServiceListOrganizationInviteesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListOrganizationInvitees(
        new OrganizationServiceListOrganizationInviteesRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListOrganizationInviteesResponse
}
catch (ApiException<OrganizationServiceListOrganizationInviteesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListOrganizationInviteesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListOrganizationInviteesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListOrganizationInviteesResponse](src/Akuity/Models/AkuityOrganizationV1ListOrganizationInviteesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListOrganizationInviteesError](src/Akuity/Errors/OrganizationServiceListOrganizationInviteesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListOrganizationMembersResponse&gt; OrganizationServiceListOrganizationMembers(OrganizationServiceListOrganizationMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListOrganizationMembers(
        new OrganizationServiceListOrganizationMembersRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListOrganizationMembersResponse
}
catch (ApiException<OrganizationServiceListOrganizationMembersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListOrganizationMembersRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListOrganizationMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListOrganizationMembersResponse](src/Akuity/Models/AkuityOrganizationV1ListOrganizationMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListOrganizationMembersError](src/Akuity/Errors/OrganizationServiceListOrganizationMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListTeamMembersResponse&gt; OrganizationServiceListTeamMembers(OrganizationServiceListTeamMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListTeamMembers(
        new OrganizationServiceListTeamMembersRequest
        {
            OrganizationId = "some example string",
            TeamName = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListTeamMembersResponse
}
catch (ApiException<OrganizationServiceListTeamMembersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListTeamMembersRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListTeamMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListTeamMembersResponse](src/Akuity/Models/AkuityOrganizationV1ListTeamMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListTeamMembersError](src/Akuity/Errors/OrganizationServiceListTeamMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListTeamsResponse&gt; OrganizationServiceListTeams(OrganizationServiceListTeamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListTeams(new OrganizationServiceListTeamsRequest
    {
        OrganizationId = "some example string",
    });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListTeamsResponse
}
catch (ApiException<OrganizationServiceListTeamsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListTeamsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListTeamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListTeamsResponse](src/Akuity/Models/AkuityOrganizationV1ListTeamsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListTeamsError](src/Akuity/Errors/OrganizationServiceListTeamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListUsersMfaStatusResponse&gt; OrganizationServiceListUsersMfaStatus(OrganizationServiceListUsersMfaStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListUsersMfaStatus(
        new OrganizationServiceListUsersMfaStatusRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListUsersMfaStatusResponse
}
catch (ApiException<OrganizationServiceListUsersMfaStatusError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListUsersMfaStatusRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListUsersMfaStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListUsersMfaStatusResponse](src/Akuity/Models/AkuityOrganizationV1ListUsersMfaStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListUsersMfaStatusError](src/Akuity/Errors/OrganizationServiceListUsersMfaStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListWorkspaceApiKeysResponse&gt; OrganizationServiceListWorkspaceApiKeys(OrganizationServiceListWorkspaceApiKeysRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListWorkspaceApiKeys(
        new OrganizationServiceListWorkspaceApiKeysRequest
        {
            Id = "some example string",
            WorkspaceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListWorkspaceApiKeysResponse
}
catch (ApiException<OrganizationServiceListWorkspaceApiKeysError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListWorkspaceApiKeysRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListWorkspaceApiKeysRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListWorkspaceApiKeysResponse](src/Akuity/Models/AkuityOrganizationV1ListWorkspaceApiKeysResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListWorkspaceApiKeysError](src/Akuity/Errors/OrganizationServiceListWorkspaceApiKeysError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListWorkspaceCustomRolesResponse&gt; OrganizationServiceListWorkspaceCustomRoles(OrganizationServiceListWorkspaceCustomRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListWorkspaceCustomRoles(
        new OrganizationServiceListWorkspaceCustomRolesRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListWorkspaceCustomRolesResponse
}
catch (ApiException<OrganizationServiceListWorkspaceCustomRolesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListWorkspaceCustomRolesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListWorkspaceCustomRolesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListWorkspaceCustomRolesResponse](src/Akuity/Models/AkuityOrganizationV1ListWorkspaceCustomRolesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListWorkspaceCustomRolesError](src/Akuity/Errors/OrganizationServiceListWorkspaceCustomRolesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListWorkspaceMembersResponse&gt; OrganizationServiceListWorkspaceMembers(OrganizationServiceListWorkspaceMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListWorkspaceMembers(
        new OrganizationServiceListWorkspaceMembersRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListWorkspaceMembersResponse
}
catch (ApiException<OrganizationServiceListWorkspaceMembersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListWorkspaceMembersRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListWorkspaceMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListWorkspaceMembersResponse](src/Akuity/Models/AkuityOrganizationV1ListWorkspaceMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListWorkspaceMembersError](src/Akuity/Errors/OrganizationServiceListWorkspaceMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ListWorkspacesResponse&gt; OrganizationServiceListWorkspaces(OrganizationServiceListWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceListWorkspaces(
        new OrganizationServiceListWorkspacesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1ListWorkspacesResponse
}
catch (ApiException<OrganizationServiceListWorkspacesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceListWorkspacesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceListWorkspacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ListWorkspacesResponse](src/Akuity/Models/AkuityOrganizationV1ListWorkspacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceListWorkspacesError](src/Akuity/Errors/OrganizationServiceListWorkspacesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServicePingNotificationConfig(OrganizationServicePingNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServicePingNotificationConfig(
        new OrganizationServicePingNotificationConfigRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1PingNotificationConfigRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServicePingNotificationConfigError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServicePingNotificationConfigRequest](src/Akuity/Requests/OrganizationService/OrganizationServicePingNotificationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServicePingNotificationConfigError](src/Akuity/Errors/OrganizationServicePingNotificationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceRedeliverNotification(OrganizationServiceRedeliverNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceRedeliverNotification(
        new OrganizationServiceRedeliverNotificationRequest
        {
            OrganizationId = "some example string",
            ConfigId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1RedeliverNotificationRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceRedeliverNotificationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceRedeliverNotificationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceRedeliverNotificationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceRedeliverNotificationError](src/Akuity/Errors/OrganizationServiceRedeliverNotificationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceRejectOrganization(OrganizationServiceRejectOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceRejectOrganization(
        new OrganizationServiceRejectOrganizationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceRejectOrganizationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceRejectOrganizationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceRejectOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceRejectOrganizationError](src/Akuity/Errors/OrganizationServiceRejectOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceRemoveOrganizationMember(OrganizationServiceRemoveOrganizationMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceRemoveOrganizationMember(
        new OrganizationServiceRemoveOrganizationMemberRequest
        {
            Id = "some example string",
            MemberId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceRemoveOrganizationMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceRemoveOrganizationMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceRemoveOrganizationMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceRemoveOrganizationMemberError](src/Akuity/Errors/OrganizationServiceRemoveOrganizationMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceRemoveTeamMember(OrganizationServiceRemoveTeamMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceRemoveTeamMember(
        new OrganizationServiceRemoveTeamMemberRequest
        {
            OrganizationId = "some example string",
            TeamName = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceRemoveTeamMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceRemoveTeamMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceRemoveTeamMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceRemoveTeamMemberError](src/Akuity/Errors/OrganizationServiceRemoveTeamMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceRemoveWorkspaceMember(OrganizationServiceRemoveWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceRemoveWorkspaceMember(
        new OrganizationServiceRemoveWorkspaceMemberRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceRemoveWorkspaceMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceRemoveWorkspaceMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceRemoveWorkspaceMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceRemoveWorkspaceMemberError](src/Akuity/Errors/OrganizationServiceRemoveWorkspaceMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceRequestMfaReset(OrganizationServiceRequestMfaResetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceRequestMfaReset(
        new OrganizationServiceRequestMfaResetRequest
        {
            OrganizationId = "some example string",
            Email = "some example string",
            Body = new AkuityOrganizationV1RequestMfaResetRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceRequestMfaResetError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceRequestMfaResetRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceRequestMfaResetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceRequestMfaResetError](src/Akuity/Errors/OrganizationServiceRequestMfaResetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceResolveIncidents(OrganizationServiceResolveIncidentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceResolveIncidents(
        new OrganizationServiceResolveIncidentsRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1ResolveIncidentsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceResolveIncidentsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceResolveIncidentsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceResolveIncidentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceResolveIncidentsError](src/Akuity/Errors/OrganizationServiceResolveIncidentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceResolveIncidents1(OrganizationServiceResolveIncidents1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceResolveIncidents1(
        new OrganizationServiceResolveIncidents1Request
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1ResolveIncidentsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceResolveIncidents1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceResolveIncidents1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceResolveIncidents1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceResolveIncidents1Error](src/Akuity/Errors/OrganizationServiceResolveIncidents1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse&gt; OrganizationServiceResolveKubernetesAssistantConversation(OrganizationServiceResolveKubernetesAssistantConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceResolveKubernetesAssistantConversation(
        new OrganizationServiceResolveKubernetesAssistantConversationRequest
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
            Body = new AkuityOrganizationV1ResolveKubernetesAssistantConversationRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse
}
catch (ApiException<OrganizationServiceResolveKubernetesAssistantConversationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceResolveKubernetesAssistantConversationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceResolveKubernetesAssistantConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse](src/Akuity/Models/AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceResolveKubernetesAssistantConversationError](src/Akuity/Errors/OrganizationServiceResolveKubernetesAssistantConversationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse&gt; OrganizationServiceResolveKubernetesAssistantConversation1(OrganizationServiceResolveKubernetesAssistantConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceResolveKubernetesAssistantConversation1(
        new OrganizationServiceResolveKubernetesAssistantConversation1Request
        {
            OrganizationId = "some example string",
            ResourceId = "some example string",
            Body = new AkuityOrganizationV1ResolveKubernetesAssistantConversationRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse
}
catch (ApiException<OrganizationServiceResolveKubernetesAssistantConversation1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceResolveKubernetesAssistantConversation1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceResolveKubernetesAssistantConversation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse](src/Akuity/Models/AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceResolveKubernetesAssistantConversation1Error](src/Akuity/Errors/OrganizationServiceResolveKubernetesAssistantConversation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceSetAiToolApprovalStatus(OrganizationServiceSetAiToolApprovalStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceSetAiToolApprovalStatus(
        new OrganizationServiceSetAiToolApprovalStatusRequest
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            ToolCallId = "some example string",
            Body = new AkuityOrganizationV1SetAiToolApprovalStatusRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceSetAiToolApprovalStatusError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceSetAiToolApprovalStatusRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceSetAiToolApprovalStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceSetAiToolApprovalStatusError](src/Akuity/Errors/OrganizationServiceSetAiToolApprovalStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceSetAiToolApprovalStatus1(OrganizationServiceSetAiToolApprovalStatus1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceSetAiToolApprovalStatus1(
        new OrganizationServiceSetAiToolApprovalStatus1Request
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            ToolCallId = "some example string",
            Body = new AkuityOrganizationV1SetAiToolApprovalStatusRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceSetAiToolApprovalStatus1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceSetAiToolApprovalStatus1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceSetAiToolApprovalStatus1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceSetAiToolApprovalStatus1Error](src/Akuity/Errors/OrganizationServiceSetAiToolApprovalStatus1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ShareAiConversationResponse&gt; OrganizationServiceShareAiConversation(OrganizationServiceShareAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceShareAiConversation(
        new OrganizationServiceShareAiConversationRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1ShareAiConversationRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ShareAiConversationResponse
}
catch (ApiException<OrganizationServiceShareAiConversationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceShareAiConversationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceShareAiConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ShareAiConversationResponse](src/Akuity/Models/AkuityOrganizationV1ShareAiConversationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceShareAiConversationError](src/Akuity/Errors/OrganizationServiceShareAiConversationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1ShareAiConversationResponse&gt; OrganizationServiceShareAiConversation1(OrganizationServiceShareAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceShareAiConversation1(
        new OrganizationServiceShareAiConversation1Request
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1ShareAiConversationRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1ShareAiConversationResponse
}
catch (ApiException<OrganizationServiceShareAiConversation1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceShareAiConversation1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceShareAiConversation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1ShareAiConversationResponse](src/Akuity/Models/AkuityOrganizationV1ShareAiConversationResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceShareAiConversation1Error](src/Akuity/Errors/OrganizationServiceShareAiConversation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse&gt; OrganizationServiceSpotlightSearchKubernetesResources(OrganizationServiceSpotlightSearchKubernetesResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceSpotlightSearchKubernetesResources(
        new OrganizationServiceSpotlightSearchKubernetesResourcesRequest { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse
}
catch (ApiException<OrganizationServiceSpotlightSearchKubernetesResourcesError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceSpotlightSearchKubernetesResourcesRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceSpotlightSearchKubernetesResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse](src/Akuity/Models/AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceSpotlightSearchKubernetesResourcesError](src/Akuity/Errors/OrganizationServiceSpotlightSearchKubernetesResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse&gt; OrganizationServiceSpotlightSearchKubernetesResources1(OrganizationServiceSpotlightSearchKubernetesResources1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceSpotlightSearchKubernetesResources1(
        new OrganizationServiceSpotlightSearchKubernetesResources1Request { OrganizationId = "some example string" });
    // TODO: Handle 'response' of type AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse
}
catch (ApiException<OrganizationServiceSpotlightSearchKubernetesResources1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceSpotlightSearchKubernetesResources1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceSpotlightSearchKubernetesResources1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse](src/Akuity/Models/AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceSpotlightSearchKubernetesResources1Error](src/Akuity/Errors/OrganizationServiceSpotlightSearchKubernetesResources1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceSuspendAiConversation(OrganizationServiceSuspendAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceSuspendAiConversation(
        new OrganizationServiceSuspendAiConversationRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1SuspendAiConversationRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceSuspendAiConversationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceSuspendAiConversationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceSuspendAiConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceSuspendAiConversationError](src/Akuity/Errors/OrganizationServiceSuspendAiConversationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceSuspendAiConversation1(OrganizationServiceSuspendAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceSuspendAiConversation1(
        new OrganizationServiceSuspendAiConversation1Request
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1SuspendAiConversationRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceSuspendAiConversation1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceSuspendAiConversation1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceSuspendAiConversation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceSuspendAiConversation1Error](src/Akuity/Errors/OrganizationServiceSuspendAiConversation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUninviteOrganizationMember(OrganizationServiceUninviteOrganizationMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUninviteOrganizationMember(
        new OrganizationServiceUninviteOrganizationMemberRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1UninviteOrganizationMemberRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUninviteOrganizationMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUninviteOrganizationMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUninviteOrganizationMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUninviteOrganizationMemberError](src/Akuity/Errors/OrganizationServiceUninviteOrganizationMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUnshareAiConversation(OrganizationServiceUnshareAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUnshareAiConversation(
        new OrganizationServiceUnshareAiConversationRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UnshareAiConversationRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUnshareAiConversationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUnshareAiConversationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUnshareAiConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUnshareAiConversationError](src/Akuity/Errors/OrganizationServiceUnshareAiConversationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUnshareAiConversation1(OrganizationServiceUnshareAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUnshareAiConversation1(
        new OrganizationServiceUnshareAiConversation1Request
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UnshareAiConversationRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUnshareAiConversation1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUnshareAiConversation1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceUnshareAiConversation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUnshareAiConversation1Error](src/Akuity/Errors/OrganizationServiceUnshareAiConversation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateAiConversation(OrganizationServiceUpdateAiConversationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateAiConversation(
        new OrganizationServiceUpdateAiConversationRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateAiConversationRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateAiConversationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateAiConversationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiConversationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateAiConversationError](src/Akuity/Errors/OrganizationServiceUpdateAiConversationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateAiConversationFeedback(OrganizationServiceUpdateAiConversationFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateAiConversationFeedback(
        new OrganizationServiceUpdateAiConversationFeedbackRequest
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            Body = new AkuityOrganizationV1UpdateAiConversationFeedbackRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateAiConversationFeedbackError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateAiConversationFeedbackRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiConversationFeedbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateAiConversationFeedbackError](src/Akuity/Errors/OrganizationServiceUpdateAiConversationFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateAiConversationFeedback1(OrganizationServiceUpdateAiConversationFeedback1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateAiConversationFeedback1(
        new OrganizationServiceUpdateAiConversationFeedback1Request
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            Body = new AkuityOrganizationV1UpdateAiConversationFeedbackRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateAiConversationFeedback1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateAiConversationFeedback1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiConversationFeedback1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateAiConversationFeedback1Error](src/Akuity/Errors/OrganizationServiceUpdateAiConversationFeedback1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateAiConversation1(OrganizationServiceUpdateAiConversation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateAiConversation1(
        new OrganizationServiceUpdateAiConversation1Request
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateAiConversationRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateAiConversation1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateAiConversation1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiConversation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateAiConversation1Error](src/Akuity/Errors/OrganizationServiceUpdateAiConversation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateAiMessageFeedback(OrganizationServiceUpdateAiMessageFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateAiMessageFeedback(
        new OrganizationServiceUpdateAiMessageFeedbackRequest
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            Body = new AkuityOrganizationV1UpdateAiMessageFeedbackRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateAiMessageFeedbackError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateAiMessageFeedbackRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiMessageFeedbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateAiMessageFeedbackError](src/Akuity/Errors/OrganizationServiceUpdateAiMessageFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateAiMessageFeedback1(OrganizationServiceUpdateAiMessageFeedback1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateAiMessageFeedback1(
        new OrganizationServiceUpdateAiMessageFeedback1Request
        {
            OrganizationId = "some example string",
            ConversationId = "some example string",
            Body = new AkuityOrganizationV1UpdateAiMessageFeedbackRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateAiMessageFeedback1Error> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateAiMessageFeedback1Request](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateAiMessageFeedback1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateAiMessageFeedback1Error](src/Akuity/Errors/OrganizationServiceUpdateAiMessageFeedback1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateArgocdInstancesQuota(OrganizationServiceUpdateArgocdInstancesQuotaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateArgocdInstancesQuota(
        new OrganizationServiceUpdateArgocdInstancesQuotaRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1UpdateArgocdInstancesQuotaRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateArgocdInstancesQuotaError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateArgocdInstancesQuotaRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateArgocdInstancesQuotaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateArgocdInstancesQuotaError](src/Akuity/Errors/OrganizationServiceUpdateArgocdInstancesQuotaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateBillingDetails(OrganizationServiceUpdateBillingDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateBillingDetails(
        new OrganizationServiceUpdateBillingDetailsRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateBillingDetailsRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateBillingDetailsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateBillingDetailsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateBillingDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateBillingDetailsError](src/Akuity/Errors/OrganizationServiceUpdateBillingDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1UpdateCustomRoleResponse&gt; OrganizationServiceUpdateCustomRole(OrganizationServiceUpdateCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateCustomRole(
        new OrganizationServiceUpdateCustomRoleRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateCustomRoleRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1UpdateCustomRoleResponse
}
catch (ApiException<OrganizationServiceUpdateCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateCustomRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1UpdateCustomRoleResponse](src/Akuity/Models/AkuityOrganizationV1UpdateCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateCustomRoleError](src/Akuity/Errors/OrganizationServiceUpdateCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateKargoInstancesQuota(OrganizationServiceUpdateKargoInstancesQuotaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateKargoInstancesQuota(
        new OrganizationServiceUpdateKargoInstancesQuotaRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1UpdateKargoInstancesQuotaRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateKargoInstancesQuotaError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateKargoInstancesQuotaRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateKargoInstancesQuotaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateKargoInstancesQuotaError](src/Akuity/Errors/OrganizationServiceUpdateKargoInstancesQuotaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1UpdateNotificationConfigResponse&gt; OrganizationServiceUpdateNotificationConfig(OrganizationServiceUpdateNotificationConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateNotificationConfig(
        new OrganizationServiceUpdateNotificationConfigRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateNotificationConfigRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1UpdateNotificationConfigResponse
}
catch (ApiException<OrganizationServiceUpdateNotificationConfigError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateNotificationConfigRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateNotificationConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1UpdateNotificationConfigResponse](src/Akuity/Models/AkuityOrganizationV1UpdateNotificationConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateNotificationConfigError](src/Akuity/Errors/OrganizationServiceUpdateNotificationConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateOidcMap(OrganizationServiceUpdateOidcMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateOidcMap(
        new OrganizationServiceUpdateOidcMapRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateOidcMapRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateOidcMapError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateOidcMapRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateOidcMapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateOidcMapError](src/Akuity/Errors/OrganizationServiceUpdateOidcMapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateOrganization(OrganizationServiceUpdateOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateOrganization(
        new OrganizationServiceUpdateOrganizationRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateOrganizationRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateOrganizationError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateOrganizationRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateOrganizationError](src/Akuity/Errors/OrganizationServiceUpdateOrganizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateOrganizationMemberRole(OrganizationServiceUpdateOrganizationMemberRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateOrganizationMemberRole(
        new OrganizationServiceUpdateOrganizationMemberRoleRequest
        {
            Id = "some example string",
            MemberId = "some example string",
            Body = new AkuityOrganizationV1UpdateOrganizationMemberRoleRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateOrganizationMemberRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateOrganizationMemberRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateOrganizationMemberRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateOrganizationMemberRoleError](src/Akuity/Errors/OrganizationServiceUpdateOrganizationMemberRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateSubscription(OrganizationServiceUpdateSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateSubscription(
        new OrganizationServiceUpdateSubscriptionRequest
        {
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateSubscriptionRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateSubscriptionError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateSubscriptionRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateSubscriptionError](src/Akuity/Errors/OrganizationServiceUpdateSubscriptionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1UpdateTeamResponse&gt; OrganizationServiceUpdateTeam(OrganizationServiceUpdateTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateTeam(
        new OrganizationServiceUpdateTeamRequest
        {
            OrganizationId = "some example string",
            Name = "some example string",
            Body = new AkuityOrganizationV1UpdateTeamRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1UpdateTeamResponse
}
catch (ApiException<OrganizationServiceUpdateTeamError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateTeamRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateTeamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1UpdateTeamResponse](src/Akuity/Models/AkuityOrganizationV1UpdateTeamResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateTeamError](src/Akuity/Errors/OrganizationServiceUpdateTeamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OrganizationServiceUpdateTeamOidcMap(OrganizationServiceUpdateTeamOidcMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateTeamOidcMap(
        new OrganizationServiceUpdateTeamOidcMapRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1UpdateTeamOidcMapRequest(),
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OrganizationServiceUpdateTeamOidcMapError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateTeamOidcMapRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateTeamOidcMapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateTeamOidcMapError](src/Akuity/Errors/OrganizationServiceUpdateTeamOidcMapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1UpdateWorkspaceResponse&gt; OrganizationServiceUpdateWorkspace(OrganizationServiceUpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateWorkspace(
        new OrganizationServiceUpdateWorkspaceRequest
        {
            OrganizationId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateWorkspaceRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1UpdateWorkspaceResponse
}
catch (ApiException<OrganizationServiceUpdateWorkspaceError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateWorkspaceRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateWorkspaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1UpdateWorkspaceResponse](src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateWorkspaceError](src/Akuity/Errors/OrganizationServiceUpdateWorkspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse&gt; OrganizationServiceUpdateWorkspaceCustomRole(OrganizationServiceUpdateWorkspaceCustomRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateWorkspaceCustomRole(
        new OrganizationServiceUpdateWorkspaceCustomRoleRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateWorkspaceCustomRoleRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse
}
catch (ApiException<OrganizationServiceUpdateWorkspaceCustomRoleError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateWorkspaceCustomRoleRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateWorkspaceCustomRoleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse](src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateWorkspaceCustomRoleError](src/Akuity/Errors/OrganizationServiceUpdateWorkspaceCustomRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1UpdateWorkspaceMemberResponse&gt; OrganizationServiceUpdateWorkspaceMember(OrganizationServiceUpdateWorkspaceMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateWorkspaceMember(
        new OrganizationServiceUpdateWorkspaceMemberRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Id = "some example string",
            Body = new AkuityOrganizationV1UpdateWorkspaceMemberRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1UpdateWorkspaceMemberResponse
}
catch (ApiException<OrganizationServiceUpdateWorkspaceMemberError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateWorkspaceMemberRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateWorkspaceMemberRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1UpdateWorkspaceMemberResponse](src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceMemberResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateWorkspaceMemberError](src/Akuity/Errors/OrganizationServiceUpdateWorkspaceMemberError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1UpdateWorkspaceMembersResponse&gt; OrganizationServiceUpdateWorkspaceMembers(OrganizationServiceUpdateWorkspaceMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceUpdateWorkspaceMembers(
        new OrganizationServiceUpdateWorkspaceMembersRequest
        {
            OrganizationId = "some example string",
            WorkspaceId = "some example string",
            Body = new AkuityOrganizationV1UpdateWorkspaceMembersRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1UpdateWorkspaceMembersResponse
}
catch (ApiException<OrganizationServiceUpdateWorkspaceMembersError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceUpdateWorkspaceMembersRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceUpdateWorkspaceMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1UpdateWorkspaceMembersResponse](src/Akuity/Models/AkuityOrganizationV1UpdateWorkspaceMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceUpdateWorkspaceMembersError](src/Akuity/Errors/OrganizationServiceUpdateWorkspaceMembersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuityOrganizationV1VerifyOrganizationDomainsResponse&gt; OrganizationServiceVerifyOrganizationDomains(OrganizationServiceVerifyOrganizationDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OrganizationService.OrganizationServiceVerifyOrganizationDomains(
        new OrganizationServiceVerifyOrganizationDomainsRequest
        {
            OrganizationId = "some example string",
            Body = new AkuityOrganizationV1VerifyOrganizationDomainsRequest(),
        });
    // TODO: Handle 'response' of type AkuityOrganizationV1VerifyOrganizationDomainsResponse
}
catch (ApiException<OrganizationServiceVerifyOrganizationDomainsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OrganizationServiceVerifyOrganizationDomainsRequest](src/Akuity/Requests/OrganizationService/OrganizationServiceVerifyOrganizationDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuityOrganizationV1VerifyOrganizationDomainsResponse](src/Akuity/Models/AkuityOrganizationV1VerifyOrganizationDomainsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[OrganizationServiceVerifyOrganizationDomainsError](src/Akuity/Errors/OrganizationServiceVerifyOrganizationDomainsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SystemService

> Source: [SystemService](src/Akuity/Api/SystemService.cs)

<details>
<summary><code>Task&lt;AkuitySystemV1GetAgentVersionResponse&gt; SystemServiceGetAgentVersion(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceGetAgentVersion();
    // TODO: Handle 'response' of type AkuitySystemV1GetAgentVersionResponse
}
catch (ApiException<SystemServiceGetAgentVersionError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1GetAgentVersionResponse](src/Akuity/Models/AkuitySystemV1GetAgentVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceGetAgentVersionError](src/Akuity/Errors/SystemServiceGetAgentVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1GetAnnouncementResponse&gt; SystemServiceGetAnnouncement(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceGetAnnouncement();
    // TODO: Handle 'response' of type AkuitySystemV1GetAnnouncementResponse
}
catch (ApiException<SystemServiceGetAnnouncementError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1GetAnnouncementResponse](src/Akuity/Models/AkuitySystemV1GetAnnouncementResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceGetAnnouncementError](src/Akuity/Errors/SystemServiceGetAnnouncementError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1GetArgoCdAgentSizeSpecResponse&gt; SystemServiceGetArgoCdAgentSizeSpec(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceGetArgoCdAgentSizeSpec();
    // TODO: Handle 'response' of type AkuitySystemV1GetArgoCdAgentSizeSpecResponse
}
catch (ApiException<SystemServiceGetArgoCdAgentSizeSpecError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1GetArgoCdAgentSizeSpecResponse](src/Akuity/Models/AkuitySystemV1GetArgoCdAgentSizeSpecResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceGetArgoCdAgentSizeSpecError](src/Akuity/Errors/SystemServiceGetArgoCdAgentSizeSpecError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1GetKargoAgentSizeSpecResponse&gt; SystemServiceGetKargoAgentSizeSpec(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceGetKargoAgentSizeSpec();
    // TODO: Handle 'response' of type AkuitySystemV1GetKargoAgentSizeSpecResponse
}
catch (ApiException<SystemServiceGetKargoAgentSizeSpecError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1GetKargoAgentSizeSpecResponse](src/Akuity/Models/AkuitySystemV1GetKargoAgentSizeSpecResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceGetKargoAgentSizeSpecError](src/Akuity/Errors/SystemServiceGetKargoAgentSizeSpecError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1GetSettingsResponse&gt; SystemServiceGetSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceGetSettings();
    // TODO: Handle 'response' of type AkuitySystemV1GetSettingsResponse
}
catch (ApiException<SystemServiceGetSettingsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1GetSettingsResponse](src/Akuity/Models/AkuitySystemV1GetSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceGetSettingsError](src/Akuity/Errors/SystemServiceGetSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1GetStatusResponse&gt; SystemServiceGetStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceGetStatus();
    // TODO: Handle 'response' of type AkuitySystemV1GetStatusResponse
}
catch (ApiException<SystemServiceGetStatusError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1GetStatusResponse](src/Akuity/Models/AkuitySystemV1GetStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceGetStatusError](src/Akuity/Errors/SystemServiceGetStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1GetVersionResponse&gt; SystemServiceGetVersion(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceGetVersion();
    // TODO: Handle 'response' of type AkuitySystemV1GetVersionResponse
}
catch (ApiException<SystemServiceGetVersionError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1GetVersionResponse](src/Akuity/Models/AkuitySystemV1GetVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceGetVersionError](src/Akuity/Errors/SystemServiceGetVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1ListAgentVersionsResponse&gt; SystemServiceListAgentVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceListAgentVersions();
    // TODO: Handle 'response' of type AkuitySystemV1ListAgentVersionsResponse
}
catch (ApiException<SystemServiceListAgentVersionsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1ListAgentVersionsResponse](src/Akuity/Models/AkuitySystemV1ListAgentVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceListAgentVersionsError](src/Akuity/Errors/SystemServiceListAgentVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1ListArgoCdExtensionsResponse&gt; SystemServiceListArgoCdExtensions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceListArgoCdExtensions();
    // TODO: Handle 'response' of type AkuitySystemV1ListArgoCdExtensionsResponse
}
catch (ApiException<SystemServiceListArgoCdExtensionsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1ListArgoCdExtensionsResponse](src/Akuity/Models/AkuitySystemV1ListArgoCdExtensionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceListArgoCdExtensionsError](src/Akuity/Errors/SystemServiceListArgoCdExtensionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1ListArgoCdImageUpadterVersionsResponse&gt; SystemServiceListArgoCdImageUpadterVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceListArgoCdImageUpadterVersions();
    // TODO: Handle 'response' of type AkuitySystemV1ListArgoCdImageUpadterVersionsResponse
}
catch (ApiException<SystemServiceListArgoCdImageUpadterVersionsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1ListArgoCdImageUpadterVersionsResponse](src/Akuity/Models/AkuitySystemV1ListArgoCdImageUpadterVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceListArgoCdImageUpadterVersionsError](src/Akuity/Errors/SystemServiceListArgoCdImageUpadterVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1ListArgoCdVersionsResponse&gt; SystemServiceListArgoCdVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceListArgoCdVersions();
    // TODO: Handle 'response' of type AkuitySystemV1ListArgoCdVersionsResponse
}
catch (ApiException<SystemServiceListArgoCdVersionsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1ListArgoCdVersionsResponse](src/Akuity/Models/AkuitySystemV1ListArgoCdVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceListArgoCdVersionsError](src/Akuity/Errors/SystemServiceListArgoCdVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1ListKargoVersionsResponse&gt; SystemServiceListKargoVersions(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceListKargoVersions();
    // TODO: Handle 'response' of type AkuitySystemV1ListKargoVersionsResponse
}
catch (ApiException<SystemServiceListKargoVersionsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1ListKargoVersionsResponse](src/Akuity/Models/AkuitySystemV1ListKargoVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceListKargoVersionsError](src/Akuity/Errors/SystemServiceListKargoVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1ListValidEmailEventsResponse&gt; SystemServiceListValidEmailEvents(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceListValidEmailEvents();
    // TODO: Handle 'response' of type AkuitySystemV1ListValidEmailEventsResponse
}
catch (ApiException<SystemServiceListValidEmailEventsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1ListValidEmailEventsResponse](src/Akuity/Models/AkuitySystemV1ListValidEmailEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceListValidEmailEventsError](src/Akuity/Errors/SystemServiceListValidEmailEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AkuitySystemV1ListValidWebhookEventsResponse&gt; SystemServiceListValidWebhookEvents(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemService.SystemServiceListValidWebhookEvents();
    // TODO: Handle 'response' of type AkuitySystemV1ListValidWebhookEventsResponse
}
catch (ApiException<SystemServiceListValidWebhookEventsError> ex)
{
    if (ex.Error.TryGetGoogleRpcStatus(out var error))
    {
        // TODO: Handle 'error' of type GoogleRpcStatus
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AkuitySystemV1ListValidWebhookEventsResponse](src/Akuity/Models/AkuitySystemV1ListValidWebhookEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Akuity/Core/Exceptions/ApiException.cs)&lt;[SystemServiceListValidWebhookEventsError](src/Akuity/Errors/SystemServiceListValidWebhookEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>


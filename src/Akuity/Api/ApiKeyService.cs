using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Akuity.Core;
using Akuity.Core.Exceptions;
using Akuity.Core.Models;
using Akuity.Core.Request;
using Akuity.Core.Response;
using Akuity.Errors;
using Akuity.Models;
using Akuity.Requests.ApiKeyService;

namespace Akuity.Api;

public sealed class ApiKeyService
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ApiKeyService(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete APIKey
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApiKeyServiceDeleteApiKeyError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ApiKeyServiceDeleteApiKey(ApiKeyServiceDeleteApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/apikeys/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ApiKeyServiceDeleteApiKeyError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workspace APIKey
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApiKeyServiceDeleteWorkspaceApiKeyError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ApiKeyServiceDeleteWorkspaceApiKey(ApiKeyServiceDeleteWorkspaceApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/workspaces/{workspace_id}/apikeys/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ApiKeyServiceDeleteWorkspaceApiKeyError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get APIKey
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityApikeyV1GetApiKeyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApiKeyServiceGetApiKeyError"/> when the server returns an error response.</exception>
    public Task<AkuityApikeyV1GetApiKeyResponse> ApiKeyServiceGetApiKey(ApiKeyServiceGetApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/apikeys/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityApikeyV1GetApiKeyResponse>(),
            ApiKeyServiceGetApiKeyError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workspace APIKey
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityApikeyV1GetWorkspaceApiKeyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApiKeyServiceGetWorkspaceApiKeyError"/> when the server returns an error response.</exception>
    public Task<AkuityApikeyV1GetWorkspaceApiKeyResponse> ApiKeyServiceGetWorkspaceApiKey(ApiKeyServiceGetWorkspaceApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/workspaces/{workspace_id}/apikeys/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityApikeyV1GetWorkspaceApiKeyResponse>(),
            ApiKeyServiceGetWorkspaceApiKeyError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate APIKey Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityApikeyV1RegenerateApiKeySecretResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApiKeyServiceRegenerateApiKeySecretError"/> when the server returns an error response.</exception>
    public Task<AkuityApikeyV1RegenerateApiKeySecretResponse> ApiKeyServiceRegenerateApiKeySecret(ApiKeyServiceRegenerateApiKeySecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/apikeys/{id}/regenerate"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityApikeyV1RegenerateApiKeySecretResponse>(),
            ApiKeyServiceRegenerateApiKeySecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate Workspace APIKey Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ApiKeyServiceRegenerateWorkspaceApiKeySecretError"/> when the server returns an error response.</exception>
    public Task<AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse> ApiKeyServiceRegenerateWorkspaceApiKeySecret(ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/organizations/{organization_id}/workspaces/{workspace_id}/apikeys/{id}/regenerate"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityApikeyV1RegenerateWorkspaceApiKeySecretResponse>(),
            ApiKeyServiceRegenerateWorkspaceApiKeySecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);
}

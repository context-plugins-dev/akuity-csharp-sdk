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
using Akuity.Requests.KargoService;

namespace Akuity.Api;

public sealed class KargoService
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal KargoService(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Apply Kargo Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceApplyKargoInstanceError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceApplyKargoInstance(KargoServiceApplyKargoInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{id}/apply"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceApplyKargoInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Kargo Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1CreateKargoInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceCreateKargoInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1CreateKargoInstanceResponse> KargoServiceCreateKargoInstance(KargoServiceCreateKargoInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1CreateKargoInstanceResponse>(),
            KargoServiceCreateKargoInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Kargo Instance Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1CreateKargoInstanceAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceCreateKargoInstanceAgentError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1CreateKargoInstanceAgentResponse> KargoServiceCreateKargoInstanceAgent(KargoServiceCreateKargoInstanceAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1CreateKargoInstanceAgentResponse>(),
            KargoServiceCreateKargoInstanceAgentError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Kargo Instance Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1CreateKargoInstanceAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceCreateKargoInstanceAgent1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1CreateKargoInstanceAgentResponse> KargoServiceCreateKargoInstanceAgent1(KargoServiceCreateKargoInstanceAgent1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1CreateKargoInstanceAgentResponse>(),
            KargoServiceCreateKargoInstanceAgent1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Kargo Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1CreateKargoInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceCreateKargoInstance1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1CreateKargoInstanceResponse> KargoServiceCreateKargoInstance1(KargoServiceCreateKargoInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1CreateKargoInstanceResponse>(),
            KargoServiceCreateKargoInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceDeleteInstanceError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceDeleteInstance(KargoServiceDeleteInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceDeleteInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceDeleteInstanceAgentError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceDeleteInstanceAgent(KargoServiceDeleteInstanceAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("workspaceId", request.WorkspaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceDeleteInstanceAgentError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceDeleteInstanceAgent1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceDeleteInstanceAgent1(KargoServiceDeleteInstanceAgent1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceDeleteInstanceAgent1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceDeleteInstance1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceDeleteInstance1(KargoServiceDeleteInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{id}"),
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
            KargoServiceDeleteInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Export Kargo Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1ExportKargoInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceExportKargoInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1ExportKargoInstanceResponse> KargoServiceExportKargoInstance(KargoServiceExportKargoInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{id}/export"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1ExportKargoInstanceResponse>(),
            KargoServiceExportKargoInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Agent Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetInstanceAgentCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetInstanceAgentCommandError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetInstanceAgentCommandResponse> KargoServiceGetInstanceAgentCommand(KargoServiceGetInstanceAgentCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/{id}/command"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [
                new Param("locationOrigin", request.LocationOrigin),
                new Param("type", request.Type),
                new Param("skipNamespace", request.SkipNamespace),
                new Param("workspaceId", request.WorkspaceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1GetInstanceAgentCommandResponse>(),
            KargoServiceGetInstanceAgentCommandError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Agent Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetInstanceAgentCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetInstanceAgentCommand1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetInstanceAgentCommandResponse> KargoServiceGetInstanceAgentCommand1(KargoServiceGetInstanceAgentCommand1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/{id}/command"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [
                new Param("locationOrigin", request.LocationOrigin),
                new Param("type", request.Type),
                new Param("skipNamespace", request.SkipNamespace),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1GetInstanceAgentCommandResponse>(),
            KargoServiceGetInstanceAgentCommand1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kargo Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetKargoInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetKargoInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetKargoInstanceResponse> KargoServiceGetKargoInstance(KargoServiceGetKargoInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{name}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("name", request.Name)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1GetKargoInstanceResponse>(),
            KargoServiceGetKargoInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kargo Instance Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetKargoInstanceAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetKargoInstanceAgentError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetKargoInstanceAgentResponse> KargoServiceGetKargoInstanceAgent(KargoServiceGetKargoInstanceAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1GetKargoInstanceAgentResponse>(),
            KargoServiceGetKargoInstanceAgentError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kargo Instance Agent Manifests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetKargoInstanceAgentManifestsError"/> when the server returns an error response.</exception>
    public Task<string> KargoServiceGetKargoInstanceAgentManifests(KargoServiceGetKargoInstanceAgentManifestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/{id}/manifests"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("skipNamespace", request.SkipNamespace), new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            KargoServiceGetKargoInstanceAgentManifestsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kargo Instance Agent Manifests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetKargoInstanceAgentManifests1Error"/> when the server returns an error response.</exception>
    public Task<string> KargoServiceGetKargoInstanceAgentManifests1(KargoServiceGetKargoInstanceAgentManifests1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/{id}/manifests"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("skipNamespace", request.SkipNamespace)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            KargoServiceGetKargoInstanceAgentManifests1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kargo Instance Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetKargoInstanceAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetKargoInstanceAgent1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetKargoInstanceAgentResponse> KargoServiceGetKargoInstanceAgent1(KargoServiceGetKargoInstanceAgent1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1GetKargoInstanceAgentResponse>(),
            KargoServiceGetKargoInstanceAgent1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kargo Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetKargoInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetKargoInstance1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetKargoInstanceResponse> KargoServiceGetKargoInstance1(KargoServiceGetKargoInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{name}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1GetKargoInstanceResponse>(),
            KargoServiceGetKargoInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Promotion Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetPromotionEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetPromotionEventsError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetPromotionEventsResponse> KargoServiceGetPromotionEvents(KargoServiceGetPromotionEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/promotions-events"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetPromotionEventsResponse>(),
            KargoServiceGetPromotionEventsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Promotion Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetPromotionEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetPromotionEvents1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetPromotionEventsResponse> KargoServiceGetPromotionEvents1(KargoServiceGetPromotionEvents1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/promotions-events"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetPromotionEventsResponse>(),
            KargoServiceGetPromotionEvents1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Promotion Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetPromotionEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetPromotionEvents2Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetPromotionEventsResponse> KargoServiceGetPromotionEvents2(KargoServiceGetPromotionEvents2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/kargo/instances/promotions-events"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetPromotionEventsResponse>(),
            KargoServiceGetPromotionEvents2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Promotion Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetPromotionStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetPromotionStatsError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetPromotionStatsResponse> KargoServiceGetPromotionStats(KargoServiceGetPromotionStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/promotions-stats"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetPromotionStatsResponse>(),
            KargoServiceGetPromotionStatsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Promotion Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetPromotionStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetPromotionStats1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetPromotionStatsResponse> KargoServiceGetPromotionStats1(KargoServiceGetPromotionStats1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/promotions-stats"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetPromotionStatsResponse>(),
            KargoServiceGetPromotionStats1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Promotion Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetPromotionStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetPromotionStats2Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetPromotionStatsResponse> KargoServiceGetPromotionStats2(KargoServiceGetPromotionStats2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/kargo/instances/promotions-stats"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetPromotionStatsResponse>(),
            KargoServiceGetPromotionStats2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Stage Specific Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetStageSpecificStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetStageSpecificStatsError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetStageSpecificStatsResponse> KargoServiceGetStageSpecificStats(KargoServiceGetStageSpecificStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/stage-specific-stats"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetStageSpecificStatsResponse>(),
            KargoServiceGetStageSpecificStatsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Stage Specific Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetStageSpecificStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetStageSpecificStats1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetStageSpecificStatsResponse> KargoServiceGetStageSpecificStats1(KargoServiceGetStageSpecificStats1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/stage-specific-stats"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetStageSpecificStatsResponse>(),
            KargoServiceGetStageSpecificStats1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Stage Specific Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1GetStageSpecificStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceGetStageSpecificStats2Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1GetStageSpecificStatsResponse> KargoServiceGetStageSpecificStats2(KargoServiceGetStageSpecificStats2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/kargo/instances/stage-specific-stats"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1GetStageSpecificStatsResponse>(),
            KargoServiceGetStageSpecificStats2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kargo Instance Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1ListKargoInstanceAgentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceListKargoInstanceAgentsError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1ListKargoInstanceAgentsResponse> KargoServiceListKargoInstanceAgents(KargoServiceListKargoInstanceAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1ListKargoInstanceAgentsResponse>(),
            KargoServiceListKargoInstanceAgentsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kargo Instance Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1ListKargoInstanceAgentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceListKargoInstanceAgents1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1ListKargoInstanceAgentsResponse> KargoServiceListKargoInstanceAgents1(KargoServiceListKargoInstanceAgents1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1ListKargoInstanceAgentsResponse>(),
            KargoServiceListKargoInstanceAgents1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kargo Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1ListKargoInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceListKargoInstancesError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1ListKargoInstancesResponse> KargoServiceListKargoInstances(KargoServiceListKargoInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1ListKargoInstancesResponse>(),
            KargoServiceListKargoInstancesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kargo Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1ListKargoInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceListKargoInstances1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1ListKargoInstancesResponse> KargoServiceListKargoInstances1(KargoServiceListKargoInstances1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1ListKargoInstancesResponse>(),
            KargoServiceListKargoInstances1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Kargo Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1PatchKargoInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServicePatchKargoInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1PatchKargoInstanceResponse> KargoServicePatchKargoInstance(KargoServicePatchKargoInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1PatchKargoInstanceResponse>(),
            KargoServicePatchKargoInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Kargo Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1PatchKargoInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServicePatchKargoInstance1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1PatchKargoInstanceResponse> KargoServicePatchKargoInstance1(KargoServicePatchKargoInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1PatchKargoInstanceResponse>(),
            KargoServicePatchKargoInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate Manifests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1RegenerateManifestsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceRegenerateManifestsError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1RegenerateManifestsResponse> KargoServiceRegenerateManifests(KargoServiceRegenerateManifestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/regenerate-manifests"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1RegenerateManifestsResponse>(),
            KargoServiceRegenerateManifestsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate Manifests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1RegenerateManifestsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceRegenerateManifests1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1RegenerateManifestsResponse> KargoServiceRegenerateManifests1(KargoServiceRegenerateManifests1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/regenerate-manifests"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1RegenerateManifestsResponse>(),
            KargoServiceRegenerateManifests1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate Instance Agent Credentials
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1RotateInstanceAgentCredentialsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceRotateInstanceAgentCredentialsError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1RotateInstanceAgentCredentialsResponse> KargoServiceRotateInstanceAgentCredentials(KargoServiceRotateInstanceAgentCredentialsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/rotate-credentials"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1RotateInstanceAgentCredentialsResponse>(),
            KargoServiceRotateInstanceAgentCredentialsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate Instance Agent Credentials
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1RotateInstanceAgentCredentialsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceRotateInstanceAgentCredentials1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1RotateInstanceAgentCredentialsResponse> KargoServiceRotateInstanceAgentCredentials1(KargoServiceRotateInstanceAgentCredentials1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/rotate-credentials"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1RotateInstanceAgentCredentialsResponse>(),
            KargoServiceRotateInstanceAgentCredentials1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Agent Maintenance Mode
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceSetAgentMaintenanceModeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceSetAgentMaintenanceMode(KargoServiceSetAgentMaintenanceModeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/set-maintenance-mode"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceSetAgentMaintenanceModeError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Agent Maintenance Mode
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceSetAgentMaintenanceMode1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceSetAgentMaintenanceMode1(KargoServiceSetAgentMaintenanceMode1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/set-maintenance-mode"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceSetAgentMaintenanceMode1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Agent Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceUpdateInstanceAgentVersionError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceUpdateInstanceAgentVersion(KargoServiceUpdateInstanceAgentVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/version"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceUpdateInstanceAgentVersionError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Agent Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceUpdateInstanceAgentVersion1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceUpdateInstanceAgentVersion1(KargoServiceUpdateInstanceAgentVersion1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/version"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceUpdateInstanceAgentVersion1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Kargo Instance Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1UpdateKargoInstanceAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceUpdateKargoInstanceAgentError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1UpdateKargoInstanceAgentResponse> KargoServiceUpdateKargoInstanceAgent(KargoServiceUpdateKargoInstanceAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1UpdateKargoInstanceAgentResponse>(),
            KargoServiceUpdateKargoInstanceAgentError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Kargo Instance Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1UpdateKargoInstanceAgentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceUpdateKargoInstanceAgent1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1UpdateKargoInstanceAgentResponse> KargoServiceUpdateKargoInstanceAgent1(KargoServiceUpdateKargoInstanceAgent1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1UpdateKargoInstanceAgentResponse>(),
            KargoServiceUpdateKargoInstanceAgent1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Kargo Instance Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceUpdateKargoInstanceAgentsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceUpdateKargoInstanceAgents(KargoServiceUpdateKargoInstanceAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{instance_id}/agents"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceUpdateKargoInstanceAgentsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Kargo Instance Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceUpdateKargoInstanceAgents1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> KargoServiceUpdateKargoInstanceAgents1(KargoServiceUpdateKargoInstanceAgents1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            KargoServiceUpdateKargoInstanceAgents1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Kargo Instance Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1UpdateKargoInstanceWorkspaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceUpdateKargoInstanceWorkspaceError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1UpdateKargoInstanceWorkspaceResponse> KargoServiceUpdateKargoInstanceWorkspace(KargoServiceUpdateKargoInstanceWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo/instances/{id}/transfer"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1UpdateKargoInstanceWorkspaceResponse>(),
            KargoServiceUpdateKargoInstanceWorkspaceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Kargo Instance Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1UpdateKargoInstanceWorkspaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceUpdateKargoInstanceWorkspace1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1UpdateKargoInstanceWorkspaceResponse> KargoServiceUpdateKargoInstanceWorkspace1(KargoServiceUpdateKargoInstanceWorkspace1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{id}/transfer"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityKargoV1UpdateKargoInstanceWorkspaceResponse>(),
            KargoServiceUpdateKargoInstanceWorkspace1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Kargo Instance Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1WatchKargoInstanceAgentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceWatchKargoInstanceAgentsError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1WatchKargoInstanceAgentsResponse> KargoServiceWatchKargoInstanceAgents(KargoServiceWatchKargoInstanceAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/kargo/instances/{instance_id}/agents"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [
                new Param("agentId", request.AgentId),
                new Param("minAgentName", request.MinAgentName),
                new Param("maxAgentName", request.MaxAgentName),
                new Param("workspaceId", request.WorkspaceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1WatchKargoInstanceAgentsResponse>(),
            KargoServiceWatchKargoInstanceAgentsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Kargo Instance Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1WatchKargoInstanceAgentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceWatchKargoInstanceAgents1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1WatchKargoInstanceAgentsResponse> KargoServiceWatchKargoInstanceAgents1(KargoServiceWatchKargoInstanceAgents1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/stream/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances/{instance_id}/agents"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [
                new Param("agentId", request.AgentId),
                new Param("minAgentName", request.MinAgentName),
                new Param("maxAgentName", request.MaxAgentName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1WatchKargoInstanceAgentsResponse>(),
            KargoServiceWatchKargoInstanceAgents1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Kargo Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1WatchKargoInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceWatchKargoInstancesError"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1WatchKargoInstancesResponse> KargoServiceWatchKargoInstances(KargoServiceWatchKargoInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/kargo/instances"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId), new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1WatchKargoInstancesResponse>(),
            KargoServiceWatchKargoInstancesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Kargo Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityKargoV1WatchKargoInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="KargoServiceWatchKargoInstances1Error"/> when the server returns an error response.</exception>
    public Task<AkuityKargoV1WatchKargoInstancesResponse> KargoServiceWatchKargoInstances1(KargoServiceWatchKargoInstances1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/workspaces/{workspace_id}/kargo/instances"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [new Param("instanceId", request.InstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityKargoV1WatchKargoInstancesResponse>(),
            KargoServiceWatchKargoInstances1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);
}

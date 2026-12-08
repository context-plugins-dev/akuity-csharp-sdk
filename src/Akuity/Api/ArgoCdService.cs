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
using Akuity.Requests.ArgoCdService;

namespace Akuity.Api;

public sealed class ArgoCdService
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ArgoCdService(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Addon Marketplace Install
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1AddonMarketplaceInstallResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceAddonMarketplaceInstallError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1AddonMarketplaceInstallResponse> ArgoCdServiceAddonMarketplaceInstall(ArgoCdServiceAddonMarketplaceInstallRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-marketplace-installs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1AddonMarketplaceInstallResponse>(),
            ArgoCdServiceAddonMarketplaceInstallError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Addon Marketplace Install
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1AddonMarketplaceInstallResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceAddonMarketplaceInstall1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1AddonMarketplaceInstallResponse> ArgoCdServiceAddonMarketplaceInstall1(ArgoCdServiceAddonMarketplaceInstall1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-marketplace-installs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1AddonMarketplaceInstallResponse>(),
            ArgoCdServiceAddonMarketplaceInstall1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Apply Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceApplyInstanceError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceApplyInstance(ArgoCdServiceApplyInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/apply"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceApplyInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Apply Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceApplyInstance1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceApplyInstance1(ArgoCdServiceApplyInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/apply"),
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
            ArgoCdServiceApplyInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Clear Addon Status Source History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ClearAddonStatusSourceHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceClearAddonStatusSourceHistoryError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ClearAddonStatusSourceHistoryResponse> ArgoCdServiceClearAddonStatusSourceHistory(ArgoCdServiceClearAddonStatusSourceHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addons/{id}/clear-operation-history"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1ClearAddonStatusSourceHistoryResponse>(),
            ArgoCdServiceClearAddonStatusSourceHistoryError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Clear Addon Status Source History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ClearAddonStatusSourceHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceClearAddonStatusSourceHistory1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ClearAddonStatusSourceHistoryResponse> ArgoCdServiceClearAddonStatusSourceHistory1(ArgoCdServiceClearAddonStatusSourceHistory1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addons/{id}/clear-operation-history"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1ClearAddonStatusSourceHistoryResponse>(),
            ArgoCdServiceClearAddonStatusSourceHistory1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1CreateInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceCreateInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1CreateInstanceResponse> ArgoCdServiceCreateInstance(ArgoCdServiceCreateInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1CreateInstanceResponse>(),
            ArgoCdServiceCreateInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Instance Addon Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1CreateInstanceAddonRepoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceCreateInstanceAddonRepoError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1CreateInstanceAddonRepoResponse> ArgoCdServiceCreateInstanceAddonRepo(ArgoCdServiceCreateInstanceAddonRepoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-repos"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1CreateInstanceAddonRepoResponse>(),
            ArgoCdServiceCreateInstanceAddonRepoError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Instance Addon Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1CreateInstanceAddonRepoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceCreateInstanceAddonRepo1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1CreateInstanceAddonRepoResponse> ArgoCdServiceCreateInstanceAddonRepo1(ArgoCdServiceCreateInstanceAddonRepo1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-repos"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1CreateInstanceAddonRepoResponse>(),
            ArgoCdServiceCreateInstanceAddonRepo1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Instance Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1CreateInstanceClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceCreateInstanceClusterError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1CreateInstanceClusterResponse> ArgoCdServiceCreateInstanceCluster(ArgoCdServiceCreateInstanceClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1CreateInstanceClusterResponse>(),
            ArgoCdServiceCreateInstanceClusterError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Instance Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1CreateInstanceClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceCreateInstanceCluster1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1CreateInstanceClusterResponse> ArgoCdServiceCreateInstanceCluster1(ArgoCdServiceCreateInstanceCluster1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1CreateInstanceClusterResponse>(),
            ArgoCdServiceCreateInstanceCluster1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Instance Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1CreateInstanceRepoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceCreateInstanceRepoError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1CreateInstanceRepoResponse> ArgoCdServiceCreateInstanceRepo(ArgoCdServiceCreateInstanceRepoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/repos"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1CreateInstanceRepoResponse>(),
            ArgoCdServiceCreateInstanceRepoError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1CreateInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceCreateInstance1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1CreateInstanceResponse> ArgoCdServiceCreateInstance1(ArgoCdServiceCreateInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1CreateInstanceResponse>(),
            ArgoCdServiceCreateInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Managed Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceCreateManagedSecretError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceCreateManagedSecret(ArgoCdServiceCreateManagedSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/managed-secrets"),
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
            ArgoCdServiceCreateManagedSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Addon Marketplace Install
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteAddonMarketplaceInstallError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteAddonMarketplaceInstall(ArgoCdServiceDeleteAddonMarketplaceInstallRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-marketplace-installs/{id}"),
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
            ArgoCdServiceDeleteAddonMarketplaceInstallError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Addon Marketplace Install
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteAddonMarketplaceInstall1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteAddonMarketplaceInstall1(ArgoCdServiceDeleteAddonMarketplaceInstall1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-marketplace-installs/{id}"),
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
            ArgoCdServiceDeleteAddonMarketplaceInstall1Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstance(ArgoCdServiceDeleteInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceDeleteInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceAccountError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceAccount(ArgoCdServiceDeleteInstanceAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/accounts/{name}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [new Param("workspaceId", request.WorkspaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceDeleteInstanceAccountError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceAccount1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceAccount1(ArgoCdServiceDeleteInstanceAccount1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/accounts/{name}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceDeleteInstanceAccount1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceAddonError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceAddon(ArgoCdServiceDeleteInstanceAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("instanceName", request.InstanceName)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceDeleteInstanceAddonError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Addon Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceAddonRepoError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceAddonRepo(ArgoCdServiceDeleteInstanceAddonRepoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-repos/{id}"),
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
            ArgoCdServiceDeleteInstanceAddonRepoError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Addon Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceAddonRepo1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceAddonRepo1(ArgoCdServiceDeleteInstanceAddonRepo1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-repos/{id}"),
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
            ArgoCdServiceDeleteInstanceAddonRepo1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceAddon1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceAddon1(ArgoCdServiceDeleteInstanceAddon1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_name}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_name", request.InstanceName),
                new TemplateParam("id", request.Id),
            ],
            [new Param("workspaceId", request.WorkspaceId), new Param("instanceId", request.InstanceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceDeleteInstanceAddon1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceAddon2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceAddon2(ArgoCdServiceDeleteInstanceAddon2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("workspaceId", request.WorkspaceId), new Param("instanceName", request.InstanceName)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceDeleteInstanceAddon2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceClusterError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceCluster(ArgoCdServiceDeleteInstanceClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/{id}"),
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
            ArgoCdServiceDeleteInstanceClusterError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Instance Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstanceCluster1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstanceCluster1(ArgoCdServiceDeleteInstanceCluster1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/{id}"),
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
            ArgoCdServiceDeleteInstanceCluster1Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteInstance1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteInstance1(ArgoCdServiceDeleteInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}"),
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
            ArgoCdServiceDeleteInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Managed Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceDeleteManagedSecretError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceDeleteManagedSecret(ArgoCdServiceDeleteManagedSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/managed-secrets/{name}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceDeleteManagedSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Export Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ExportInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceExportInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ExportInstanceResponse> ArgoCdServiceExportInstance(ArgoCdServiceExportInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/export"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("idType", request.IdType), new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ExportInstanceResponse>(),
            ArgoCdServiceExportInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Export Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ExportInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceExportInstance1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ExportInstanceResponse> ArgoCdServiceExportInstance1(ArgoCdServiceExportInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/export"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("idType", request.IdType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ExportInstanceResponse>(),
            ArgoCdServiceExportInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIAssistant Usage Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetAiAssistantUsageStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetAiAssistantUsageStatsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetAiAssistantUsageStatsResponse> ArgoCdServiceGetAiAssistantUsageStats(ArgoCdServiceGetAiAssistantUsageStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/ai-assistant-usage-stats"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1GetAiAssistantUsageStatsResponse>(),
            ArgoCdServiceGetAiAssistantUsageStatsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster APIServer CAData
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetClusterApiServerCaDataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetClusterApiServerCaDataError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetClusterApiServerCaDataResponse> ArgoCdServiceGetClusterApiServerCaData(ArgoCdServiceGetClusterApiServerCaDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/utils/cluster-ca-data"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterName", request.ClusterName),
                new Param("server", request.Server),
                new Param("workspaceId", request.WorkspaceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetClusterApiServerCaDataResponse>(),
            ArgoCdServiceGetClusterApiServerCaDataError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cluster APIServer CAData
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetClusterApiServerCaDataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetClusterApiServerCaData1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetClusterApiServerCaDataResponse> ArgoCdServiceGetClusterApiServerCaData1(ArgoCdServiceGetClusterApiServerCaData1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/utils/cluster-ca-data"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterName", request.ClusterName),
                new Param("server", request.Server),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetClusterApiServerCaDataResponse>(),
            ArgoCdServiceGetClusterApiServerCaData1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceResponse> ArgoCdServiceGetInstance(ArgoCdServiceGetInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("idType", request.IdType), new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceResponse>(),
            ArgoCdServiceGetInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceAddonError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceAddonResponse> ArgoCdServiceGetInstanceAddon(ArgoCdServiceGetInstanceAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("instanceName", request.InstanceName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceAddonResponse>(),
            ArgoCdServiceGetInstanceAddonError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Addon Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceAddonRepoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceAddonRepoError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceAddonRepoResponse> ArgoCdServiceGetInstanceAddonRepo(ArgoCdServiceGetInstanceAddonRepoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-repos/{id}"),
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
            JsonResponse.Create<AkuityArgocdV1GetInstanceAddonRepoResponse>(),
            ArgoCdServiceGetInstanceAddonRepoError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Addon Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceAddonRepoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceAddonRepo1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceAddonRepoResponse> ArgoCdServiceGetInstanceAddonRepo1(ArgoCdServiceGetInstanceAddonRepo1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-repos/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceAddonRepoResponse>(),
            ArgoCdServiceGetInstanceAddonRepo1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceAddon1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceAddonResponse> ArgoCdServiceGetInstanceAddon1(ArgoCdServiceGetInstanceAddon1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_name}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_name", request.InstanceName),
                new TemplateParam("id", request.Id),
            ],
            [new Param("workspaceId", request.WorkspaceId), new Param("instanceId", request.InstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceAddonResponse>(),
            ArgoCdServiceGetInstanceAddon1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceAddon2Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceAddonResponse> ArgoCdServiceGetInstanceAddon2(ArgoCdServiceGetInstanceAddon2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("workspaceId", request.WorkspaceId), new Param("instanceName", request.InstanceName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceAddonResponse>(),
            ArgoCdServiceGetInstanceAddon2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Appset Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceAppsetSecretResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceAppsetSecretError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceAppsetSecretResponse> ArgoCdServiceGetInstanceAppsetSecret(ArgoCdServiceGetInstanceAppsetSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/appset/secret"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceAppsetSecretResponse>(),
            ArgoCdServiceGetInstanceAppsetSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Appset Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceAppsetSecretResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceAppsetSecret1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceAppsetSecretResponse> ArgoCdServiceGetInstanceAppsetSecret1(ArgoCdServiceGetInstanceAppsetSecret1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/appset/secret"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceAppsetSecretResponse>(),
            ArgoCdServiceGetInstanceAppsetSecret1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance CSS
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceCssResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceCssError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceCssResponse> ArgoCdServiceGetInstanceCss(ArgoCdServiceGetInstanceCssRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/css"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceCssResponse>(),
            ArgoCdServiceGetInstanceCssError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance CSS
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceCssResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceCss1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceCssResponse> ArgoCdServiceGetInstanceCss1(ArgoCdServiceGetInstanceCss1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/css"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceCssResponse>(),
            ArgoCdServiceGetInstanceCss1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceClusterError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceClusterResponse> ArgoCdServiceGetInstanceCluster(ArgoCdServiceGetInstanceClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("idType", request.IdType), new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceClusterResponse>(),
            ArgoCdServiceGetInstanceClusterError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Cluster Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceClusterCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceClusterCommandError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceClusterCommandResponse> ArgoCdServiceGetInstanceClusterCommand(ArgoCdServiceGetInstanceClusterCommandRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/{id}/command"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [
                new Param("locationOrigin", request.LocationOrigin),
                new Param("offline", request.Offline),
                new Param("type", request.Type),
                new Param("skipNamespace", request.SkipNamespace),
                new Param("commandFor", request.CommandFor),
                new Param("workspaceId", request.WorkspaceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceClusterCommandResponse>(),
            ArgoCdServiceGetInstanceClusterCommandError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Cluster Command
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceClusterCommandResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceClusterCommand1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceClusterCommandResponse> ArgoCdServiceGetInstanceClusterCommand1(ArgoCdServiceGetInstanceClusterCommand1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/{id}/command"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [
                new Param("locationOrigin", request.LocationOrigin),
                new Param("offline", request.Offline),
                new Param("type", request.Type),
                new Param("skipNamespace", request.SkipNamespace),
                new Param("commandFor", request.CommandFor),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceClusterCommandResponse>(),
            ArgoCdServiceGetInstanceClusterCommand1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Cluster Info
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceClusterInfoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceClusterInfoError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceClusterInfoResponse> ArgoCdServiceGetInstanceClusterInfo(ArgoCdServiceGetInstanceClusterInfoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/{id}/info"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("idType", request.IdType), new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceClusterInfoResponse>(),
            ArgoCdServiceGetInstanceClusterInfoError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Cluster Info
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceClusterInfoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceClusterInfo1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceClusterInfoResponse> ArgoCdServiceGetInstanceClusterInfo1(ArgoCdServiceGetInstanceClusterInfo1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/{id}/info"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("idType", request.IdType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceClusterInfoResponse>(),
            ArgoCdServiceGetInstanceClusterInfo1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Cluster Manifests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceClusterManifestsError"/> when the server returns an error response.</exception>
    public Task<string> ArgoCdServiceGetInstanceClusterManifests(ArgoCdServiceGetInstanceClusterManifestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/{id}/manifests"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [
                new Param("offlineInstallation", request.OfflineInstallation),
                new Param("skipNamespace", request.SkipNamespace),
                new Param("workspaceId", request.WorkspaceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            ArgoCdServiceGetInstanceClusterManifestsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Cluster Manifests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceClusterManifests1Error"/> when the server returns an error response.</exception>
    public Task<string> ArgoCdServiceGetInstanceClusterManifests1(ArgoCdServiceGetInstanceClusterManifests1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/{id}/manifests"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [
                new Param("offlineInstallation", request.OfflineInstallation),
                new Param("skipNamespace", request.SkipNamespace),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            ArgoCdServiceGetInstanceClusterManifests1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceCluster1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceClusterResponse> ArgoCdServiceGetInstanceCluster1(ArgoCdServiceGetInstanceCluster1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("idType", request.IdType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceClusterResponse>(),
            ArgoCdServiceGetInstanceCluster1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Config Management Plugins
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceConfigManagementPluginsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceConfigManagementPluginsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceConfigManagementPluginsResponse> ArgoCdServiceGetInstanceConfigManagementPlugins(ArgoCdServiceGetInstanceConfigManagementPluginsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/config-management-plugins"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceConfigManagementPluginsResponse>(),
            ArgoCdServiceGetInstanceConfigManagementPluginsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Config Management Plugins
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceConfigManagementPluginsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceConfigManagementPlugins1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceConfigManagementPluginsResponse> ArgoCdServiceGetInstanceConfigManagementPlugins1(ArgoCdServiceGetInstanceConfigManagementPlugins1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/config-management-plugins"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceConfigManagementPluginsResponse>(),
            ArgoCdServiceGetInstanceConfigManagementPlugins1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Image Updater Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceImageUpdaterSettingsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse> ArgoCdServiceGetInstanceImageUpdaterSettings(ArgoCdServiceGetInstanceImageUpdaterSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/image-updater"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse>(),
            ArgoCdServiceGetInstanceImageUpdaterSettingsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Image Updater Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceImageUpdaterSettings1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse> ArgoCdServiceGetInstanceImageUpdaterSettings1(ArgoCdServiceGetInstanceImageUpdaterSettings1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/image-updater"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceImageUpdaterSettingsResponse>(),
            ArgoCdServiceGetInstanceImageUpdaterSettings1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Notification Catalog
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceNotificationCatalogResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceNotificationCatalogError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceNotificationCatalogResponse> ArgoCdServiceGetInstanceNotificationCatalog(ArgoCdServiceGetInstanceNotificationCatalogRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/notifications/catalog"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceNotificationCatalogResponse>(),
            ArgoCdServiceGetInstanceNotificationCatalogError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Notification Catalog
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceNotificationCatalogResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceNotificationCatalog1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceNotificationCatalogResponse> ArgoCdServiceGetInstanceNotificationCatalog1(ArgoCdServiceGetInstanceNotificationCatalog1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/notifications/catalog"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceNotificationCatalogResponse>(),
            ArgoCdServiceGetInstanceNotificationCatalog1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Notification Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceNotificationSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceNotificationSettingsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceNotificationSettingsResponse> ArgoCdServiceGetInstanceNotificationSettings(ArgoCdServiceGetInstanceNotificationSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/notifications"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceNotificationSettingsResponse>(),
            ArgoCdServiceGetInstanceNotificationSettingsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Notification Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceNotificationSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceNotificationSettings1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceNotificationSettingsResponse> ArgoCdServiceGetInstanceNotificationSettings1(ArgoCdServiceGetInstanceNotificationSettings1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/notifications"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceNotificationSettingsResponse>(),
            ArgoCdServiceGetInstanceNotificationSettings1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Notification Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceNotificationSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceNotificationSettings2Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceNotificationSettingsResponse> ArgoCdServiceGetInstanceNotificationSettings2(ArgoCdServiceGetInstanceNotificationSettings2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/argocd/instances/{id}/notifications"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceNotificationSettingsResponse>(),
            ArgoCdServiceGetInstanceNotificationSettings2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Resource Customizations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceResourceCustomizationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceResourceCustomizationsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceResourceCustomizationsResponse> ArgoCdServiceGetInstanceResourceCustomizations(ArgoCdServiceGetInstanceResourceCustomizationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/resource-customizations"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceResourceCustomizationsResponse>(),
            ArgoCdServiceGetInstanceResourceCustomizationsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance Resource Customizations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceResourceCustomizationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstanceResourceCustomizations1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceResourceCustomizationsResponse> ArgoCdServiceGetInstanceResourceCustomizations1(ArgoCdServiceGetInstanceResourceCustomizations1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/resource-customizations"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceResourceCustomizationsResponse>(),
            ArgoCdServiceGetInstanceResourceCustomizations1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstance1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceResponse> ArgoCdServiceGetInstance1(ArgoCdServiceGetInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("idType", request.IdType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceResponse>(),
            ArgoCdServiceGetInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetInstance2Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetInstanceResponse> ArgoCdServiceGetInstance2(ArgoCdServiceGetInstance2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/argocd/instances/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("idType", request.IdType), new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1GetInstanceResponse>(),
            ArgoCdServiceGetInstance2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sync Operations Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetSyncOperationsEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetSyncOperationsEventsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetSyncOperationsEventsResponse> ArgoCdServiceGetSyncOperationsEvents(ArgoCdServiceGetSyncOperationsEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/sync-operations-events"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1GetSyncOperationsEventsResponse>(),
            ArgoCdServiceGetSyncOperationsEventsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sync Operations Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetSyncOperationsEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetSyncOperationsEvents1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetSyncOperationsEventsResponse> ArgoCdServiceGetSyncOperationsEvents1(ArgoCdServiceGetSyncOperationsEvents1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/argocd/instances/sync-operations-events"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1GetSyncOperationsEventsResponse>(),
            ArgoCdServiceGetSyncOperationsEvents1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sync Operations Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetSyncOperationsStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetSyncOperationsStatsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetSyncOperationsStatsResponse> ArgoCdServiceGetSyncOperationsStats(ArgoCdServiceGetSyncOperationsStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/sync-operations-stats"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1GetSyncOperationsStatsResponse>(),
            ArgoCdServiceGetSyncOperationsStatsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sync Operations Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1GetSyncOperationsStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceGetSyncOperationsStats1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1GetSyncOperationsStatsResponse> ArgoCdServiceGetSyncOperationsStats1(ArgoCdServiceGetSyncOperationsStats1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/argocd/instances/sync-operations-stats"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1GetSyncOperationsStatsResponse>(),
            ArgoCdServiceGetSyncOperationsStats1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Addon Marketplace Installs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListAddonMarketplaceInstallsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListAddonMarketplaceInstallsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListAddonMarketplaceInstallsResponse> ArgoCdServiceListAddonMarketplaceInstalls(ArgoCdServiceListAddonMarketplaceInstallsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/list-addon-marketplace-installs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1ListAddonMarketplaceInstallsResponse>(),
            ArgoCdServiceListAddonMarketplaceInstallsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Addon Marketplace Installs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListAddonMarketplaceInstallsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListAddonMarketplaceInstalls1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListAddonMarketplaceInstallsResponse> ArgoCdServiceListAddonMarketplaceInstalls1(ArgoCdServiceListAddonMarketplaceInstalls1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/list-addon-marketplace-installs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1ListAddonMarketplaceInstallsResponse>(),
            ArgoCdServiceListAddonMarketplaceInstalls1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceAccountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceAccountsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceAccountsResponse> ArgoCdServiceListInstanceAccounts(ArgoCdServiceListInstanceAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/accounts"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceAccountsResponse>(),
            ArgoCdServiceListInstanceAccountsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceAccountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceAccounts1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceAccountsResponse> ArgoCdServiceListInstanceAccounts1(ArgoCdServiceListInstanceAccounts1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/accounts"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceAccountsResponse>(),
            ArgoCdServiceListInstanceAccounts1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Addon Errors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceAddonErrorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceAddonErrorsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceAddonErrorsResponse> ArgoCdServiceListInstanceAddonErrors(ArgoCdServiceListInstanceAddonErrorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-errors/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceAddonErrorsResponse>(),
            ArgoCdServiceListInstanceAddonErrorsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Addon Errors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceAddonErrorsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceAddonErrors1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceAddonErrorsResponse> ArgoCdServiceListInstanceAddonErrors1(ArgoCdServiceListInstanceAddonErrors1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-errors/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [
                new Param("workspaceId", request.WorkspaceId),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceAddonErrorsResponse>(),
            ArgoCdServiceListInstanceAddonErrors1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Addon Repos
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceAddonReposResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceAddonReposError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceAddonReposResponse> ArgoCdServiceListInstanceAddonRepos(ArgoCdServiceListInstanceAddonReposRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-repos"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceAddonReposResponse>(),
            ArgoCdServiceListInstanceAddonReposError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Addon Repos
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceAddonReposResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceAddonRepos1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceAddonReposResponse> ArgoCdServiceListInstanceAddonRepos1(ArgoCdServiceListInstanceAddonRepos1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-repos"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [
                new Param("workspaceId", request.WorkspaceId),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceAddonReposResponse>(),
            ArgoCdServiceListInstanceAddonRepos1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Addons
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceAddonsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceAddonsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceAddonsResponse> ArgoCdServiceListInstanceAddons(ArgoCdServiceListInstanceAddonsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addons"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceAddonsResponse>(),
            ArgoCdServiceListInstanceAddonsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Addons
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceAddonsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceAddons1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceAddonsResponse> ArgoCdServiceListInstanceAddons1(ArgoCdServiceListInstanceAddons1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addons"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [
                new Param("workspaceId", request.WorkspaceId),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceAddonsResponse>(),
            ArgoCdServiceListInstanceAddons1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceClustersError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceClustersResponse> ArgoCdServiceListInstanceClusters(ArgoCdServiceListInstanceClustersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceClustersResponse>(),
            ArgoCdServiceListInstanceClustersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceClusters1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceClustersResponse> ArgoCdServiceListInstanceClusters1(ArgoCdServiceListInstanceClusters1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceClustersResponse>(),
            ArgoCdServiceListInstanceClusters1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Managed Secrets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceManagedSecretsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceManagedSecretsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceManagedSecretsResponse> ArgoCdServiceListInstanceManagedSecrets(ArgoCdServiceListInstanceManagedSecretsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/managed-secrets"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceManagedSecretsResponse>(),
            ArgoCdServiceListInstanceManagedSecretsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Repos
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceReposResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceReposError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceReposResponse> ArgoCdServiceListInstanceRepos(ArgoCdServiceListInstanceReposRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/repos"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceReposResponse>(),
            ArgoCdServiceListInstanceReposError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Versions
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstanceVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstanceVersionsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstanceVersionsResponse> ArgoCdServiceListInstanceVersions(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/argocd/versions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstanceVersionsResponse>(),
            ArgoCdServiceListInstanceVersionsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstancesError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstancesResponse> ArgoCdServiceListInstances(ArgoCdServiceListInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstancesResponse>(),
            ArgoCdServiceListInstancesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstances1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstancesResponse> ArgoCdServiceListInstances1(ArgoCdServiceListInstances1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstancesResponse>(),
            ArgoCdServiceListInstances1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1ListInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceListInstances2Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1ListInstancesResponse> ArgoCdServiceListInstances2(ArgoCdServiceListInstances2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/argocd/instances"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1ListInstancesResponse>(),
            ArgoCdServiceListInstances2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1PatchInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1PatchInstanceResponse> ArgoCdServicePatchInstance(ArgoCdServicePatchInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1PatchInstanceResponse>(),
            ArgoCdServicePatchInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1PatchInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceAddonError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1PatchInstanceAddonResponse> ArgoCdServicePatchInstanceAddon(ArgoCdServicePatchInstanceAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1PatchInstanceAddonResponse>(),
            ArgoCdServicePatchInstanceAddonError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1PatchInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceAddon1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1PatchInstanceAddonResponse> ArgoCdServicePatchInstanceAddon1(ArgoCdServicePatchInstanceAddon1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1PatchInstanceAddonResponse>(),
            ArgoCdServicePatchInstanceAddon1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Appset Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceAppsetSecretError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchInstanceAppsetSecret(ArgoCdServicePatchInstanceAppsetSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/appset/secret"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchInstanceAppsetSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Appset Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceAppsetSecret1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchInstanceAppsetSecret1(ArgoCdServicePatchInstanceAppsetSecret1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/appset/secret"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchInstanceAppsetSecret1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Image Updater Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceImageUpdaterSecretError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchInstanceImageUpdaterSecret(ArgoCdServicePatchInstanceImageUpdaterSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/image-updater/secret"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchInstanceImageUpdaterSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Image Updater Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceImageUpdaterSecret1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchInstanceImageUpdaterSecret1(ArgoCdServicePatchInstanceImageUpdaterSecret1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/image-updater/secret"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchInstanceImageUpdaterSecret1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Notification Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceNotificationSecretError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchInstanceNotificationSecret(ArgoCdServicePatchInstanceNotificationSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/notifications/secret"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchInstanceNotificationSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Notification Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceNotificationSecret1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchInstanceNotificationSecret1(ArgoCdServicePatchInstanceNotificationSecret1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/notifications/secret"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchInstanceNotificationSecret1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceSecretError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchInstanceSecret(ArgoCdServicePatchInstanceSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/secret"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchInstanceSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstanceSecret1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchInstanceSecret1(ArgoCdServicePatchInstanceSecret1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/secret"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchInstanceSecret1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1PatchInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstance1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1PatchInstanceResponse> ArgoCdServicePatchInstance1(ArgoCdServicePatchInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1PatchInstanceResponse>(),
            ArgoCdServicePatchInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1PatchInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchInstance2Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1PatchInstanceResponse> ArgoCdServicePatchInstance2(ArgoCdServicePatchInstance2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/argocd/instances/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1PatchInstanceResponse>(),
            ArgoCdServicePatchInstance2Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Managed Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServicePatchManagedSecretError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServicePatchManagedSecret(ArgoCdServicePatchManagedSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/managed-secrets/{name}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServicePatchManagedSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refresh Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RefreshInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRefreshInstanceAddonError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RefreshInstanceAddonResponse> ArgoCdServiceRefreshInstanceAddon(ArgoCdServiceRefreshInstanceAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addons/{id}/refresh"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RefreshInstanceAddonResponse>(),
            ArgoCdServiceRefreshInstanceAddonError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refresh Instance Addon Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RefreshInstanceAddonRepoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRefreshInstanceAddonRepoError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RefreshInstanceAddonRepoResponse> ArgoCdServiceRefreshInstanceAddonRepo(ArgoCdServiceRefreshInstanceAddonRepoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-repos/{id}/refresh"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RefreshInstanceAddonRepoResponse>(),
            ArgoCdServiceRefreshInstanceAddonRepoError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refresh Instance Addon Repo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RefreshInstanceAddonRepoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRefreshInstanceAddonRepo1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RefreshInstanceAddonRepoResponse> ArgoCdServiceRefreshInstanceAddonRepo1(ArgoCdServiceRefreshInstanceAddonRepo1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-repos/{id}/refresh"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RefreshInstanceAddonRepoResponse>(),
            ArgoCdServiceRefreshInstanceAddonRepo1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refresh Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RefreshInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRefreshInstanceAddon1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RefreshInstanceAddonResponse> ArgoCdServiceRefreshInstanceAddon1(ArgoCdServiceRefreshInstanceAddon1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addons/{id}/refresh"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RefreshInstanceAddonResponse>(),
            ArgoCdServiceRefreshInstanceAddon1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate Instance Account Password
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RegenerateInstanceAccountPasswordResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRegenerateInstanceAccountPasswordError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RegenerateInstanceAccountPasswordResponse> ArgoCdServiceRegenerateInstanceAccountPassword(ArgoCdServiceRegenerateInstanceAccountPasswordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/accounts/{name}/regenerate-password"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RegenerateInstanceAccountPasswordResponse>(),
            ArgoCdServiceRegenerateInstanceAccountPasswordError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate Instance Account Password
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RegenerateInstanceAccountPasswordResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRegenerateInstanceAccountPassword1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RegenerateInstanceAccountPasswordResponse> ArgoCdServiceRegenerateInstanceAccountPassword1(ArgoCdServiceRegenerateInstanceAccountPassword1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/accounts/{name}/regenerate-password"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RegenerateInstanceAccountPasswordResponse>(),
            ArgoCdServiceRegenerateInstanceAccountPassword1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate Manifests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RegenerateManifestsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRegenerateManifestsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RegenerateManifestsResponse> ArgoCdServiceRegenerateManifests(ArgoCdServiceRegenerateManifestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/regenerate-manifests"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RegenerateManifestsResponse>(),
            ArgoCdServiceRegenerateManifestsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Regenerate Manifests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RegenerateManifestsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRegenerateManifests1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RegenerateManifestsResponse> ArgoCdServiceRegenerateManifests1(ArgoCdServiceRegenerateManifests1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/regenerate-manifests"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RegenerateManifestsResponse>(),
            ArgoCdServiceRegenerateManifests1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate Instance Cluster Credentials
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RotateInstanceClusterCredentialsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRotateInstanceClusterCredentialsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RotateInstanceClusterCredentialsResponse> ArgoCdServiceRotateInstanceClusterCredentials(ArgoCdServiceRotateInstanceClusterCredentialsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/rotate-credentials"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RotateInstanceClusterCredentialsResponse>(),
            ArgoCdServiceRotateInstanceClusterCredentialsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate Instance Cluster Credentials
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1RotateInstanceClusterCredentialsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceRotateInstanceClusterCredentials1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1RotateInstanceClusterCredentialsResponse> ArgoCdServiceRotateInstanceClusterCredentials1(ArgoCdServiceRotateInstanceClusterCredentials1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/rotate-credentials"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1RotateInstanceClusterCredentialsResponse>(),
            ArgoCdServiceRotateInstanceClusterCredentials1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Cluster Maintenance Mode
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceSetClusterMaintenanceModeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceSetClusterMaintenanceMode(ArgoCdServiceSetClusterMaintenanceModeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/set-maintenance-mode"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceSetClusterMaintenanceModeError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set Cluster Maintenance Mode
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceSetClusterMaintenanceMode1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceSetClusterMaintenanceMode1(ArgoCdServiceSetClusterMaintenanceMode1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/set-maintenance-mode"),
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
            ArgoCdServiceSetClusterMaintenanceMode1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Addon Marketplace Install
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateAddonMarketplaceInstallResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateAddonMarketplaceInstallError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateAddonMarketplaceInstallResponse> ArgoCdServiceUpdateAddonMarketplaceInstall(ArgoCdServiceUpdateAddonMarketplaceInstallRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-marketplace-installs/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateAddonMarketplaceInstallResponse>(),
            ArgoCdServiceUpdateAddonMarketplaceInstallError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Addon Marketplace Install
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateAddonMarketplaceInstallResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateAddonMarketplaceInstall1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateAddonMarketplaceInstallResponse> ArgoCdServiceUpdateAddonMarketplaceInstall1(ArgoCdServiceUpdateAddonMarketplaceInstall1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addon-marketplace-installs/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateAddonMarketplaceInstallResponse>(),
            ArgoCdServiceUpdateAddonMarketplaceInstall1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceResponse> ArgoCdServiceUpdateInstance(ArgoCdServiceUpdateInstanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceResponse>(),
            ArgoCdServiceUpdateInstanceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Account Password
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceAccountPasswordError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceAccountPassword(ArgoCdServiceUpdateInstanceAccountPasswordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/accounts/{name}/password"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceAccountPasswordError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Account Password
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceAccountPassword1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceAccountPassword1(ArgoCdServiceUpdateInstanceAccountPassword1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/accounts/{name}/password"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceAccountPassword1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceAddonError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceAddonResponse> ArgoCdServiceUpdateInstanceAddon(ArgoCdServiceUpdateInstanceAddonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addons/{id}"),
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
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceAddonResponse>(),
            ArgoCdServiceUpdateInstanceAddonError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Addon
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceAddonResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceAddon1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceAddonResponse> ArgoCdServiceUpdateInstanceAddon1(ArgoCdServiceUpdateInstanceAddon1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/orgs/{organization_id}/argocd/instances/{instance_id}/addons/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceAddonResponse>(),
            ArgoCdServiceUpdateInstanceAddon1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance CSS
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceCssResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceCssError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceCssResponse> ArgoCdServiceUpdateInstanceCss(ArgoCdServiceUpdateInstanceCssRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/css"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceCssResponse>(),
            ArgoCdServiceUpdateInstanceCssError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance CSS
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceCssResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceCss1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceCssResponse> ArgoCdServiceUpdateInstanceCss1(ArgoCdServiceUpdateInstanceCss1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/css"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceCssResponse>(),
            ArgoCdServiceUpdateInstanceCss1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceClusterError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceClusterResponse> ArgoCdServiceUpdateInstanceCluster(ArgoCdServiceUpdateInstanceClusterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceClusterResponse>(),
            ArgoCdServiceUpdateInstanceClusterError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Cluster Support Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceClusterSupportAccessError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceClusterSupportAccess(ArgoCdServiceUpdateInstanceClusterSupportAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/{id}/support-access"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceClusterSupportAccessError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Cluster Support Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceClusterSupportAccess1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceClusterSupportAccess1(ArgoCdServiceUpdateInstanceClusterSupportAccess1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/{id}/support-access"),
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
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceClusterSupportAccess1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Cluster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceClusterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceCluster1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceClusterResponse> ArgoCdServiceUpdateInstanceCluster1(ArgoCdServiceUpdateInstanceCluster1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/{id}"),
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
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceClusterResponse>(),
            ArgoCdServiceUpdateInstanceCluster1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceClustersError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceClustersResponse> ArgoCdServiceUpdateInstanceClusters(ArgoCdServiceUpdateInstanceClustersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/clusters"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceClustersResponse>(),
            ArgoCdServiceUpdateInstanceClustersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Clusters Agent Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceClustersAgentVersionError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceClustersAgentVersion(ArgoCdServiceUpdateInstanceClustersAgentVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/clusters/agent-version"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceClustersAgentVersionError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Clusters Agent Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceClustersAgentVersion1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceClustersAgentVersion1(ArgoCdServiceUpdateInstanceClustersAgentVersion1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters/agent-version"),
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
            ArgoCdServiceUpdateInstanceClustersAgentVersion1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceClusters1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceClustersResponse> ArgoCdServiceUpdateInstanceClusters1(ArgoCdServiceUpdateInstanceClusters1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/clusters"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceClustersResponse>(),
            ArgoCdServiceUpdateInstanceClusters1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Config Management Plugins
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceConfigManagementPluginsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceConfigManagementPlugins(ArgoCdServiceUpdateInstanceConfigManagementPluginsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/config-management-plugins"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceConfigManagementPluginsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Config Management Plugins
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceConfigManagementPlugins1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceConfigManagementPlugins1(ArgoCdServiceUpdateInstanceConfigManagementPlugins1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/config-management-plugins"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceConfigManagementPlugins1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Image Updater Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceImageUpdaterConfigError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceImageUpdaterConfig(ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/image-updater/config"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceImageUpdaterConfigError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Image Updater Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceImageUpdaterConfig1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceImageUpdaterConfig1(ArgoCdServiceUpdateInstanceImageUpdaterConfig1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/image-updater/config"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceImageUpdaterConfig1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Image Updater SSHConfig
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceImageUpdaterSshConfigError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceImageUpdaterSshConfig(ArgoCdServiceUpdateInstanceImageUpdaterSshConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/image-updater/ssh-config"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceImageUpdaterSshConfigError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Image Updater SSHConfig
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1(ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/image-updater/ssh-config"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceImageUpdaterSshConfig1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceNotificationConfigError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceNotificationConfig(ArgoCdServiceUpdateInstanceNotificationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/notifications"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceNotificationConfigError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceNotificationConfig1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceNotificationConfig1(ArgoCdServiceUpdateInstanceNotificationConfig1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/notifications"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceNotificationConfig1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Resource Customizations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceResourceCustomizationsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceResourceCustomizations(ArgoCdServiceUpdateInstanceResourceCustomizationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/resource-customizations"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceResourceCustomizationsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Resource Customizations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceResourceCustomizations1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceResourceCustomizations1(ArgoCdServiceUpdateInstanceResourceCustomizations1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/resource-customizations"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceResourceCustomizations1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceWorkspaceError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceWorkspace(ArgoCdServiceUpdateInstanceWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{id}/transfer"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceWorkspaceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstanceWorkspace1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateInstanceWorkspace1(ArgoCdServiceUpdateInstanceWorkspace1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}/transfer"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateInstanceWorkspace1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Instance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpdateInstanceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateInstance1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpdateInstanceResponse> ArgoCdServiceUpdateInstance1(ArgoCdServiceUpdateInstance1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpdateInstanceResponse>(),
            ArgoCdServiceUpdateInstance1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Managed Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpdateManagedSecretError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ArgoCdServiceUpdateManagedSecret(ArgoCdServiceUpdateManagedSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/managed-secrets/{name}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ArgoCdServiceUpdateManagedSecretError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upsert Instance Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpsertInstanceAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpsertInstanceAccountError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpsertInstanceAccountResponse> ArgoCdServiceUpsertInstanceAccount(ArgoCdServiceUpsertInstanceAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/argocd/instances/{instance_id}/accounts/{name}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpsertInstanceAccountResponse>(),
            ArgoCdServiceUpsertInstanceAccountError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upsert Instance Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1UpsertInstanceAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceUpsertInstanceAccount1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1UpsertInstanceAccountResponse> ArgoCdServiceUpsertInstanceAccount1(ArgoCdServiceUpsertInstanceAccount1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/accounts/{name}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityArgocdV1UpsertInstanceAccountResponse>(),
            ArgoCdServiceUpsertInstanceAccount1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Addon Marketplace Installs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchAddonMarketplaceInstallsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchAddonMarketplaceInstallsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchAddonMarketplaceInstallsResponse> ArgoCdServiceWatchAddonMarketplaceInstalls(ArgoCdServiceWatchAddonMarketplaceInstallsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/stream/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-marketplace-installs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchAddonMarketplaceInstallsResponse>(),
            ArgoCdServiceWatchAddonMarketplaceInstallsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Addon Marketplace Installs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchAddonMarketplaceInstallsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchAddonMarketplaceInstalls1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchAddonMarketplaceInstallsResponse> ArgoCdServiceWatchAddonMarketplaceInstalls1(ArgoCdServiceWatchAddonMarketplaceInstalls1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/stream/orgs/{organization_id}/argocd/instances/{instance_id}/addon-marketplace-installs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchAddonMarketplaceInstallsResponse>(),
            ArgoCdServiceWatchAddonMarketplaceInstalls1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Instance Addon Repos
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchInstanceAddonReposResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchInstanceAddonReposError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchInstanceAddonReposResponse> ArgoCdServiceWatchInstanceAddonRepos(ArgoCdServiceWatchInstanceAddonReposRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/stream/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addon-repos"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("addonRepoId", request.AddonRepoId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchInstanceAddonReposResponse>(),
            ArgoCdServiceWatchInstanceAddonReposError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Instance Addon Repos
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchInstanceAddonReposResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchInstanceAddonRepos1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchInstanceAddonReposResponse> ArgoCdServiceWatchInstanceAddonRepos1(ArgoCdServiceWatchInstanceAddonRepos1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/stream/orgs/{organization_id}/argocd/instances/{instance_id}/addon-repos"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("workspaceId", request.WorkspaceId), new Param("addonRepoId", request.AddonRepoId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchInstanceAddonReposResponse>(),
            ArgoCdServiceWatchInstanceAddonRepos1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Instance Addons
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchInstanceAddonsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchInstanceAddonsError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchInstanceAddonsResponse> ArgoCdServiceWatchInstanceAddons(ArgoCdServiceWatchInstanceAddonsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/stream/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/addons"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("addonId", request.AddonId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchInstanceAddonsResponse>(),
            ArgoCdServiceWatchInstanceAddonsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Instance Addons
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchInstanceAddonsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchInstanceAddons1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchInstanceAddonsResponse> ArgoCdServiceWatchInstanceAddons1(ArgoCdServiceWatchInstanceAddons1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/addons/stream/orgs/{organization_id}/argocd/instances/{instance_id}/addons"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [new Param("workspaceId", request.WorkspaceId), new Param("addonId", request.AddonId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchInstanceAddonsResponse>(),
            ArgoCdServiceWatchInstanceAddons1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Instance Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchInstanceClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchInstanceClustersError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchInstanceClustersResponse> ArgoCdServiceWatchInstanceClusters(ArgoCdServiceWatchInstanceClustersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/argocd/instances/{instance_id}/clusters"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [
                new Param("clusterId", request.ClusterId),
                new Param("minClusterName", request.MinClusterName),
                new Param("maxClusterName", request.MaxClusterName),
                new Param("workspaceId", request.WorkspaceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchInstanceClustersResponse>(),
            ArgoCdServiceWatchInstanceClustersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Instance Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchInstanceClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchInstanceClusters1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchInstanceClustersResponse> ArgoCdServiceWatchInstanceClusters1(ArgoCdServiceWatchInstanceClusters1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/stream/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances/{instance_id}/clusters"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("instance_id", request.InstanceId),
            ],
            [
                new Param("clusterId", request.ClusterId),
                new Param("minClusterName", request.MinClusterName),
                new Param("maxClusterName", request.MaxClusterName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchInstanceClustersResponse>(),
            ArgoCdServiceWatchInstanceClusters1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchInstancesError"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchInstancesResponse> ArgoCdServiceWatchInstances(ArgoCdServiceWatchInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/argocd/instances"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId), new Param("workspaceId", request.WorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchInstancesResponse>(),
            ArgoCdServiceWatchInstancesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Watch Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityArgocdV1WatchInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ArgoCdServiceWatchInstances1Error"/> when the server returns an error response.</exception>
    public Task<AkuityArgocdV1WatchInstancesResponse> ArgoCdServiceWatchInstances1(ArgoCdServiceWatchInstances1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/workspaces/{workspace_id}/argocd/instances"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [new Param("instanceId", request.InstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityArgocdV1WatchInstancesResponse>(),
            ArgoCdServiceWatchInstances1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);
}

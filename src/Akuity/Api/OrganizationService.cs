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
using Akuity.Requests.OrganizationService;

namespace Akuity.Api;

public sealed class OrganizationService
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal OrganizationService(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Team Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1AddTeamMemberResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceAddTeamMemberError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1AddTeamMemberResponse> OrganizationServiceAddTeamMember(OrganizationServiceAddTeamMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams/{team_name}/members"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("team_name", request.TeamName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1AddTeamMemberResponse>(),
            OrganizationServiceAddTeamMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Workspace Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1AddWorkspaceMemberResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceAddWorkspaceMemberError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1AddWorkspaceMemberResponse> OrganizationServiceAddWorkspaceMember(OrganizationServiceAddWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/member"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1AddWorkspaceMemberResponse>(),
            OrganizationServiceAddWorkspaceMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Billing Checkout
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1BillingCheckoutResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceBillingCheckoutError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1BillingCheckoutResponse> OrganizationServiceBillingCheckout(OrganizationServiceBillingCheckoutRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/checkout"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1BillingCheckoutResponse>(),
            OrganizationServiceBillingCheckoutError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCancelSubscriptionError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceCancelSubscription(OrganizationServiceCancelSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/billing/subscription/cancel"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceCancelSubscriptionError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateAiConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateAiConversationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateAiConversationResponse> OrganizationServiceCreateAiConversation(OrganizationServiceCreateAiConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateAiConversationResponse>(),
            OrganizationServiceCreateAiConversationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateAiConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateAiConversation1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateAiConversationResponse> OrganizationServiceCreateAiConversation1(OrganizationServiceCreateAiConversation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateAiConversationResponse>(),
            OrganizationServiceCreateAiConversation1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create AIMessage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateAiMessageError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceCreateAiMessage(OrganizationServiceCreateAiMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{conversation_id}/messages"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceCreateAiMessageError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create AIMessage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateAiMessage1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceCreateAiMessage1(OrganizationServiceCreateAiMessage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{conversation_id}/messages"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceCreateAiMessage1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateCustomRoleResponse> OrganizationServiceCreateCustomRole(OrganizationServiceCreateCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/custom-roles"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateCustomRoleResponse>(),
            OrganizationServiceCreateCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Incident
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateIncidentError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceCreateIncident(OrganizationServiceCreateIncidentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/incidents"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceCreateIncidentError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateNotificationConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateNotificationConfigError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateNotificationConfigResponse> OrganizationServiceCreateNotificationConfig(OrganizationServiceCreateNotificationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/notification-configs"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateNotificationConfigResponse>(),
            OrganizationServiceCreateNotificationConfigError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateOrganizationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateOrganizationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateOrganizationResponse> OrganizationServiceCreateOrganization(OrganizationServiceCreateOrganizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateOrganizationResponse>(),
            OrganizationServiceCreateOrganizationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Organization APIKey
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateOrganizationApiKeyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateOrganizationApiKeyError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateOrganizationApiKeyResponse> OrganizationServiceCreateOrganizationApiKey(OrganizationServiceCreateOrganizationApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/apikeys"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateOrganizationApiKeyResponse>(),
            OrganizationServiceCreateOrganizationApiKeyError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateTeamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateTeamError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateTeamResponse> OrganizationServiceCreateTeam(OrganizationServiceCreateTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateTeamResponse>(),
            OrganizationServiceCreateTeamError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateWorkspaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateWorkspaceError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateWorkspaceResponse> OrganizationServiceCreateWorkspace(OrganizationServiceCreateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateWorkspaceResponse>(),
            OrganizationServiceCreateWorkspaceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Workspace APIKey
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateWorkspaceApiKeyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateWorkspaceApiKeyError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateWorkspaceApiKeyResponse> OrganizationServiceCreateWorkspaceApiKey(OrganizationServiceCreateWorkspaceApiKeyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/workspaces/{workspace_id}/apikeys"),
            [new TemplateParam("id", request.Id), new TemplateParam("workspace_id", request.WorkspaceId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateWorkspaceApiKeyResponse>(),
            OrganizationServiceCreateWorkspaceApiKeyError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Workspace Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1CreateWorkspaceCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceCreateWorkspaceCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1CreateWorkspaceCustomRoleResponse> OrganizationServiceCreateWorkspaceCustomRole(OrganizationServiceCreateWorkspaceCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/workspaces/{workspace_id}/custom-roles"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1CreateWorkspaceCustomRoleResponse>(),
            OrganizationServiceCreateWorkspaceCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteAiConversationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteAiConversation(OrganizationServiceDeleteAiConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteAiConversationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteAiConversation1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteAiConversation1(OrganizationServiceDeleteAiConversation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteAiConversation1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteCustomRoleError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteCustomRole(OrganizationServiceDeleteCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/custom-roles/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Kubernetes Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteKubernetesResourceError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteKubernetesResource(OrganizationServiceDeleteKubernetesResourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/k8s/instances/{instance_id}/clusters/{cluster_id}/resources/{resource_id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("cluster_id", request.ClusterId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteKubernetesResourceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Kubernetes Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteKubernetesResource1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteKubernetesResource1(OrganizationServiceDeleteKubernetesResource1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/instances/{instance_id}/clusters/{cluster_id}/resources/{resource_id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("cluster_id", request.ClusterId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteKubernetesResource1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteNotificationConfigError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteNotificationConfig(OrganizationServiceDeleteNotificationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/notification-configs/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteNotificationConfigError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteOrganizationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteOrganization(OrganizationServiceDeleteOrganizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteOrganizationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Organization Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteOrganizationDomainError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteOrganizationDomain(OrganizationServiceDeleteOrganizationDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/domains/{domain}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("domain", request.Domain)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteOrganizationDomainError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete SSOConfiguration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteSsoConfigurationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteSsoConfiguration(OrganizationServiceDeleteSsoConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/sso/configuration"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteSsoConfigurationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteTeamError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteTeam(OrganizationServiceDeleteTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams/{name}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteTeamError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteWorkspaceError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteWorkspace(OrganizationServiceDeleteWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceDeleteWorkspaceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workspace Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceDeleteWorkspaceCustomRoleError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceDeleteWorkspaceCustomRole(OrganizationServiceDeleteWorkspaceCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/workspaces/{workspace_id}/custom-roles/{id}"),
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
            OrganizationServiceDeleteWorkspaceCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ensure SSOConfiguration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1EnsureSsoConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceEnsureSsoConfigurationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1EnsureSsoConfigurationResponse> OrganizationServiceEnsureSsoConfiguration(OrganizationServiceEnsureSsoConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/sso/configuration"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1EnsureSsoConfigurationResponse>(),
            OrganizationServiceEnsureSsoConfigurationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAiConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAiConversationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAiConversationResponse> OrganizationServiceGetAiConversation(OrganizationServiceGetAiConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAiConversationResponse>(),
            OrganizationServiceGetAiConversationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIConversation Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAiConversationStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAiConversationStreamError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAiConversationStreamResponse> OrganizationServiceGetAiConversationStream(OrganizationServiceGetAiConversationStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/ai/conversations/{id}/messages"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAiConversationStreamResponse>(),
            OrganizationServiceGetAiConversationStreamError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIConversation Stream
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAiConversationStreamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAiConversationStream1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAiConversationStreamResponse> OrganizationServiceGetAiConversationStream1(OrganizationServiceGetAiConversationStream1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/stream/orgs/{organization_id}/ai/conversations/{id}/messages"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAiConversationStreamResponse>(),
            OrganizationServiceGetAiConversationStream1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAiConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAiConversation1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAiConversationResponse> OrganizationServiceGetAiConversation1(OrganizationServiceGetAiConversation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAiConversationResponse>(),
            OrganizationServiceGetAiConversation1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIModels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAiModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAiModelsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAiModelsResponse> OrganizationServiceGetAiModels(OrganizationServiceGetAiModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/models"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAiModelsResponse>(),
            OrganizationServiceGetAiModelsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIModels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAiModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAiModels1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAiModelsResponse> OrganizationServiceGetAiModels1(OrganizationServiceGetAiModels1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/models"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAiModelsResponse>(),
            OrganizationServiceGetAiModels1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIProvider Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAiProviderModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAiProviderModelsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAiProviderModelsResponse> OrganizationServiceGetAiProviderModels(OrganizationServiceGetAiProviderModelsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/provider-models/{provider}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("provider", request.Provider),
            ],
            [
                new Param("instanceId", request.InstanceId),
                new Param("kargoInstanceId", request.KargoInstanceId),
                new Param("apiBase", request.ApiBase),
                new Param("apiKey", request.ApiKey),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAiProviderModelsResponse>(),
            OrganizationServiceGetAiProviderModelsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get AIProvider Models
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAiProviderModelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAiProviderModels1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAiProviderModelsResponse> OrganizationServiceGetAiProviderModels1(OrganizationServiceGetAiProviderModels1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/provider-models/{provider}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("provider", request.Provider),
            ],
            [
                new Param("instanceId", request.InstanceId),
                new Param("kargoInstanceId", request.KargoInstanceId),
                new Param("apiBase", request.ApiBase),
                new Param("apiKey", request.ApiKey),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAiProviderModelsResponse>(),
            OrganizationServiceGetAiProviderModels1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Audit Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAuditLogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAuditLogsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAuditLogsResponse> OrganizationServiceGetAuditLogs(OrganizationServiceGetAuditLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/audit-logs"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAuditLogsResponse>(),
            OrganizationServiceGetAuditLogsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Audit Logs In CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAuditLogsInCsvError"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceGetAuditLogsInCsv(OrganizationServiceGetAuditLogsInCsvRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/csv-audit-logs"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceGetAuditLogsInCsvError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Available Addons
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetAvailableAddonsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetAvailableAddonsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetAvailableAddonsResponse> OrganizationServiceGetAvailableAddons(OrganizationServiceGetAvailableAddonsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/billing/{plan}/addons"),
            [new TemplateParam("id", request.Id), new TemplateParam("plan", request.Plan)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetAvailableAddonsResponse>(),
            OrganizationServiceGetAvailableAddonsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetCustomRoleResponse> OrganizationServiceGetCustomRole(OrganizationServiceGetCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/custom-roles/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetCustomRoleResponse>(),
            OrganizationServiceGetCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Customer Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetCustomerDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetCustomerDetailsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetCustomerDetailsResponse> OrganizationServiceGetCustomerDetails(OrganizationServiceGetCustomerDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/billing/customer"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetCustomerDetailsResponse>(),
            OrganizationServiceGetCustomerDetailsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Feature Statuses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetFeatureStatusesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetFeatureStatusesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetFeatureStatusesResponse> OrganizationServiceGetFeatureStatuses(OrganizationServiceGetFeatureStatusesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/feature-statuses"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetFeatureStatusesResponse>(),
            OrganizationServiceGetFeatureStatusesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kube Vision Usage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubeVisionUsageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubeVisionUsageError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubeVisionUsageResponse> OrganizationServiceGetKubeVisionUsage(OrganizationServiceGetKubeVisionUsageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/usage"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubeVisionUsageResponse>(),
            OrganizationServiceGetKubeVisionUsageError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kube Vision Usage To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubeVisionUsageToCsvError"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceGetKubeVisionUsageToCsv(OrganizationServiceGetKubeVisionUsageToCsvRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/k8s/usage-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceGetKubeVisionUsageToCsvError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Assistant Suggestion
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesAssistantSuggestionError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse> OrganizationServiceGetKubernetesAssistantSuggestion(OrganizationServiceGetKubernetesAssistantSuggestionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/resources/{resource_id}/assistant-suggestion"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse>(),
            OrganizationServiceGetKubernetesAssistantSuggestionError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Assistant Suggestion
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesAssistantSuggestion1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse> OrganizationServiceGetKubernetesAssistantSuggestion1(OrganizationServiceGetKubernetesAssistantSuggestion1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resources/{resource_id}/assistant-suggestion"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesAssistantSuggestionResponse>(),
            OrganizationServiceGetKubernetesAssistantSuggestion1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Cluster Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesClusterDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesClusterDetailError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesClusterDetailResponse> OrganizationServiceGetKubernetesClusterDetail(OrganizationServiceGetKubernetesClusterDetailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/instances/{instance_id}/clusters/{cluster_id}/detail"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("cluster_id", request.ClusterId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesClusterDetailResponse>(),
            OrganizationServiceGetKubernetesClusterDetailError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Cluster Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesClusterDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesClusterDetail1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesClusterDetailResponse> OrganizationServiceGetKubernetesClusterDetail1(OrganizationServiceGetKubernetesClusterDetail1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/instances/{instance_id}/clusters/{cluster_id}/detail"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("instance_id", request.InstanceId),
                new TemplateParam("cluster_id", request.ClusterId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesClusterDetailResponse>(),
            OrganizationServiceGetKubernetesClusterDetail1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Container
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesContainerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesContainerError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesContainerResponse> OrganizationServiceGetKubernetesContainer(OrganizationServiceGetKubernetesContainerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/containers/{container_id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("container_id", request.ContainerId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesContainerResponse>(),
            OrganizationServiceGetKubernetesContainerError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Container
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesContainerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesContainer1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesContainerResponse> OrganizationServiceGetKubernetesContainer1(OrganizationServiceGetKubernetesContainer1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/containers/{container_id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("container_id", request.ContainerId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesContainerResponse>(),
            OrganizationServiceGetKubernetesContainer1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesEventsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesEventsResponse> OrganizationServiceGetKubernetesEvents(OrganizationServiceGetKubernetesEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/resources/{resource_id}/events"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesEventsResponse>(),
            OrganizationServiceGetKubernetesEventsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesEvents1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesEventsResponse> OrganizationServiceGetKubernetesEvents1(OrganizationServiceGetKubernetesEvents1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resources/{resource_id}/events"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesEventsResponse>(),
            OrganizationServiceGetKubernetesEvents1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Image Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesImageDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesImageDetailError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesImageDetailResponse> OrganizationServiceGetKubernetesImageDetail(OrganizationServiceGetKubernetesImageDetailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/images/detail"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterId", request.ClusterId),
                new Param("imageId", request.ImageId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesImageDetailResponse>(),
            OrganizationServiceGetKubernetesImageDetailError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Image Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesImageDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesImageDetail1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesImageDetailResponse> OrganizationServiceGetKubernetesImageDetail1(OrganizationServiceGetKubernetesImageDetail1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/images/detail"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterId", request.ClusterId),
                new Param("imageId", request.ImageId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesImageDetailResponse>(),
            OrganizationServiceGetKubernetesImageDetail1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesLogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesLogsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesLogsResponse> OrganizationServiceGetKubernetesLogs(OrganizationServiceGetKubernetesLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/k8s/resources/{resource_id}/logs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterId", request.ClusterId),
                new Param("sinceSeconds", request.SinceSeconds),
                new Param("tailLines", request.TailLines),
                new Param("follow", request.Follow),
                new Param("previous", request.Previous),
                new Param("filter", request.Filter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesLogsResponse>(),
            OrganizationServiceGetKubernetesLogsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesLogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesLogs1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesLogsResponse> OrganizationServiceGetKubernetesLogs1(OrganizationServiceGetKubernetesLogs1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/stream/orgs/{organization_id}/k8s/resources/{resource_id}/logs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterId", request.ClusterId),
                new Param("sinceSeconds", request.SinceSeconds),
                new Param("tailLines", request.TailLines),
                new Param("follow", request.Follow),
                new Param("previous", request.Previous),
                new Param("filter", request.Filter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesLogsResponse>(),
            OrganizationServiceGetKubernetesLogs1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Manifest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesManifestResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesManifestError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesManifestResponse> OrganizationServiceGetKubernetesManifest(OrganizationServiceGetKubernetesManifestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/resources/{resource_id}/manifest"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesManifestResponse>(),
            OrganizationServiceGetKubernetesManifestError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Manifest
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesManifestResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesManifest1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesManifestResponse> OrganizationServiceGetKubernetesManifest1(OrganizationServiceGetKubernetesManifest1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resources/{resource_id}/manifest"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesManifestResponse>(),
            OrganizationServiceGetKubernetesManifest1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Namespace Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesNamespaceDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesNamespaceDetailError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesNamespaceDetailResponse> OrganizationServiceGetKubernetesNamespaceDetail(OrganizationServiceGetKubernetesNamespaceDetailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/namespaces-details/{namespace_id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("namespace_id", request.NamespaceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesNamespaceDetailResponse>(),
            OrganizationServiceGetKubernetesNamespaceDetailError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Namespace Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesNamespaceDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesNamespaceDetail1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesNamespaceDetailResponse> OrganizationServiceGetKubernetesNamespaceDetail1(OrganizationServiceGetKubernetesNamespaceDetail1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/namespaces-details/{namespace_id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("namespace_id", request.NamespaceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesNamespaceDetailResponse>(),
            OrganizationServiceGetKubernetesNamespaceDetail1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Node
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesNodeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesNodeError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesNodeResponse> OrganizationServiceGetKubernetesNode(OrganizationServiceGetKubernetesNodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/nodes/{node_id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("node_id", request.NodeId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesNodeResponse>(),
            OrganizationServiceGetKubernetesNodeError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Node
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesNodeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesNode1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesNodeResponse> OrganizationServiceGetKubernetesNode1(OrganizationServiceGetKubernetesNode1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/nodes/{node_id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("node_id", request.NodeId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesNodeResponse>(),
            OrganizationServiceGetKubernetesNode1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Pod
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesPodResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesPodError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesPodResponse> OrganizationServiceGetKubernetesPod(OrganizationServiceGetKubernetesPodRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/pods/{pod_id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("pod_id", request.PodId)],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesPodResponse>(),
            OrganizationServiceGetKubernetesPodError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Pod
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesPodResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesPod1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesPodResponse> OrganizationServiceGetKubernetesPod1(OrganizationServiceGetKubernetesPod1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/pods/{pod_id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("pod_id", request.PodId)],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesPodResponse>(),
            OrganizationServiceGetKubernetesPod1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Resource Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesResourceDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesResourceDetailError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesResourceDetailResponse> OrganizationServiceGetKubernetesResourceDetail(OrganizationServiceGetKubernetesResourceDetailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/resources/{resource_id}/detail"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesResourceDetailResponse>(),
            OrganizationServiceGetKubernetesResourceDetailError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Resource Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesResourceDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesResourceDetail1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesResourceDetailResponse> OrganizationServiceGetKubernetesResourceDetail1(OrganizationServiceGetKubernetesResourceDetail1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resources/{resource_id}/detail"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesResourceDetailResponse>(),
            OrganizationServiceGetKubernetesResourceDetail1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Resource Diff
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesResourceDiffResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesResourceDiffError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesResourceDiffResponse> OrganizationServiceGetKubernetesResourceDiff(OrganizationServiceGetKubernetesResourceDiffRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/resources/{resource_id}/diff"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesResourceDiffResponse>(),
            OrganizationServiceGetKubernetesResourceDiffError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Resource Diff
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesResourceDiffResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesResourceDiff1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesResourceDiffResponse> OrganizationServiceGetKubernetesResourceDiff1(OrganizationServiceGetKubernetesResourceDiff1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resources/{resource_id}/diff"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [new Param("instanceId", request.InstanceId), new Param("clusterId", request.ClusterId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesResourceDiffResponse>(),
            OrganizationServiceGetKubernetesResourceDiff1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesSummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesSummaryError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesSummaryResponse> OrganizationServiceGetKubernetesSummary(OrganizationServiceGetKubernetesSummaryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/summary"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesSummaryResponse>(),
            OrganizationServiceGetKubernetesSummaryError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kubernetes Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetKubernetesSummaryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetKubernetesSummary1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetKubernetesSummaryResponse> OrganizationServiceGetKubernetesSummary1(OrganizationServiceGetKubernetesSummary1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/summary"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId), new Param("kargoInstanceId", request.KargoInstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetKubernetesSummaryResponse>(),
            OrganizationServiceGetKubernetesSummary1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetNotificationConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetNotificationConfigError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetNotificationConfigResponse> OrganizationServiceGetNotificationConfig(OrganizationServiceGetNotificationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/notification-configs/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetNotificationConfigResponse>(),
            OrganizationServiceGetNotificationConfigError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Notification Delivery History Detail
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetNotificationDeliveryHistoryDetailError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse> OrganizationServiceGetNotificationDeliveryHistoryDetail(OrganizationServiceGetNotificationDeliveryHistoryDetailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/notification-configs/{config_id}/delivery-history/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("config_id", request.ConfigId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetNotificationDeliveryHistoryDetailResponse>(),
            OrganizationServiceGetNotificationDeliveryHistoryDetailError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get OIDCMap
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetOidcMapResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetOidcMapError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetOidcMapResponse> OrganizationServiceGetOidcMap(OrganizationServiceGetOidcMapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/oidc-map"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetOidcMapResponse>(),
            OrganizationServiceGetOidcMapError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetOrganizationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetOrganizationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetOrganizationResponse> OrganizationServiceGetOrganization(OrganizationServiceGetOrganizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("idType", request.IdType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetOrganizationResponse>(),
            OrganizationServiceGetOrganizationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Organization Permissions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetOrganizationPermissionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetOrganizationPermissionsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetOrganizationPermissionsResponse> OrganizationServiceGetOrganizationPermissions(OrganizationServiceGetOrganizationPermissionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/permissions"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetOrganizationPermissionsResponse>(),
            OrganizationServiceGetOrganizationPermissionsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get SSOConfiguration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetSsoConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetSsoConfigurationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetSsoConfigurationResponse> OrganizationServiceGetSsoConfiguration(OrganizationServiceGetSsoConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/sso/configuration"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetSsoConfigurationResponse>(),
            OrganizationServiceGetSsoConfigurationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetTeamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetTeamError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetTeamResponse> OrganizationServiceGetTeam(OrganizationServiceGetTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams/{name}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetTeamResponse>(),
            OrganizationServiceGetTeamError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Team Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetTeamMemberResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetTeamMemberError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetTeamMemberResponse> OrganizationServiceGetTeamMember(OrganizationServiceGetTeamMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams/{team_name}/members/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("team_name", request.TeamName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetTeamMemberResponse>(),
            OrganizationServiceGetTeamMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Team OIDCMap
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetTeamOidcMapResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetTeamOidcMapError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetTeamOidcMapResponse> OrganizationServiceGetTeamOidcMap(OrganizationServiceGetTeamOidcMapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/teams-oidc-map"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetTeamOidcMapResponse>(),
            OrganizationServiceGetTeamOidcMapError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get User Role In Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetUserRoleInOrganizationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetUserRoleInOrganizationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetUserRoleInOrganizationResponse> OrganizationServiceGetUserRoleInOrganization(OrganizationServiceGetUserRoleInOrganizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/role"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetUserRoleInOrganizationResponse>(),
            OrganizationServiceGetUserRoleInOrganizationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetWorkspaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetWorkspaceError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetWorkspaceResponse> OrganizationServiceGetWorkspace(OrganizationServiceGetWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetWorkspaceResponse>(),
            OrganizationServiceGetWorkspaceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workspace Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetWorkspaceCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetWorkspaceCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetWorkspaceCustomRoleResponse> OrganizationServiceGetWorkspaceCustomRole(OrganizationServiceGetWorkspaceCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/workspaces/{workspace_id}/custom-roles/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetWorkspaceCustomRoleResponse>(),
            OrganizationServiceGetWorkspaceCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workspace Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1GetWorkspaceMemberResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceGetWorkspaceMemberError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1GetWorkspaceMemberResponse> OrganizationServiceGetWorkspaceMember(OrganizationServiceGetWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/members/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1GetWorkspaceMemberResponse>(),
            OrganizationServiceGetWorkspaceMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Invite Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceInviteMembersError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceInviteMembers(OrganizationServiceInviteMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/members/invite"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceInviteMembersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Join Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1JoinOrganizationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceJoinOrganizationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1JoinOrganizationResponse> OrganizationServiceJoinOrganization(OrganizationServiceJoinOrganizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/join"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1JoinOrganizationResponse>(),
            OrganizationServiceJoinOrganizationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AIConversation Suggestions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAiConversationSuggestionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAiConversationSuggestionsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAiConversationSuggestionsResponse> OrganizationServiceListAiConversationSuggestions(OrganizationServiceListAiConversationSuggestionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{conversation_id}/suggestions"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1ListAiConversationSuggestionsResponse>(),
            OrganizationServiceListAiConversationSuggestionsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AIConversation Suggestions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAiConversationSuggestionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAiConversationSuggestions1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAiConversationSuggestionsResponse> OrganizationServiceListAiConversationSuggestions1(OrganizationServiceListAiConversationSuggestions1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{conversation_id}/suggestions"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1ListAiConversationSuggestionsResponse>(),
            OrganizationServiceListAiConversationSuggestions1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AIConversations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAiConversationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAiConversationsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAiConversationsResponse> OrganizationServiceListAiConversations(OrganizationServiceListAiConversationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("incidentOnly", request.IncidentOnly),
                new Param("incidentStatus", request.IncidentStatus),
                new Param("application", request.Application),
                new Param("namespace", request.Namespace),
                new Param("titleContains", request.TitleContains),
                new Param("offset", request.Offset),
                new Param("limit", request.Limit),
                new Param("clusterId", request.ClusterId),
                new Param("kargoProject", request.KargoProject),
                new Param("kargoInstanceId", request.KargoInstanceId),
                new Param("scheduledTaskOnly", request.ScheduledTaskOnly),
                new Param("scheduledTaskStatus", request.ScheduledTaskStatus),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("hasUserInteractions", request.HasUserInteractions),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListAiConversationsResponse>(),
            OrganizationServiceListAiConversationsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AIConversations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAiConversationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAiConversations1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAiConversationsResponse> OrganizationServiceListAiConversations1(OrganizationServiceListAiConversations1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("incidentOnly", request.IncidentOnly),
                new Param("incidentStatus", request.IncidentStatus),
                new Param("application", request.Application),
                new Param("namespace", request.Namespace),
                new Param("titleContains", request.TitleContains),
                new Param("offset", request.Offset),
                new Param("limit", request.Limit),
                new Param("clusterId", request.ClusterId),
                new Param("kargoProject", request.KargoProject),
                new Param("kargoInstanceId", request.KargoInstanceId),
                new Param("scheduledTaskOnly", request.ScheduledTaskOnly),
                new Param("scheduledTaskStatus", request.ScheduledTaskStatus),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("hasUserInteractions", request.HasUserInteractions),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListAiConversationsResponse>(),
            OrganizationServiceListAiConversations1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AITools
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAiToolsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAiToolsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAiToolsResponse> OrganizationServiceListAiTools(OrganizationServiceListAiToolsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/tools"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListAiToolsResponse>(),
            OrganizationServiceListAiToolsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List AITools
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAiToolsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAiTools1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAiToolsResponse> OrganizationServiceListAiTools1(OrganizationServiceListAiTools1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/tools"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListAiToolsResponse>(),
            OrganizationServiceListAiTools1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Argo CDApplications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListArgoCdApplicationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListArgoCdApplicationsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListArgoCdApplicationsResponse> OrganizationServiceListArgoCdApplications(OrganizationServiceListArgoCdApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/applications"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("filler", request.Filler),
                new Param("clusterLabelSelector", request.ClusterLabelSelector),
                new Param("search", request.Search),
                new Param("groupBy", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListArgoCdApplicationsResponse>(),
            OrganizationServiceListArgoCdApplicationsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Argo CDApplications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListArgoCdApplicationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListArgoCdApplications1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListArgoCdApplicationsResponse> OrganizationServiceListArgoCdApplications1(OrganizationServiceListArgoCdApplications1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/applications"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("filler", request.Filler),
                new Param("clusterLabelSelector", request.ClusterLabelSelector),
                new Param("search", request.Search),
                new Param("groupBy", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListArgoCdApplicationsResponse>(),
            OrganizationServiceListArgoCdApplications1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Argocd Instances Quota
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListArgocdInstancesQuotaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListArgocdInstancesQuotaError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListArgocdInstancesQuotaResponse> OrganizationServiceListArgocdInstancesQuota(OrganizationServiceListArgocdInstancesQuotaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/instances/quota"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListArgocdInstancesQuotaResponse>(),
            OrganizationServiceListArgocdInstancesQuotaError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Audit Logs Archives
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAuditLogsArchivesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAuditLogsArchivesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAuditLogsArchivesResponse> OrganizationServiceListAuditLogsArchives(OrganizationServiceListAuditLogsArchivesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/audit-logs-archives"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListAuditLogsArchivesResponse>(),
            OrganizationServiceListAuditLogsArchivesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Authenticated User Organizations
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAuthenticatedUserOrganizationsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse> OrganizationServiceListAuthenticatedUserOrganizations(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListAuthenticatedUserOrganizationsResponse>(),
            OrganizationServiceListAuthenticatedUserOrganizationsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Available Plans
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListAvailablePlansResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListAvailablePlansError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListAvailablePlansResponse> OrganizationServiceListAvailablePlans(OrganizationServiceListAvailablePlansRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/billing/plans"),
            [],
            [new Param("id", request.Id)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListAvailablePlansResponse>(),
            OrganizationServiceListAvailablePlansError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Roles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListCustomRolesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListCustomRolesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListCustomRolesResponse> OrganizationServiceListCustomRoles(OrganizationServiceListCustomRolesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/custom-roles"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListCustomRolesResponse>(),
            OrganizationServiceListCustomRolesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kargo Instances Quota
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKargoInstancesQuotaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKargoInstancesQuotaError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKargoInstancesQuotaResponse> OrganizationServiceListKargoInstancesQuota(OrganizationServiceListKargoInstancesQuotaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo-instances/quota"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKargoInstancesQuotaResponse>(),
            OrganizationServiceListKargoInstancesQuotaError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Audit Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesAuditLogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesAuditLogsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesAuditLogsResponse> OrganizationServiceListKubernetesAuditLogs(OrganizationServiceListKubernetesAuditLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/resources/{resource_id}/audit-logs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterId", request.ClusterId),
                new Param("actorId", request.ActorId),
                new Param("action", request.Action),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesAuditLogsResponse>(),
            OrganizationServiceListKubernetesAuditLogsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Audit Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesAuditLogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesAuditLogs1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesAuditLogsResponse> OrganizationServiceListKubernetesAuditLogs1(OrganizationServiceListKubernetesAuditLogs1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resources/{resource_id}/audit-logs"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterId", request.ClusterId),
                new Param("actorId", request.ActorId),
                new Param("action", request.Action),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesAuditLogsResponse>(),
            OrganizationServiceListKubernetesAuditLogs1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Containers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesContainersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesContainersError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesContainersResponse> OrganizationServiceListKubernetesContainers(OrganizationServiceListKubernetesContainersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/containers"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("podId", request.PodId),
                new Param("orderBy", request.OrderBy),
                new Param("image", request.Image),
                new Param("imageTag", request.ImageTag),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("nameContains", request.NameContains),
                new Param("status", request.Status),
                new Param("type", request.Type),
                new Param("imageDigest", request.ImageDigest),
                new Param("namespace", request.Namespace),
                new Param("podName", request.PodName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesContainersResponse>(),
            OrganizationServiceListKubernetesContainersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Containers To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesContainersToCsvError"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceListKubernetesContainersToCsv(OrganizationServiceListKubernetesContainersToCsvRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/k8s/containers-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("podId", request.PodId),
                new Param("orderBy", request.OrderBy),
                new Param("image", request.Image),
                new Param("imageTag", request.ImageTag),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("nameContains", request.NameContains),
                new Param("status", request.Status),
                new Param("type", request.Type),
                new Param("imageDigest", request.ImageDigest),
                new Param("namespace", request.Namespace),
                new Param("podName", request.PodName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceListKubernetesContainersToCsvError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Containers To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesContainersToCsv1Error"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceListKubernetesContainersToCsv1(OrganizationServiceListKubernetesContainersToCsv1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/stream/orgs/{organization_id}/k8s/containers-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("podId", request.PodId),
                new Param("orderBy", request.OrderBy),
                new Param("image", request.Image),
                new Param("imageTag", request.ImageTag),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("nameContains", request.NameContains),
                new Param("status", request.Status),
                new Param("type", request.Type),
                new Param("imageDigest", request.ImageDigest),
                new Param("namespace", request.Namespace),
                new Param("podName", request.PodName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceListKubernetesContainersToCsv1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Containers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesContainersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesContainers1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesContainersResponse> OrganizationServiceListKubernetesContainers1(OrganizationServiceListKubernetesContainers1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/containers"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("podId", request.PodId),
                new Param("orderBy", request.OrderBy),
                new Param("image", request.Image),
                new Param("imageTag", request.ImageTag),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("nameContains", request.NameContains),
                new Param("status", request.Status),
                new Param("type", request.Type),
                new Param("imageDigest", request.ImageDigest),
                new Param("namespace", request.Namespace),
                new Param("podName", request.PodName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesContainersResponse>(),
            OrganizationServiceListKubernetesContainers1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Deprecated APIs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesDeprecatedApIsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse> OrganizationServiceListKubernetesDeprecatedApIs(OrganizationServiceListKubernetesDeprecatedApIsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/deprecated-apis"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("orderBy", request.OrderBy),
                new Param("group", request.Group),
                new Param("version", request.Version),
                new Param("kind", request.Kind),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("apiVersionContains", request.ApiVersionContains),
                new Param("severity", request.Severity),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse>(),
            OrganizationServiceListKubernetesDeprecatedApIsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Deprecated APIs To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesDeprecatedApIsToCsvError"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceListKubernetesDeprecatedApIsToCsv(OrganizationServiceListKubernetesDeprecatedApIsToCsvRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/k8s/deprecated-apis-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("orderBy", request.OrderBy),
                new Param("group", request.Group),
                new Param("version", request.Version),
                new Param("kind", request.Kind),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("apiVersionContains", request.ApiVersionContains),
                new Param("severity", request.Severity),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceListKubernetesDeprecatedApIsToCsvError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Deprecated APIs To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesDeprecatedApIsToCsv1Error"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceListKubernetesDeprecatedApIsToCsv1(OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/stream/orgs/{organization_id}/k8s/deprecated-apis-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("orderBy", request.OrderBy),
                new Param("group", request.Group),
                new Param("version", request.Version),
                new Param("kind", request.Kind),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("apiVersionContains", request.ApiVersionContains),
                new Param("severity", request.Severity),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceListKubernetesDeprecatedApIsToCsv1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Deprecated APIs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesDeprecatedApIs1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse> OrganizationServiceListKubernetesDeprecatedApIs1(OrganizationServiceListKubernetesDeprecatedApIs1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/deprecated-apis"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("orderBy", request.OrderBy),
                new Param("group", request.Group),
                new Param("version", request.Version),
                new Param("kind", request.Kind),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("apiVersionContains", request.ApiVersionContains),
                new Param("severity", request.Severity),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesDeprecatedApIsResponse>(),
            OrganizationServiceListKubernetesDeprecatedApIs1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Enabled Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesEnabledClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesEnabledClustersError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesEnabledClustersResponse> OrganizationServiceListKubernetesEnabledClusters(OrganizationServiceListKubernetesEnabledClustersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/clusters"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId), new Param("hasDeprecatedApis", request.HasDeprecatedApis)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesEnabledClustersResponse>(),
            OrganizationServiceListKubernetesEnabledClustersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Enabled Clusters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesEnabledClustersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesEnabledClusters1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesEnabledClustersResponse> OrganizationServiceListKubernetesEnabledClusters1(OrganizationServiceListKubernetesEnabledClusters1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/clusters"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId), new Param("hasDeprecatedApis", request.HasDeprecatedApis)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesEnabledClustersResponse>(),
            OrganizationServiceListKubernetesEnabledClusters1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Images
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesImagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesImagesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesImagesResponse> OrganizationServiceListKubernetesImages(OrganizationServiceListKubernetesImagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/images"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("orderBy", request.OrderBy),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("nameContains", request.NameContains),
                new Param("digest", request.Digest),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesImagesResponse>(),
            OrganizationServiceListKubernetesImagesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Images To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesImagesToCsvError"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceListKubernetesImagesToCsv(OrganizationServiceListKubernetesImagesToCsvRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/k8s/images-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("orderBy", request.OrderBy),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("nameContains", request.NameContains),
                new Param("digest", request.Digest),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceListKubernetesImagesToCsvError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Images To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesImagesToCsv1Error"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceListKubernetesImagesToCsv1(OrganizationServiceListKubernetesImagesToCsv1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/stream/orgs/{organization_id}/k8s/images-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("orderBy", request.OrderBy),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("nameContains", request.NameContains),
                new Param("digest", request.Digest),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceListKubernetesImagesToCsv1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Images
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesImagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesImages1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesImagesResponse> OrganizationServiceListKubernetesImages1(OrganizationServiceListKubernetesImages1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/images"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("orderBy", request.OrderBy),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("nameContains", request.NameContains),
                new Param("digest", request.Digest),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesImagesResponse>(),
            OrganizationServiceListKubernetesImages1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Namespaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesNamespacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesNamespacesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesNamespacesResponse> OrganizationServiceListKubernetesNamespaces(OrganizationServiceListKubernetesNamespacesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/namespaces"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("nodeName", request.NodeName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesNamespacesResponse>(),
            OrganizationServiceListKubernetesNamespacesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Namespaces Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesNamespacesDetailsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse> OrganizationServiceListKubernetesNamespacesDetails(OrganizationServiceListKubernetesNamespacesDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/namespaces-details"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("groupBy", request.GroupBy),
                new Param("filler", request.Filler),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse>(),
            OrganizationServiceListKubernetesNamespacesDetailsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Namespaces Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesNamespacesDetails1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse> OrganizationServiceListKubernetesNamespacesDetails1(OrganizationServiceListKubernetesNamespacesDetails1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/namespaces-details"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("groupBy", request.GroupBy),
                new Param("filler", request.Filler),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesNamespacesDetailsResponse>(),
            OrganizationServiceListKubernetesNamespacesDetails1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Namespaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesNamespacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesNamespaces1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesNamespacesResponse> OrganizationServiceListKubernetesNamespaces1(OrganizationServiceListKubernetesNamespaces1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/namespaces"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("nodeName", request.NodeName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesNamespacesResponse>(),
            OrganizationServiceListKubernetesNamespaces1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Nodes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesNodesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesNodesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesNodesResponse> OrganizationServiceListKubernetesNodes(OrganizationServiceListKubernetesNodesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/nodes"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("groupBy", request.GroupBy),
                new Param("filler", request.Filler),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesNodesResponse>(),
            OrganizationServiceListKubernetesNodesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Nodes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesNodesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesNodes1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesNodesResponse> OrganizationServiceListKubernetesNodes1(OrganizationServiceListKubernetesNodes1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/nodes"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("groupBy", request.GroupBy),
                new Param("filler", request.Filler),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesNodesResponse>(),
            OrganizationServiceListKubernetesNodes1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Pods
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesPodsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesPodsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesPodsResponse> OrganizationServiceListKubernetesPods(OrganizationServiceListKubernetesPodsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/pods"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("groupBy", request.GroupBy),
                new Param("filler", request.Filler),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesPodsResponse>(),
            OrganizationServiceListKubernetesPodsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Pods
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesPodsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesPods1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesPodsResponse> OrganizationServiceListKubernetesPods1(OrganizationServiceListKubernetesPods1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/pods"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("groupBy", request.GroupBy),
                new Param("filler", request.Filler),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesPodsResponse>(),
            OrganizationServiceListKubernetesPods1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Resource Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesResourceTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesResourceTypesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesResourceTypesResponse> OrganizationServiceListKubernetesResourceTypes(OrganizationServiceListKubernetesResourceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/resource-types"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesResourceTypesResponse>(),
            OrganizationServiceListKubernetesResourceTypesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Resource Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesResourceTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesResourceTypes1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesResourceTypesResponse> OrganizationServiceListKubernetesResourceTypes1(OrganizationServiceListKubernetesResourceTypes1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resource-types"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("instanceId", request.InstanceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesResourceTypesResponse>(),
            OrganizationServiceListKubernetesResourceTypes1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesResourcesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesResourcesResponse> OrganizationServiceListKubernetesResources(OrganizationServiceListKubernetesResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/resources"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("namespaces", request.Namespaces),
                new Param("kind", request.Kind),
                new Param("group", request.Group),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("ownerId", request.OwnerId),
                new Param("nameContains", request.NameContains),
                new Param("orderBy", request.OrderBy),
                new Param("version", request.Version),
                new Param("where", request.Where),
                new Param("hasDeletionTimestamp", request.HasDeletionTimestamp),
                new Param("treeView", request.TreeView),
                new Param("name", request.Name),
                new Param("treeViewNameContains", request.TreeViewNameContains),
                new Param("treeViewResourceKinds", request.TreeViewResourceKinds),
                new Param("treeViewHealthStatuses", request.TreeViewHealthStatuses),
                new Param("healthStatuses", request.HealthStatuses),
                new Param("labels", request.Labels),
                new Param("annotations", request.Annotations),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesResourcesResponse>(),
            OrganizationServiceListKubernetesResourcesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Resources To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesResourcesToCsvError"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceListKubernetesResourcesToCsv(OrganizationServiceListKubernetesResourcesToCsvRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/stream/orgs/{organization_id}/k8s/resources-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("namespaces", request.Namespaces),
                new Param("kind", request.Kind),
                new Param("group", request.Group),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("ownerId", request.OwnerId),
                new Param("nameContains", request.NameContains),
                new Param("orderBy", request.OrderBy),
                new Param("version", request.Version),
                new Param("where", request.Where),
                new Param("hasDeletionTimestamp", request.HasDeletionTimestamp),
                new Param("treeView", request.TreeView),
                new Param("name", request.Name),
                new Param("treeViewNameContains", request.TreeViewNameContains),
                new Param("treeViewResourceKinds", request.TreeViewResourceKinds),
                new Param("treeViewHealthStatuses", request.TreeViewHealthStatuses),
                new Param("healthStatuses", request.HealthStatuses),
                new Param("labels", request.Labels),
                new Param("annotations", request.Annotations),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceListKubernetesResourcesToCsvError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Resources To CSV
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesResourcesToCsv1Error"/> when the server returns an error response.</exception>
    public Task<string> OrganizationServiceListKubernetesResourcesToCsv1(OrganizationServiceListKubernetesResourcesToCsv1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/stream/orgs/{organization_id}/k8s/resources-csv"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("namespaces", request.Namespaces),
                new Param("kind", request.Kind),
                new Param("group", request.Group),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("ownerId", request.OwnerId),
                new Param("nameContains", request.NameContains),
                new Param("orderBy", request.OrderBy),
                new Param("version", request.Version),
                new Param("where", request.Where),
                new Param("hasDeletionTimestamp", request.HasDeletionTimestamp),
                new Param("treeView", request.TreeView),
                new Param("name", request.Name),
                new Param("treeViewNameContains", request.TreeViewNameContains),
                new Param("treeViewResourceKinds", request.TreeViewResourceKinds),
                new Param("treeViewHealthStatuses", request.TreeViewHealthStatuses),
                new Param("healthStatuses", request.HealthStatuses),
                new Param("labels", request.Labels),
                new Param("annotations", request.Annotations),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            OrganizationServiceListKubernetesResourcesToCsv1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesResources1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesResourcesResponse> OrganizationServiceListKubernetesResources1(OrganizationServiceListKubernetesResources1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resources"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("namespaces", request.Namespaces),
                new Param("kind", request.Kind),
                new Param("group", request.Group),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("ownerId", request.OwnerId),
                new Param("nameContains", request.NameContains),
                new Param("orderBy", request.OrderBy),
                new Param("version", request.Version),
                new Param("where", request.Where),
                new Param("hasDeletionTimestamp", request.HasDeletionTimestamp),
                new Param("treeView", request.TreeView),
                new Param("name", request.Name),
                new Param("treeViewNameContains", request.TreeViewNameContains),
                new Param("treeViewResourceKinds", request.TreeViewResourceKinds),
                new Param("treeViewHealthStatuses", request.TreeViewHealthStatuses),
                new Param("healthStatuses", request.HealthStatuses),
                new Param("labels", request.Labels),
                new Param("annotations", request.Annotations),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesResourcesResponse>(),
            OrganizationServiceListKubernetesResources1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Timeline Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesTimelineEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesTimelineEventsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesTimelineEventsResponse> OrganizationServiceListKubernetesTimelineEvents(OrganizationServiceListKubernetesTimelineEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/timeline-events"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("namespaces", request.Namespaces),
                new Param("timelineResourceIds", request.TimelineResourceIds),
                new Param("applicationNames", request.ApplicationNames),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesTimelineEventsResponse>(),
            OrganizationServiceListKubernetesTimelineEventsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Timeline Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesTimelineEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesTimelineEvents1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesTimelineEventsResponse> OrganizationServiceListKubernetesTimelineEvents1(OrganizationServiceListKubernetesTimelineEvents1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/timeline-events"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("namespaces", request.Namespaces),
                new Param("timelineResourceIds", request.TimelineResourceIds),
                new Param("applicationNames", request.ApplicationNames),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesTimelineEventsResponse>(),
            OrganizationServiceListKubernetesTimelineEvents1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Timeline Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesTimelineResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesTimelineResourcesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesTimelineResourcesResponse> OrganizationServiceListKubernetesTimelineResources(OrganizationServiceListKubernetesTimelineResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/timeline-resources"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("namespaces", request.Namespaces),
                new Param("group", request.Group),
                new Param("kind", request.Kind),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesTimelineResourcesResponse>(),
            OrganizationServiceListKubernetesTimelineResourcesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kubernetes Timeline Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListKubernetesTimelineResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListKubernetesTimelineResources1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListKubernetesTimelineResourcesResponse> OrganizationServiceListKubernetesTimelineResources1(OrganizationServiceListKubernetesTimelineResources1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/timeline-resources"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("clusterIds", request.ClusterIds),
                new Param("namespaces", request.Namespaces),
                new Param("group", request.Group),
                new Param("kind", request.Kind),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListKubernetesTimelineResourcesResponse>(),
            OrganizationServiceListKubernetesTimelineResources1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Notification Configs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListNotificationConfigsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListNotificationConfigsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListNotificationConfigsResponse> OrganizationServiceListNotificationConfigs(OrganizationServiceListNotificationConfigsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/notification-configs"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("deliveryMethods", request.DeliveryMethods),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListNotificationConfigsResponse>(),
            OrganizationServiceListNotificationConfigsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Notification Delivery History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListNotificationDeliveryHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListNotificationDeliveryHistoryError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListNotificationDeliveryHistoryResponse> OrganizationServiceListNotificationDeliveryHistory(OrganizationServiceListNotificationDeliveryHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/notification-configs/{id}/delivery-history"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListNotificationDeliveryHistoryResponse>(),
            OrganizationServiceListNotificationDeliveryHistoryError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Organization APIKeys
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListOrganizationApiKeysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListOrganizationApiKeysError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListOrganizationApiKeysResponse> OrganizationServiceListOrganizationApiKeys(OrganizationServiceListOrganizationApiKeysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/apikeys"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListOrganizationApiKeysResponse>(),
            OrganizationServiceListOrganizationApiKeysError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Organization Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListOrganizationDomainsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListOrganizationDomainsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListOrganizationDomainsResponse> OrganizationServiceListOrganizationDomains(OrganizationServiceListOrganizationDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/domains"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListOrganizationDomainsResponse>(),
            OrganizationServiceListOrganizationDomainsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Organization Invitees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListOrganizationInviteesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListOrganizationInviteesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListOrganizationInviteesResponse> OrganizationServiceListOrganizationInvitees(OrganizationServiceListOrganizationInviteesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/invitees"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListOrganizationInviteesResponse>(),
            OrganizationServiceListOrganizationInviteesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Organization Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListOrganizationMembersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListOrganizationMembersError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListOrganizationMembersResponse> OrganizationServiceListOrganizationMembers(OrganizationServiceListOrganizationMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/members"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListOrganizationMembersResponse>(),
            OrganizationServiceListOrganizationMembersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Team Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListTeamMembersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListTeamMembersError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListTeamMembersResponse> OrganizationServiceListTeamMembers(OrganizationServiceListTeamMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams/{team_name}/members"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("team_name", request.TeamName),
            ],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListTeamMembersResponse>(),
            OrganizationServiceListTeamMembersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Teams
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListTeamsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListTeamsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListTeamsResponse> OrganizationServiceListTeams(OrganizationServiceListTeamsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListTeamsResponse>(),
            OrganizationServiceListTeamsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Users MFAStatus
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListUsersMfaStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListUsersMfaStatusError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListUsersMfaStatusResponse> OrganizationServiceListUsersMfaStatus(OrganizationServiceListUsersMfaStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/users-mfa-status"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListUsersMfaStatusResponse>(),
            OrganizationServiceListUsersMfaStatusError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workspace APIKeys
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListWorkspaceApiKeysResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListWorkspaceApiKeysError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListWorkspaceApiKeysResponse> OrganizationServiceListWorkspaceApiKeys(OrganizationServiceListWorkspaceApiKeysRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/workspaces/{workspace_id}/apikeys"),
            [new TemplateParam("id", request.Id), new TemplateParam("workspace_id", request.WorkspaceId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListWorkspaceApiKeysResponse>(),
            OrganizationServiceListWorkspaceApiKeysError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workspace Custom Roles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListWorkspaceCustomRolesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListWorkspaceCustomRolesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListWorkspaceCustomRolesResponse> OrganizationServiceListWorkspaceCustomRoles(OrganizationServiceListWorkspaceCustomRolesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/workspaces/{workspace_id}/custom-roles"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListWorkspaceCustomRolesResponse>(),
            OrganizationServiceListWorkspaceCustomRolesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workspace Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListWorkspaceMembersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListWorkspaceMembersError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListWorkspaceMembersResponse> OrganizationServiceListWorkspaceMembers(OrganizationServiceListWorkspaceMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/members"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListWorkspaceMembersResponse>(),
            OrganizationServiceListWorkspaceMembersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workspaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ListWorkspacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceListWorkspacesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ListWorkspacesResponse> OrganizationServiceListWorkspaces(OrganizationServiceListWorkspacesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1ListWorkspacesResponse>(),
            OrganizationServiceListWorkspacesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ping Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServicePingNotificationConfigError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServicePingNotificationConfig(OrganizationServicePingNotificationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/notification-configs/{id}/ping"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServicePingNotificationConfigError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Redeliver Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceRedeliverNotificationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceRedeliverNotification(OrganizationServiceRedeliverNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/notification-configs/{config_id}/notifications/{id}/redeliver"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("config_id", request.ConfigId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceRedeliverNotificationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceRejectOrganizationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceRejectOrganization(OrganizationServiceRejectOrganizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/reject"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceRejectOrganizationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Organization Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceRemoveOrganizationMemberError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceRemoveOrganizationMember(OrganizationServiceRemoveOrganizationMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/members/{member_id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("member_id", request.MemberId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceRemoveOrganizationMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Team Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceRemoveTeamMemberError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceRemoveTeamMember(OrganizationServiceRemoveTeamMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams/{team_name}/members/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("team_name", request.TeamName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceRemoveTeamMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Workspace Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceRemoveWorkspaceMemberError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceRemoveWorkspaceMember(OrganizationServiceRemoveWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/members/{id}"),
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
            OrganizationServiceRemoveWorkspaceMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Request MFAReset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceRequestMfaResetError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceRequestMfaReset(OrganizationServiceRequestMfaResetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/users/{email}/mfa/reset"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("email", request.Email)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceRequestMfaResetError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resolve Incidents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceResolveIncidentsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceResolveIncidents(OrganizationServiceResolveIncidentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/incidents/resolve"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceResolveIncidentsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resolve Incidents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceResolveIncidents1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceResolveIncidents1(OrganizationServiceResolveIncidents1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/incidents/resolve"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceResolveIncidents1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resolve Kubernetes Assistant Conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceResolveKubernetesAssistantConversationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse> OrganizationServiceResolveKubernetesAssistantConversation(OrganizationServiceResolveKubernetesAssistantConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/k8s/resources/{resource_id}/resolve-assistant-conversation"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse>(),
            OrganizationServiceResolveKubernetesAssistantConversationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resolve Kubernetes Assistant Conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceResolveKubernetesAssistantConversation1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse> OrganizationServiceResolveKubernetesAssistantConversation1(OrganizationServiceResolveKubernetesAssistantConversation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/resources/{resource_id}/resolve-assistant-conversation"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("resource_id", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1ResolveKubernetesAssistantConversationResponse>(),
            OrganizationServiceResolveKubernetesAssistantConversation1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set AITool Approval Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceSetAiToolApprovalStatusError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceSetAiToolApprovalStatus(OrganizationServiceSetAiToolApprovalStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/api/v1/orgs/{organization_id}/ai/conversations/{conversation_id}/tools/{tool_call_id}/approval-status"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
                new TemplateParam("tool_call_id", request.ToolCallId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceSetAiToolApprovalStatusError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set AITool Approval Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceSetAiToolApprovalStatus1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceSetAiToolApprovalStatus1(OrganizationServiceSetAiToolApprovalStatus1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{conversation_id}/tools/{tool_call_id}/approval-status"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
                new TemplateParam("tool_call_id", request.ToolCallId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceSetAiToolApprovalStatus1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Share AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ShareAiConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceShareAiConversationError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ShareAiConversationResponse> OrganizationServiceShareAiConversation(OrganizationServiceShareAiConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{id}/share"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1ShareAiConversationResponse>(),
            OrganizationServiceShareAiConversationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Share AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1ShareAiConversationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceShareAiConversation1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1ShareAiConversationResponse> OrganizationServiceShareAiConversation1(OrganizationServiceShareAiConversation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{id}/share"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1ShareAiConversationResponse>(),
            OrganizationServiceShareAiConversation1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Spotlight Search Kubernetes Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceSpotlightSearchKubernetesResourcesError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse> OrganizationServiceSpotlightSearchKubernetesResources(OrganizationServiceSpotlightSearchKubernetesResourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/k8s/spotlight-search"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("query", request.Query),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("aiSearch", request.AiSearch),
                new Param("kargoInstanceId", request.KargoInstanceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse>(),
            OrganizationServiceSpotlightSearchKubernetesResourcesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Spotlight Search Kubernetes Resources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceSpotlightSearchKubernetesResources1Error"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse> OrganizationServiceSpotlightSearchKubernetesResources1(OrganizationServiceSpotlightSearchKubernetesResources1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/k8s/spotlight-search"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [
                new Param("instanceId", request.InstanceId),
                new Param("query", request.Query),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("aiSearch", request.AiSearch),
                new Param("kargoInstanceId", request.KargoInstanceId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityOrganizationV1SpotlightSearchKubernetesResourcesResponse>(),
            OrganizationServiceSpotlightSearchKubernetesResources1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Suspend AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceSuspendAiConversationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceSuspendAiConversation(OrganizationServiceSuspendAiConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{id}/suspend"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceSuspendAiConversationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Suspend AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceSuspendAiConversation1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceSuspendAiConversation1(OrganizationServiceSuspendAiConversation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{id}/suspend"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceSuspendAiConversation1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Uninvite Organization Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUninviteOrganizationMemberError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUninviteOrganizationMember(OrganizationServiceUninviteOrganizationMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/members/uninvite"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUninviteOrganizationMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Unshare AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUnshareAiConversationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUnshareAiConversation(OrganizationServiceUnshareAiConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{id}/unshare"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUnshareAiConversationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Unshare AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUnshareAiConversation1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUnshareAiConversation1(OrganizationServiceUnshareAiConversation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{id}/unshare"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUnshareAiConversation1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateAiConversationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateAiConversation(OrganizationServiceUpdateAiConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateAiConversationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update AIConversation Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateAiConversationFeedbackError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateAiConversationFeedback(OrganizationServiceUpdateAiConversationFeedbackRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{conversation_id}/conversation-feedback"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateAiConversationFeedbackError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update AIConversation Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateAiConversationFeedback1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateAiConversationFeedback1(OrganizationServiceUpdateAiConversationFeedback1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{conversation_id}/conversation-feedback"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateAiConversationFeedback1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update AIConversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateAiConversation1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateAiConversation1(OrganizationServiceUpdateAiConversation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateAiConversation1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update AIMessage Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateAiMessageFeedbackError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateAiMessageFeedback(OrganizationServiceUpdateAiMessageFeedbackRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/ai/conversations/{conversation_id}/feedback"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateAiMessageFeedbackError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update AIMessage Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateAiMessageFeedback1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateAiMessageFeedback1(OrganizationServiceUpdateAiMessageFeedback1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/argocd/extensions/kubevision/orgs/{organization_id}/ai/conversations/{conversation_id}/feedback"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("conversation_id", request.ConversationId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateAiMessageFeedback1Error.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Argocd Instances Quota
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateArgocdInstancesQuotaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateArgocdInstancesQuota(OrganizationServiceUpdateArgocdInstancesQuotaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/instances/quota"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateArgocdInstancesQuotaError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Billing Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateBillingDetailsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateBillingDetails(OrganizationServiceUpdateBillingDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/billing"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateBillingDetailsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1UpdateCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1UpdateCustomRoleResponse> OrganizationServiceUpdateCustomRole(OrganizationServiceUpdateCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/custom-roles/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1UpdateCustomRoleResponse>(),
            OrganizationServiceUpdateCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Kargo Instances Quota
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateKargoInstancesQuotaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateKargoInstancesQuota(OrganizationServiceUpdateKargoInstancesQuotaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/kargo-instances/quota"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateKargoInstancesQuotaError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Notification Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1UpdateNotificationConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateNotificationConfigError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1UpdateNotificationConfigResponse> OrganizationServiceUpdateNotificationConfig(OrganizationServiceUpdateNotificationConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/notification-configs/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1UpdateNotificationConfigResponse>(),
            OrganizationServiceUpdateNotificationConfigError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update OIDCMap
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateOidcMapError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateOidcMap(OrganizationServiceUpdateOidcMapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/oidc-map"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateOidcMapError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateOrganizationError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateOrganization(OrganizationServiceUpdateOrganizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateOrganizationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Organization Member Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateOrganizationMemberRoleError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateOrganizationMemberRole(OrganizationServiceUpdateOrganizationMemberRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/members/{member_id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("member_id", request.MemberId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateOrganizationMemberRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateSubscriptionError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateSubscription(OrganizationServiceUpdateSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{id}/billing/subscription"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateSubscriptionError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1UpdateTeamResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateTeamError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1UpdateTeamResponse> OrganizationServiceUpdateTeam(OrganizationServiceUpdateTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/teams/{name}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1UpdateTeamResponse>(),
            OrganizationServiceUpdateTeamError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Team OIDCMap
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateTeamOidcMapError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OrganizationServiceUpdateTeamOidcMap(OrganizationServiceUpdateTeamOidcMapRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/teams-oidc-map"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OrganizationServiceUpdateTeamOidcMapError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1UpdateWorkspaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateWorkspaceError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1UpdateWorkspaceResponse> OrganizationServiceUpdateWorkspace(OrganizationServiceUpdateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{id}"),
            [new TemplateParam("organization_id", request.OrganizationId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1UpdateWorkspaceResponse>(),
            OrganizationServiceUpdateWorkspaceError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateWorkspaceCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse> OrganizationServiceUpdateWorkspaceCustomRole(OrganizationServiceUpdateWorkspaceCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/workspaces/{workspace_id}/custom-roles/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1UpdateWorkspaceCustomRoleResponse>(),
            OrganizationServiceUpdateWorkspaceCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1UpdateWorkspaceMemberResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateWorkspaceMemberError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1UpdateWorkspaceMemberResponse> OrganizationServiceUpdateWorkspaceMember(OrganizationServiceUpdateWorkspaceMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/members/{id}"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1UpdateWorkspaceMemberResponse>(),
            OrganizationServiceUpdateWorkspaceMemberError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1UpdateWorkspaceMembersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceUpdateWorkspaceMembersError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1UpdateWorkspaceMembersResponse> OrganizationServiceUpdateWorkspaceMembers(OrganizationServiceUpdateWorkspaceMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/orgs/{organization_id}/workspaces/{workspace_id}/members"),
            [
                new TemplateParam("organization_id", request.OrganizationId),
                new TemplateParam("workspace_id", request.WorkspaceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1UpdateWorkspaceMembersResponse>(),
            OrganizationServiceUpdateWorkspaceMembersError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify Organization Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityOrganizationV1VerifyOrganizationDomainsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OrganizationServiceVerifyOrganizationDomainsError"/> when the server returns an error response.</exception>
    public Task<AkuityOrganizationV1VerifyOrganizationDomainsResponse> OrganizationServiceVerifyOrganizationDomains(OrganizationServiceVerifyOrganizationDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/organizations/{organization_id}/domains"),
            [new TemplateParam("organization_id", request.OrganizationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityOrganizationV1VerifyOrganizationDomainsResponse>(),
            OrganizationServiceVerifyOrganizationDomainsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);
}

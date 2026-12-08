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
using Akuity.Requests.CustomRoleService;

namespace Akuity.Api;

public sealed class CustomRoleService
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomRoleService(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityCustomroleV1CreateCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomRoleServiceCreateCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityCustomroleV1CreateCustomRoleResponse> CustomRoleServiceCreateCustomRole(CustomRoleServiceCreateCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/customroles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityCustomroleV1CreateCustomRoleResponse>(),
            CustomRoleServiceCreateCustomRoleError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="CustomRoleServiceDeleteCustomRoleError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> CustomRoleServiceDeleteCustomRole(CustomRoleServiceDeleteCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/customroles/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CustomRoleServiceDeleteCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityCustomroleV1GetCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomRoleServiceGetCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityCustomroleV1GetCustomRoleResponse> CustomRoleServiceGetCustomRole(CustomRoleServiceGetCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/customroles/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityCustomroleV1GetCustomRoleResponse>(),
            CustomRoleServiceGetCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Custom Roles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityCustomroleV1ListCustomRolesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomRoleServiceListCustomRolesError"/> when the server returns an error response.</exception>
    public Task<AkuityCustomroleV1ListCustomRolesResponse> CustomRoleServiceListCustomRoles(CustomRoleServiceListCustomRolesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/customroles"),
            [],
            [new Param("organizationId", request.OrganizationId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityCustomroleV1ListCustomRolesResponse>(),
            CustomRoleServiceListCustomRolesError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Custom Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityCustomroleV1UpdateCustomRoleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomRoleServiceUpdateCustomRoleError"/> when the server returns an error response.</exception>
    public Task<AkuityCustomroleV1UpdateCustomRoleResponse> CustomRoleServiceUpdateCustomRole(CustomRoleServiceUpdateCustomRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/customroles/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityCustomroleV1UpdateCustomRoleResponse>(),
            CustomRoleServiceUpdateCustomRoleError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);
}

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
using Akuity.Requests.AuthService;

namespace Akuity.Api;

public sealed class AuthService
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AuthService(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Device Code
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityAuthV1GetDeviceCodeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AuthServiceGetDeviceCodeError"/> when the server returns an error response.</exception>
    public Task<AkuityAuthV1GetDeviceCodeResponse> AuthServiceGetDeviceCode(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/auth/device-code"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityAuthV1GetDeviceCodeResponse>(),
            AuthServiceGetDeviceCodeError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Device Token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityAuthV1GetDeviceTokenResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AuthServiceGetDeviceTokenError"/> when the server returns an error response.</exception>
    public Task<AkuityAuthV1GetDeviceTokenResponse> AuthServiceGetDeviceToken(AuthServiceGetDeviceTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/auth/device-token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityAuthV1GetDeviceTokenResponse>(),
            AuthServiceGetDeviceTokenError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get OIDCProvider Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityAuthV1GetOidcProviderDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AuthServiceGetOidcProviderDetailsError"/> when the server returns an error response.</exception>
    public Task<AkuityAuthV1GetOidcProviderDetailsResponse> AuthServiceGetOidcProviderDetails(AuthServiceGetOidcProviderDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/oidc/provider-details"),
            [],
            [new Param("discoveryUrl", request.DiscoveryUrl)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityAuthV1GetOidcProviderDetailsResponse>(),
            AuthServiceGetOidcProviderDetailsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refresh Access Token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AuthServiceRefreshAccessTokenError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> AuthServiceRefreshAccessToken(AuthServiceRefreshAccessTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/auth/refresh-token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AuthServiceRefreshAccessTokenError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);
}

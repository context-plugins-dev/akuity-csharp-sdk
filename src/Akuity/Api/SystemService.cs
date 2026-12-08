using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Akuity.Core;
using Akuity.Core.Exceptions;
using Akuity.Core.Request;
using Akuity.Core.Response;
using Akuity.Errors;
using Akuity.Models;

namespace Akuity.Api;

public sealed class SystemService
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SystemService(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Agent Version
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1GetAgentVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceGetAgentVersionError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1GetAgentVersionResponse> SystemServiceGetAgentVersion(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/agent/version"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1GetAgentVersionResponse>(),
            SystemServiceGetAgentVersionError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Announcement
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1GetAnnouncementResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceGetAnnouncementError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1GetAnnouncementResponse> SystemServiceGetAnnouncement(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/announcement"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1GetAnnouncementResponse>(),
            SystemServiceGetAnnouncementError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Argo CDAgent Size Spec
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1GetArgoCdAgentSizeSpecResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceGetArgoCdAgentSizeSpecError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1GetArgoCdAgentSizeSpecResponse> SystemServiceGetArgoCdAgentSizeSpec(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/cd/agent-size-spec"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1GetArgoCdAgentSizeSpecResponse>(),
            SystemServiceGetArgoCdAgentSizeSpecError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kargo Agent Size Spec
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1GetKargoAgentSizeSpecResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceGetKargoAgentSizeSpecError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1GetKargoAgentSizeSpecResponse> SystemServiceGetKargoAgentSizeSpec(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/kargo/agent-size-spec"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1GetKargoAgentSizeSpecResponse>(),
            SystemServiceGetKargoAgentSizeSpecError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Settings
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1GetSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceGetSettingsError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1GetSettingsResponse> SystemServiceGetSettings(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/settings"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1GetSettingsResponse>(),
            SystemServiceGetSettingsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Status
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1GetStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceGetStatusError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1GetStatusResponse> SystemServiceGetStatus(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/status"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1GetStatusResponse>(),
            SystemServiceGetStatusError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Version
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1GetVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceGetVersionError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1GetVersionResponse> SystemServiceGetVersion(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/version"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1GetVersionResponse>(),
            SystemServiceGetVersionError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Agent Versions
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1ListAgentVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceListAgentVersionsError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1ListAgentVersionsResponse> SystemServiceListAgentVersions(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/agent/versions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1ListAgentVersionsResponse>(),
            SystemServiceListAgentVersionsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Argo CDExtensions
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1ListArgoCdExtensionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceListArgoCdExtensionsError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1ListArgoCdExtensionsResponse> SystemServiceListArgoCdExtensions(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/cd/extensions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1ListArgoCdExtensionsResponse>(),
            SystemServiceListArgoCdExtensionsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Argo CDImage Upadter Versions
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1ListArgoCdImageUpadterVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceListArgoCdImageUpadterVersionsError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1ListArgoCdImageUpadterVersionsResponse> SystemServiceListArgoCdImageUpadterVersions(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/image-updater/versions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1ListArgoCdImageUpadterVersionsResponse>(),
            SystemServiceListArgoCdImageUpadterVersionsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Argo CDVersions
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1ListArgoCdVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceListArgoCdVersionsError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1ListArgoCdVersionsResponse> SystemServiceListArgoCdVersions(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/cd/versions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1ListArgoCdVersionsResponse>(),
            SystemServiceListArgoCdVersionsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Kargo Versions
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1ListKargoVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceListKargoVersionsError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1ListKargoVersionsResponse> SystemServiceListKargoVersions(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/kargo/versions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1ListKargoVersionsResponse>(),
            SystemServiceListKargoVersionsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Valid Email Events
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1ListValidEmailEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceListValidEmailEventsError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1ListValidEmailEventsResponse> SystemServiceListValidEmailEvents(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/email/valid-events"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1ListValidEmailEventsResponse>(),
            SystemServiceListValidEmailEventsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Valid Webhook Events
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuitySystemV1ListValidWebhookEventsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemServiceListValidWebhookEventsError"/> when the server returns an error response.</exception>
    public Task<AkuitySystemV1ListValidWebhookEventsResponse> SystemServiceListValidWebhookEvents(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/system/webhook/valid-events"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuitySystemV1ListValidWebhookEventsResponse>(),
            SystemServiceListValidWebhookEventsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);
}

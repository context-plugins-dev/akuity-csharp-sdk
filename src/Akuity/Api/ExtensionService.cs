using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Akuity.Core;
using Akuity.Core.Exceptions;
using Akuity.Core.Models;
using Akuity.Core.Request;
using Akuity.Core.Response;
using Akuity.Errors;
using Akuity.Models;
using Akuity.Requests.ExtensionService;

namespace Akuity.Api;

public sealed class ExtensionService
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ExtensionService(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Extension Settings
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityExtensionV1GetExtensionSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExtensionServiceGetExtensionSettingsError"/> when the server returns an error response.</exception>
    public Task<AkuityExtensionV1GetExtensionSettingsResponse> ExtensionServiceGetExtensionSettings(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/kargo/extensions/settings"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AkuityExtensionV1GetExtensionSettingsResponse>(),
            ExtensionServiceGetExtensionSettingsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Kargo Analysis Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExtensionServiceGetKargoAnalysisLogsError"/> when the server returns an error response.</exception>
    public Task<string> ExtensionServiceGetKargoAnalysisLogs(ExtensionServiceGetKargoAnalysisLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/ext-api/v1/kargo/extensions/logs/{project_name}/{analysis_run}/{shard}/{job_namespace}/{job_name}/{container_name}"),
            [
                new TemplateParam("project_name", request.ProjectName),
                new TemplateParam("analysis_run", request.AnalysisRun),
                new TemplateParam("shard", request.Shard),
                new TemplateParam("job_namespace", request.JobNamespace),
                new TemplateParam("job_name", request.JobName),
                new TemplateParam("container_name", request.ContainerName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            ExtensionServiceGetKargoAnalysisLogsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sync Operations Events For Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExtensionServiceGetSyncOperationsEventsForApplicationError"/> when the server returns an error response.</exception>
    public Task<AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse> ExtensionServiceGetSyncOperationsEventsForApplication(ExtensionServiceGetSyncOperationsEventsForApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/sync-operations-events"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityExtensionV1GetSyncOperationsEventsForApplicationResponse>(),
            ExtensionServiceGetSyncOperationsEventsForApplicationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sync Operations Stats For Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExtensionServiceGetSyncOperationsStatsForApplicationError"/> when the server returns an error response.</exception>
    public Task<AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse> ExtensionServiceGetSyncOperationsStatsForApplication(ExtensionServiceGetSyncOperationsStatsForApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/sync-operations-stats"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityExtensionV1GetSyncOperationsStatsForApplicationResponse>(),
            ExtensionServiceGetSyncOperationsStatsForApplicationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Audit Record For Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityExtensionV1ListAuditRecordForApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExtensionServiceListAuditRecordForApplicationError"/> when the server returns an error response.</exception>
    public Task<AkuityExtensionV1ListAuditRecordForApplicationResponse> ExtensionServiceListAuditRecordForApplication(ExtensionServiceListAuditRecordForApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/argocd/extensions/audit-records"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityExtensionV1ListAuditRecordForApplicationResponse>(),
            ExtensionServiceListAuditRecordForApplicationError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Audit Record For Kargo Projects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AkuityExtensionV1ListAuditRecordForKargoProjectsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ExtensionServiceListAuditRecordForKargoProjectsError"/> when the server returns an error response.</exception>
    public Task<AkuityExtensionV1ListAuditRecordForKargoProjectsResponse> ExtensionServiceListAuditRecordForKargoProjects(ExtensionServiceListAuditRecordForKargoProjectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ext-api/v1/kargo/extensions/audit-records"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AkuityExtensionV1ListAuditRecordForKargoProjectsResponse>(),
            ExtensionServiceListAuditRecordForKargoProjectsError.Response,
            _auth.BasicAuth,
            requestOptions,
            cancellationToken);
}

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonDeadlineCloud.Core;
using AmazonDeadlineCloud.Core.Exceptions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Core.Request;
using AmazonDeadlineCloud.Core.Response;
using AmazonDeadlineCloud.Errors;
using AmazonDeadlineCloud.Models;
using AmazonDeadlineCloud.Requests.Operations;

namespace AmazonDeadlineCloud.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Assume Fleet Role For Read
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssumeFleetRoleForReadResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssumeFleetRoleForReadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Amazon Web Services credentials from the fleet role. The IAM permissions of the credentials are scoped down to have read-only access.
    /// </remarks>
    public Task<AssumeFleetRoleForReadResponse> AssumeFleetRoleForRead(AssumeFleetRoleForReadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/read-roles"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("fleetId", request.FleetId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeFleetRoleForReadResponse>(),
            AssumeFleetRoleForReadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Fleet Role For Read
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssumeFleetRoleForReadResponse"/> of <see cref="AssumeFleetRoleForReadError"/> instance.</returns>
    /// <remarks>
    /// Get Amazon Web Services credentials from the fleet role. The IAM permissions of the credentials are scoped down to have read-only access.
    /// </remarks>
    public Task<ApiResult<AssumeFleetRoleForReadResponse, AssumeFleetRoleForReadError>> AssumeFleetRoleForReadAsResult(AssumeFleetRoleForReadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/read-roles"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("fleetId", request.FleetId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeFleetRoleForReadResponse>(),
            AssumeFleetRoleForReadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Fleet Role For Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssumeFleetRoleForWorkerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssumeFleetRoleForWorkerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get credentials from the fleet role for a worker.
    /// </remarks>
    public Task<AssumeFleetRoleForWorkerResponse> AssumeFleetRoleForWorker(AssumeFleetRoleForWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}/fleet-roles"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeFleetRoleForWorkerResponse>(),
            AssumeFleetRoleForWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Fleet Role For Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssumeFleetRoleForWorkerResponse"/> of <see cref="AssumeFleetRoleForWorkerError"/> instance.</returns>
    /// <remarks>
    /// Get credentials from the fleet role for a worker.
    /// </remarks>
    public Task<ApiResult<AssumeFleetRoleForWorkerResponse, AssumeFleetRoleForWorkerError>> AssumeFleetRoleForWorkerAsResult(AssumeFleetRoleForWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}/fleet-roles"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeFleetRoleForWorkerResponse>(),
            AssumeFleetRoleForWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Queue Role For Read
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssumeQueueRoleForReadResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssumeQueueRoleForReadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets Amazon Web Services credentials from the queue role. The IAM permissions of the credentials are scoped down to have read-only access.
    /// </remarks>
    public Task<AssumeQueueRoleForReadResponse> AssumeQueueRoleForRead(AssumeQueueRoleForReadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/read-roles"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeQueueRoleForReadResponse>(),
            AssumeQueueRoleForReadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Queue Role For Read
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssumeQueueRoleForReadResponse"/> of <see cref="AssumeQueueRoleForReadError"/> instance.</returns>
    /// <remarks>
    /// Gets Amazon Web Services credentials from the queue role. The IAM permissions of the credentials are scoped down to have read-only access.
    /// </remarks>
    public Task<ApiResult<AssumeQueueRoleForReadResponse, AssumeQueueRoleForReadError>> AssumeQueueRoleForReadAsResult(AssumeQueueRoleForReadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/read-roles"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeQueueRoleForReadResponse>(),
            AssumeQueueRoleForReadError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Queue Role For User
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssumeQueueRoleForUserResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssumeQueueRoleForUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows a user to assume a role for a queue.
    /// </remarks>
    public Task<AssumeQueueRoleForUserResponse> AssumeQueueRoleForUser(AssumeQueueRoleForUserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/user-roles"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeQueueRoleForUserResponse>(),
            AssumeQueueRoleForUserError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Queue Role For User
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssumeQueueRoleForUserResponse"/> of <see cref="AssumeQueueRoleForUserError"/> instance.</returns>
    /// <remarks>
    /// Allows a user to assume a role for a queue.
    /// </remarks>
    public Task<ApiResult<AssumeQueueRoleForUserResponse, AssumeQueueRoleForUserError>> AssumeQueueRoleForUserAsResult(AssumeQueueRoleForUserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/user-roles"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeQueueRoleForUserResponse>(),
            AssumeQueueRoleForUserError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Queue Role For Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssumeQueueRoleForWorkerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssumeQueueRoleForWorkerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows a worker to assume a queue role.
    /// </remarks>
    public Task<AssumeQueueRoleForWorkerResponse> AssumeQueueRoleForWorker(AssumeQueueRoleForWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}/queue-roles"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [new Param("queueId", request.QueueId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeQueueRoleForWorkerResponse>(),
            AssumeQueueRoleForWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assume Queue Role For Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssumeQueueRoleForWorkerResponse"/> of <see cref="AssumeQueueRoleForWorkerError"/> instance.</returns>
    /// <remarks>
    /// Allows a worker to assume a queue role.
    /// </remarks>
    public Task<ApiResult<AssumeQueueRoleForWorkerResponse, AssumeQueueRoleForWorkerError>> AssumeQueueRoleForWorkerAsResult(AssumeQueueRoleForWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}/queue-roles"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [new Param("queueId", request.QueueId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AssumeQueueRoleForWorkerResponse>(),
            AssumeQueueRoleForWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetJobApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple jobs in a single request. This is a batch version of the GetJob API. The result of getting each job is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<BatchGetJobResponse> BatchGetJob(BatchGetJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/batch-get-job"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetJobResponse>(),
            BatchGetJobApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetJobResponse"/> of <see cref="BatchGetJobApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves multiple jobs in a single request. This is a batch version of the GetJob API. The result of getting each job is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<ApiResult<BatchGetJobResponse, BatchGetJobApiError>> BatchGetJobAsResult(BatchGetJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/batch-get-job"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetJobResponse>(),
            BatchGetJobApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Job Entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetJobEntityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetJobEntityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get batched job details for a worker.
    /// </remarks>
    public Task<BatchGetJobEntityResponse> BatchGetJobEntity(BatchGetJobEntityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}/batchGetJobEntity"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetJobEntityResponse>(),
            BatchGetJobEntityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Job Entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetJobEntityResponse"/> of <see cref="BatchGetJobEntityError"/> instance.</returns>
    /// <remarks>
    /// Get batched job details for a worker.
    /// </remarks>
    public Task<ApiResult<BatchGetJobEntityResponse, BatchGetJobEntityError>> BatchGetJobEntityAsResult(BatchGetJobEntityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}/batchGetJobEntity"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetJobEntityResponse>(),
            BatchGetJobEntityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetSessionApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple sessions in a single request. This is a batch version of the GetSession API. The result of getting each session is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<BatchGetSessionResponse> BatchGetSession(BatchGetSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/batch-get-session"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetSessionResponse>(),
            BatchGetSessionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetSessionResponse"/> of <see cref="BatchGetSessionApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves multiple sessions in a single request. This is a batch version of the GetSession API. The result of getting each session is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<ApiResult<BatchGetSessionResponse, BatchGetSessionApiError>> BatchGetSessionAsResult(BatchGetSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/batch-get-session"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetSessionResponse>(),
            BatchGetSessionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Session Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetSessionActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetSessionActionApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple session actions in a single request. This is a batch version of the GetSessionAction API. The result of getting each session action is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<BatchGetSessionActionResponse> BatchGetSessionAction(BatchGetSessionActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/batch-get-session-action"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetSessionActionResponse>(),
            BatchGetSessionActionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Session Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetSessionActionResponse"/> of <see cref="BatchGetSessionActionApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves multiple session actions in a single request. This is a batch version of the GetSessionAction API. The result of getting each session action is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<ApiResult<BatchGetSessionActionResponse, BatchGetSessionActionApiError>> BatchGetSessionActionAsResult(BatchGetSessionActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/batch-get-session-action"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetSessionActionResponse>(),
            BatchGetSessionActionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetStepResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetStepApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple steps in a single request. This is a batch version of the GetStep API. The result of getting each step is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<BatchGetStepResponse> BatchGetStep(BatchGetStepRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/batch-get-step"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetStepResponse>(),
            BatchGetStepApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetStepResponse"/> of <see cref="BatchGetStepApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves multiple steps in a single request. This is a batch version of the GetStep API. The result of getting each step is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<ApiResult<BatchGetStepResponse, BatchGetStepApiError>> BatchGetStepAsResult(BatchGetStepRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/batch-get-step"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetStepResponse>(),
            BatchGetStepApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetTaskApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple tasks in a single request. This is a batch version of the GetTask API. The result of getting each task is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<BatchGetTaskResponse> BatchGetTask(BatchGetTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/batch-get-task"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetTaskResponse>(),
            BatchGetTaskApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetTaskResponse"/> of <see cref="BatchGetTaskApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves multiple tasks in a single request. This is a batch version of the GetTask API. The result of getting each task is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<ApiResult<BatchGetTaskResponse, BatchGetTaskApiError>> BatchGetTaskAsResult(BatchGetTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/batch-get-task"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetTaskResponse>(),
            BatchGetTaskApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetWorkerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetWorkerApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple workers in a single request. This is a batch version of the GetWorker API. The result of getting each worker is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<BatchGetWorkerResponse> BatchGetWorker(BatchGetWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/batch-get-worker"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetWorkerResponse>(),
            BatchGetWorkerApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetWorkerResponse"/> of <see cref="BatchGetWorkerApiError"/> instance.</returns>
    /// <remarks>
    /// Retrieves multiple workers in a single request. This is a batch version of the GetWorker API. The result of getting each worker is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<ApiResult<BatchGetWorkerResponse, BatchGetWorkerApiError>> BatchGetWorkerAsResult(BatchGetWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/batch-get-worker"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetWorkerResponse>(),
            BatchGetWorkerApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Update Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchUpdateJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchUpdateJobApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates multiple jobs in a single request. This is a batch version of the UpdateJob API. The result of updating each job is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200. When you change the status of a job to ARCHIVED, the job can't be scheduled or archived. An archived job and its steps and tasks are deleted after 120 days. The job can't be recovered.
    /// </remarks>
    public Task<BatchUpdateJobResponse> BatchUpdateJob(BatchUpdateJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/batch-update-job"),
            [],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpdateJobResponse>(),
            BatchUpdateJobApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Update Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchUpdateJobResponse"/> of <see cref="BatchUpdateJobApiError"/> instance.</returns>
    /// <remarks>
    /// Updates multiple jobs in a single request. This is a batch version of the UpdateJob API. The result of updating each job is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200. When you change the status of a job to ARCHIVED, the job can't be scheduled or archived. An archived job and its steps and tasks are deleted after 120 days. The job can't be recovered.
    /// </remarks>
    public Task<ApiResult<BatchUpdateJobResponse, BatchUpdateJobApiError>> BatchUpdateJobAsResult(BatchUpdateJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/batch-update-job"),
            [],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpdateJobResponse>(),
            BatchUpdateJobApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Update Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchUpdateTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchUpdateTaskApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates multiple tasks in a single request. This is a batch version of the UpdateTask API. The result of updating each task is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<BatchUpdateTaskResponse> BatchUpdateTask(BatchUpdateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/batch-update-task"),
            [],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpdateTaskResponse>(),
            BatchUpdateTaskApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Update Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchUpdateTaskResponse"/> of <see cref="BatchUpdateTaskApiError"/> instance.</returns>
    /// <remarks>
    /// Updates multiple tasks in a single request. This is a batch version of the UpdateTask API. The result of updating each task is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.
    /// </remarks>
    public Task<ApiResult<BatchUpdateTaskResponse, BatchUpdateTaskApiError>> BatchUpdateTaskAsResult(BatchUpdateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/batch-update-task"),
            [],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchUpdateTaskResponse>(),
            BatchUpdateTaskApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Copy Job Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CopyJobTemplateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CopyJobTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Copies a job template to an Amazon S3 bucket.
    /// </remarks>
    public Task<CopyJobTemplateResponse> CopyJobTemplate(CopyJobTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/template"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CopyJobTemplateResponse>(),
            CopyJobTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Copy Job Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CopyJobTemplateResponse"/> of <see cref="CopyJobTemplateError"/> instance.</returns>
    /// <remarks>
    /// Copies a job template to an Amazon S3 bucket.
    /// </remarks>
    public Task<ApiResult<CopyJobTemplateResponse, CopyJobTemplateError>> CopyJobTemplateAsResult(CopyJobTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/template"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CopyJobTemplateResponse>(),
            CopyJobTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Monitor Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMonitorSettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMonitorSettingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the settings for a Deadline Cloud monitor.
    /// </remarks>
    public Task<GetMonitorSettingsResponse> GetMonitorSettings(GetMonitorSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/monitors/{monitorId}/settings"),
            [new TemplateParam("monitorId", request.MonitorId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMonitorSettingsResponse>(),
            GetMonitorSettingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Monitor Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetMonitorSettingsResponse"/> of <see cref="GetMonitorSettingsError"/> instance.</returns>
    /// <remarks>
    /// Gets the settings for a Deadline Cloud monitor.
    /// </remarks>
    public Task<ApiResult<GetMonitorSettingsResponse, GetMonitorSettingsError>> GetMonitorSettingsAsResult(GetMonitorSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/monitors/{monitorId}/settings"),
            [new TemplateParam("monitorId", request.MonitorId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMonitorSettingsResponse>(),
            GetMonitorSettingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Session Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSessionActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSessionActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a session action for the job.
    /// </remarks>
    public Task<GetSessionActionResponse> GetSessionAction(GetSessionActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/session-actions/{sessionActionId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("sessionActionId", request.SessionActionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSessionActionResponse>(),
            GetSessionActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Session Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSessionActionResponse"/> of <see cref="GetSessionActionError"/> instance.</returns>
    /// <remarks>
    /// Gets a session action for the job.
    /// </remarks>
    public Task<ApiResult<GetSessionActionResponse, GetSessionActionError>> GetSessionActionAsResult(GetSessionActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/session-actions/{sessionActionId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("sessionActionId", request.SessionActionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSessionActionResponse>(),
            GetSessionActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sessions Statistics Aggregation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSessionsStatisticsAggregationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSessionsStatisticsAggregationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a set of statistics for queues or farms. Before you can call the GetSessionStatisticsAggregation operation, you must first call the StartSessionsStatisticsAggregation operation. Statistics are available for 1 hour after you call the StartSessionsStatisticsAggregation operation.
    /// </remarks>
    public Task<GetSessionsStatisticsAggregationResponse> GetSessionsStatisticsAggregation(GetSessionsStatisticsAggregationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/sessions-statistics-aggregation"),
            [new TemplateParam("farmId", request.FarmId)],
            [
                new Param("aggregationId", request.AggregationId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSessionsStatisticsAggregationResponse>(),
            GetSessionsStatisticsAggregationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sessions Statistics Aggregation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSessionsStatisticsAggregationResponse"/> of <see cref="GetSessionsStatisticsAggregationError"/> instance.</returns>
    /// <remarks>
    /// Gets a set of statistics for queues or farms. Before you can call the GetSessionStatisticsAggregation operation, you must first call the StartSessionsStatisticsAggregation operation. Statistics are available for 1 hour after you call the StartSessionsStatisticsAggregation operation.
    /// </remarks>
    public Task<ApiResult<GetSessionsStatisticsAggregationResponse, GetSessionsStatisticsAggregationError>> GetSessionsStatisticsAggregationAsResult(GetSessionsStatisticsAggregationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/sessions-statistics-aggregation"),
            [new TemplateParam("farmId", request.FarmId)],
            [
                new Param("aggregationId", request.AggregationId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSessionsStatisticsAggregationResponse>(),
            GetSessionsStatisticsAggregationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Parameter Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobParameterDefinitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobParameterDefinitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists parameter definitions of a job.
    /// </remarks>
    public Task<ListJobParameterDefinitionsResponse> ListJobParameterDefinitions(ListJobParameterDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/parameter-definitions"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobParameterDefinitionsResponse>(),
            ListJobParameterDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Parameter Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListJobParameterDefinitionsResponse"/> of <see cref="ListJobParameterDefinitionsError"/> instance.</returns>
    /// <remarks>
    /// Lists parameter definitions of a job.
    /// </remarks>
    public Task<ApiResult<ListJobParameterDefinitionsResponse, ListJobParameterDefinitionsError>> ListJobParameterDefinitionsAsResult(ListJobParameterDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/parameter-definitions"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobParameterDefinitionsResponse>(),
            ListJobParameterDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Memberships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMembershipsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMembershipsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the Deadline Cloud resource memberships associated with a specified IAM Identity Center principal, optionally filtered by the requested resource types.
    /// </remarks>
    public Task<ListMembershipsResponse> ListMemberships(ListMembershipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/memberships"),
            [],
            [
                new Param("principalId", request.PrincipalId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("identityStoreId", request.IdentityStoreId),
                new Param("identityCenterRegion", request.IdentityCenterRegion),
                new Param("resourceTypes", request.ResourceTypes),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMembershipsResponse>(),
            ListMembershipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Memberships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMembershipsResponse"/> of <see cref="ListMembershipsError"/> instance.</returns>
    /// <remarks>
    /// Lists the Deadline Cloud resource memberships associated with a specified IAM Identity Center principal, optionally filtered by the requested resource types.
    /// </remarks>
    public Task<ApiResult<ListMembershipsResponse, ListMembershipsError>> ListMembershipsAsResult(ListMembershipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/memberships"),
            [],
            [
                new Param("principalId", request.PrincipalId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("identityStoreId", request.IdentityStoreId),
                new Param("identityCenterRegion", request.IdentityCenterRegion),
                new Param("resourceTypes", request.ResourceTypes),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMembershipsResponse>(),
            ListMembershipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Session Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSessionActionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSessionActionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists session actions.
    /// </remarks>
    public Task<ListSessionActionsResponse> ListSessionActions(ListSessionActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/session-actions"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
            ],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("sessionId", request.SessionId),
                new Param("taskId", request.TaskId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSessionActionsResponse>(),
            ListSessionActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Session Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSessionActionsResponse"/> of <see cref="ListSessionActionsError"/> instance.</returns>
    /// <remarks>
    /// Lists session actions.
    /// </remarks>
    public Task<ApiResult<ListSessionActionsResponse, ListSessionActionsError>> ListSessionActionsAsResult(ListSessionActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/session-actions"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
            ],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("sessionId", request.SessionId),
                new Param("taskId", request.TaskId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSessionActionsResponse>(),
            ListSessionActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Step Consumers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListStepConsumersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStepConsumersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists step consumers.
    /// </remarks>
    public Task<ListStepConsumersResponse> ListStepConsumers(ListStepConsumersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps/{stepId}/consumers"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("stepId", request.StepId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStepConsumersResponse>(),
            ListStepConsumersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Step Consumers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListStepConsumersResponse"/> of <see cref="ListStepConsumersError"/> instance.</returns>
    /// <remarks>
    /// Lists step consumers.
    /// </remarks>
    public Task<ApiResult<ListStepConsumersResponse, ListStepConsumersError>> ListStepConsumersAsResult(ListStepConsumersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps/{stepId}/consumers"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("stepId", request.StepId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStepConsumersResponse>(),
            ListStepConsumersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Step Dependencies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListStepDependenciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStepDependenciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the dependencies for a step.
    /// </remarks>
    public Task<ListStepDependenciesResponse> ListStepDependencies(ListStepDependenciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps/{stepId}/dependencies"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("stepId", request.StepId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStepDependenciesResponse>(),
            ListStepDependenciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Step Dependencies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListStepDependenciesResponse"/> of <see cref="ListStepDependenciesError"/> instance.</returns>
    /// <remarks>
    /// Lists the dependencies for a step.
    /// </remarks>
    public Task<ApiResult<ListStepDependenciesResponse, ListStepDependenciesError>> ListStepDependenciesAsResult(ListStepDependenciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps/{stepId}/dependencies"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("stepId", request.StepId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStepDependenciesResponse>(),
            ListStepDependenciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Sessions Statistics Aggregation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartSessionsStatisticsAggregationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartSessionsStatisticsAggregationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an asynchronous request for getting aggregated statistics about queues and farms. Get the statistics using the GetSessionsStatisticsAggregation operation. You can only have one running aggregation for your Deadline Cloud farm. Call the GetSessionsStatisticsAggregation operation and check the status field to see if an aggregation is running. Statistics are available for 1 hour after you call the StartSessionsStatisticsAggregation operation.
    /// </remarks>
    public Task<StartSessionsStatisticsAggregationResponse> StartSessionsStatisticsAggregation(StartSessionsStatisticsAggregationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/sessions-statistics-aggregation"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartSessionsStatisticsAggregationResponse>(),
            StartSessionsStatisticsAggregationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Sessions Statistics Aggregation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartSessionsStatisticsAggregationResponse"/> of <see cref="StartSessionsStatisticsAggregationError"/> instance.</returns>
    /// <remarks>
    /// Starts an asynchronous request for getting aggregated statistics about queues and farms. Get the statistics using the GetSessionsStatisticsAggregation operation. You can only have one running aggregation for your Deadline Cloud farm. Call the GetSessionsStatisticsAggregation operation and check the status field to see if an aggregation is running. Statistics are available for 1 hour after you call the StartSessionsStatisticsAggregation operation.
    /// </remarks>
    public Task<ApiResult<StartSessionsStatisticsAggregationResponse, StartSessionsStatisticsAggregationError>> StartSessionsStatisticsAggregationAsResult(StartSessionsStatisticsAggregationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/sessions-statistics-aggregation"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartSessionsStatisticsAggregationResponse>(),
            StartSessionsStatisticsAggregationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Monitor Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMonitorSettingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the settings for a Deadline Cloud monitor. Keys present in the request are upserted; keys absent are left unchanged. Send an empty string value to delete a key.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateMonitorSettings(UpdateMonitorSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/monitors/{monitorId}/settings"),
            [new TemplateParam("monitorId", request.MonitorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateMonitorSettingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Monitor Settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateMonitorSettingsError"/> instance.</returns>
    /// <remarks>
    /// Updates the settings for a Deadline Cloud monitor. Keys present in the request are upserted; keys absent are left unchanged. Send an empty string value to delete a key.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateMonitorSettingsError>> UpdateMonitorSettingsAsResult(UpdateMonitorSettingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/monitors/{monitorId}/settings"),
            [new TemplateParam("monitorId", request.MonitorId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateMonitorSettingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Worker Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateWorkerScheduleResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkerScheduleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the schedule for a worker.
    /// </remarks>
    public Task<UpdateWorkerScheduleResponse> UpdateWorkerSchedule(UpdateWorkerScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}/schedule"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateWorkerScheduleResponse>(),
            UpdateWorkerScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Worker Schedule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateWorkerScheduleResponse"/> of <see cref="UpdateWorkerScheduleError"/> instance.</returns>
    /// <remarks>
    /// Updates the schedule for a worker.
    /// </remarks>
    public Task<ApiResult<UpdateWorkerScheduleResponse, UpdateWorkerScheduleError>> UpdateWorkerScheduleAsResult(UpdateWorkerScheduleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}/schedule"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateWorkerScheduleResponse>(),
            UpdateWorkerScheduleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

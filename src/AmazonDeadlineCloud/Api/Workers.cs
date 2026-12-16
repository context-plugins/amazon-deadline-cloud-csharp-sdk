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
using AmazonDeadlineCloud.Requests.Workers;

namespace AmazonDeadlineCloud.Api;

public sealed class Workers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Workers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateWorkerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWorkerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a worker. A worker tells your instance how much processing power (vCPU), and memory (GiB) you’ll need to assemble the digital assets held within a particular instance. You can specify certain instance types to use, or let the worker know which instances types to exclude. Deadline Cloud limits the number of workers to less than or equal to the fleet's maximum worker count. The service maintains eventual consistency for the worker count. If you make multiple rapid calls to CreateWorker before the field updates, you might exceed your fleet's maximum worker count. For example, if your maxWorkerCount is 10 and you currently have 9 workers, making two quick CreateWorker calls might successfully create 2 workers instead of 1, resulting in 11 total workers.
    /// </remarks>
    public Task<CreateWorkerResponse> CreateWorker(CreateWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("fleetId", request.FleetId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWorkerResponse>(),
            CreateWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateWorkerResponse"/> of <see cref="CreateWorkerError"/> instance.</returns>
    /// <remarks>
    /// Creates a worker. A worker tells your instance how much processing power (vCPU), and memory (GiB) you’ll need to assemble the digital assets held within a particular instance. You can specify certain instance types to use, or let the worker know which instances types to exclude. Deadline Cloud limits the number of workers to less than or equal to the fleet's maximum worker count. The service maintains eventual consistency for the worker count. If you make multiple rapid calls to CreateWorker before the field updates, you might exceed your fleet's maximum worker count. For example, if your maxWorkerCount is 10 and you currently have 9 workers, making two quick CreateWorker calls might successfully create 2 workers instead of 1, resulting in 11 total workers.
    /// </remarks>
    public Task<ApiResult<CreateWorkerResponse, CreateWorkerError>> CreateWorkerAsResult(CreateWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("fleetId", request.FleetId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateWorkerResponse>(),
            CreateWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWorkerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a worker.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteWorker(DeleteWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteWorkerError"/> instance.</returns>
    /// <remarks>
    /// Deletes a worker.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteWorkerError>> DeleteWorkerAsResult(DeleteWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a worker.
    /// </remarks>
    public Task<GetWorkerResponse> GetWorker(GetWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkerResponse>(),
            GetWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWorkerResponse"/> of <see cref="GetWorkerError"/> instance.</returns>
    /// <remarks>
    /// Gets a worker.
    /// </remarks>
    public Task<ApiResult<GetWorkerResponse, GetWorkerError>> GetWorkerAsResult(GetWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkerResponse>(),
            GetWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWorkersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists workers.
    /// </remarks>
    public Task<ListWorkersResponse> ListWorkers(ListWorkersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("fleetId", request.FleetId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWorkersResponse>(),
            ListWorkersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWorkersResponse"/> of <see cref="ListWorkersError"/> instance.</returns>
    /// <remarks>
    /// Lists workers.
    /// </remarks>
    public Task<ApiResult<ListWorkersResponse, ListWorkersError>> ListWorkersAsResult(ListWorkersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("fleetId", request.FleetId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListWorkersResponse>(),
            ListWorkersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateWorkerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a worker.
    /// </remarks>
    public Task<UpdateWorkerResponse> UpdateWorker(UpdateWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateWorkerResponse>(),
            UpdateWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Worker
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateWorkerResponse"/> of <see cref="UpdateWorkerError"/> instance.</returns>
    /// <remarks>
    /// Updates a worker.
    /// </remarks>
    public Task<ApiResult<UpdateWorkerResponse, UpdateWorkerError>> UpdateWorkerAsResult(UpdateWorkerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/fleets/{fleetId}/workers/{workerId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("fleetId", request.FleetId),
                new TemplateParam("workerId", request.WorkerId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateWorkerResponse>(),
            UpdateWorkerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

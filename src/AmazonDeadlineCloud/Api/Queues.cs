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
using AmazonDeadlineCloud.Requests.Queues;

namespace AmazonDeadlineCloud.Api;

public sealed class Queues
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Queues(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateQueueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a queue to coordinate the order in which jobs run on a farm. A queue can also specify where to pull resources and indicate where to output completed jobs.
    /// </remarks>
    public Task<CreateQueueResponse> CreateQueue(CreateQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQueueResponse>(),
            CreateQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateQueueResponse"/> of <see cref="CreateQueueError"/> instance.</returns>
    /// <remarks>
    /// Creates a queue to coordinate the order in which jobs run on a farm. A queue can also specify where to pull resources and indicate where to output completed jobs.
    /// </remarks>
    public Task<ApiResult<CreateQueueResponse, CreateQueueError>> CreateQueueAsResult(CreateQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQueueResponse>(),
            CreateQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a queue. You can't recover the jobs in a queue if you delete the queue. Deleting the queue also deletes the jobs in that queue.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteQueue(DeleteQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteQueueError"/> instance.</returns>
    /// <remarks>
    /// Deletes a queue. You can't recover the jobs in a queue if you delete the queue. Deleting the queue also deletes the jobs in that queue.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteQueueError>> DeleteQueueAsResult(DeleteQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetQueueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a queue.
    /// </remarks>
    public Task<GetQueueResponse> GetQueue(GetQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetQueueResponse>(),
            GetQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetQueueResponse"/> of <see cref="GetQueueError"/> instance.</returns>
    /// <remarks>
    /// Gets a queue.
    /// </remarks>
    public Task<ApiResult<GetQueueResponse, GetQueueError>> GetQueueAsResult(GetQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetQueueResponse>(),
            GetQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQueuesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQueuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists queues.
    /// </remarks>
    public Task<ListQueuesResponse> ListQueues(ListQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues"),
            [new TemplateParam("farmId", request.FarmId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("principalId", request.PrincipalId),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueuesResponse>(),
            ListQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListQueuesResponse"/> of <see cref="ListQueuesError"/> instance.</returns>
    /// <remarks>
    /// Lists queues.
    /// </remarks>
    public Task<ApiResult<ListQueuesResponse, ListQueuesError>> ListQueuesAsResult(ListQueuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues"),
            [new TemplateParam("farmId", request.FarmId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("principalId", request.PrincipalId),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueuesResponse>(),
            ListQueuesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a queue.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateQueue(UpdateQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateQueueError"/> instance.</returns>
    /// <remarks>
    /// Updates a queue.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateQueueError>> UpdateQueueAsResult(UpdateQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

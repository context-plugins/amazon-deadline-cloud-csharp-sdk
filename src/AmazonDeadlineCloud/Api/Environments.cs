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
using AmazonDeadlineCloud.Requests.Environments;

namespace AmazonDeadlineCloud.Api;

public sealed class Environments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Environments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Queue Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateQueueEnvironmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateQueueEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an environment for a queue that defines how jobs in the queue run.
    /// </remarks>
    public Task<CreateQueueEnvironmentResponse> CreateQueueEnvironment(CreateQueueEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/environments"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateQueueEnvironmentResponse>(),
            CreateQueueEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Queue Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteQueueEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a queue environment.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteQueueEnvironment(DeleteQueueEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/environments/{queueEnvironmentId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("queueEnvironmentId", request.QueueEnvironmentId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteQueueEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Queue Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetQueueEnvironmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetQueueEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a queue environment.
    /// </remarks>
    public Task<GetQueueEnvironmentResponse> GetQueueEnvironment(GetQueueEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/environments/{queueEnvironmentId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("queueEnvironmentId", request.QueueEnvironmentId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetQueueEnvironmentResponse>(),
            GetQueueEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Queue Environments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListQueueEnvironmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListQueueEnvironmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists queue environments.
    /// </remarks>
    public Task<ListQueueEnvironmentsResponse> ListQueueEnvironments(ListQueueEnvironmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/environments"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListQueueEnvironmentsResponse>(),
            ListQueueEnvironmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Queue Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateQueueEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the queue environment.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateQueueEnvironment(UpdateQueueEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/environments/{queueEnvironmentId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("queueEnvironmentId", request.QueueEnvironmentId),
            ],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateQueueEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

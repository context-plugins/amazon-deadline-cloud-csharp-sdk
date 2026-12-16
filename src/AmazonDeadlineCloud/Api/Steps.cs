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
using AmazonDeadlineCloud.Requests.Steps;

namespace AmazonDeadlineCloud.Api;

public sealed class Steps
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Steps(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStepResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStepError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a step.
    /// </remarks>
    public Task<GetStepResponse> GetStep(GetStepRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps/{stepId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("stepId", request.StepId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStepResponse>(),
            GetStepError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetStepResponse"/> of <see cref="GetStepError"/> instance.</returns>
    /// <remarks>
    /// Gets a step.
    /// </remarks>
    public Task<ApiResult<GetStepResponse, GetStepError>> GetStepAsResult(GetStepRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps/{stepId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("stepId", request.StepId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStepResponse>(),
            GetStepError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Steps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListStepsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStepsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists steps for a job.
    /// </remarks>
    public Task<ListStepsResponse> ListSteps(ListStepsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStepsResponse>(),
            ListStepsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Steps
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListStepsResponse"/> of <see cref="ListStepsError"/> instance.</returns>
    /// <remarks>
    /// Lists steps for a job.
    /// </remarks>
    public Task<ApiResult<ListStepsResponse, ListStepsError>> ListStepsAsResult(ListStepsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStepsResponse>(),
            ListStepsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateStepError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a step.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateStep(UpdateStepRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps/{stepId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("stepId", request.StepId),
            ],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateStepError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Step
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateStepError"/> instance.</returns>
    /// <remarks>
    /// Updates a step.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateStepError>> UpdateStepAsResult(UpdateStepRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/jobs/{jobId}/steps/{stepId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("jobId", request.JobId),
                new TemplateParam("stepId", request.StepId),
            ],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateStepError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

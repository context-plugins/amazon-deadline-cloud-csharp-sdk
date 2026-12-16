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
using AmazonDeadlineCloud.Requests.Farms;

namespace AmazonDeadlineCloud.Api;

public sealed class Farms
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Farms(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Farm
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateFarmResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFarmError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a farm to allow space for queues and fleets. Farms are the space where the components of your renders gather and are pieced together in the cloud. Farms contain budgets and allow you to enforce permissions. Deadline Cloud farms are a useful container for large projects.
    /// </remarks>
    public Task<CreateFarmResponse> CreateFarm(CreateFarmRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms"),
            [],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFarmResponse>(),
            CreateFarmError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Farm
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateFarmResponse"/> of <see cref="CreateFarmError"/> instance.</returns>
    /// <remarks>
    /// Creates a farm to allow space for queues and fleets. Farms are the space where the components of your renders gather and are pieced together in the cloud. Farms contain budgets and allow you to enforce permissions. Deadline Cloud farms are a useful container for large projects.
    /// </remarks>
    public Task<ApiResult<CreateFarmResponse, CreateFarmError>> CreateFarmAsResult(CreateFarmRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms"),
            [],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFarmResponse>(),
            CreateFarmError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Farm
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFarmError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a farm.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteFarm(DeleteFarmRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteFarmError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Farm
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteFarmError"/> instance.</returns>
    /// <remarks>
    /// Deletes a farm.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteFarmError>> DeleteFarmAsResult(DeleteFarmRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteFarmError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Farm
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFarmResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFarmError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a farm.
    /// </remarks>
    public Task<GetFarmResponse> GetFarm(GetFarmRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFarmResponse>(),
            GetFarmError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Farm
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetFarmResponse"/> of <see cref="GetFarmError"/> instance.</returns>
    /// <remarks>
    /// Get a farm.
    /// </remarks>
    public Task<ApiResult<GetFarmResponse, GetFarmError>> GetFarmAsResult(GetFarmRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetFarmResponse>(),
            GetFarmError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Farms
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFarmsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFarmsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists farms.
    /// </remarks>
    public Task<ListFarmsResponse> ListFarms(ListFarmsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("principalId", request.PrincipalId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFarmsResponse>(),
            ListFarmsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Farms
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListFarmsResponse"/> of <see cref="ListFarmsError"/> instance.</returns>
    /// <remarks>
    /// Lists farms.
    /// </remarks>
    public Task<ApiResult<ListFarmsResponse, ListFarmsError>> ListFarmsAsResult(ListFarmsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("principalId", request.PrincipalId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListFarmsResponse>(),
            ListFarmsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Farm
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFarmError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a farm.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateFarm(UpdateFarmRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateFarmError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Farm
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateFarmError"/> instance.</returns>
    /// <remarks>
    /// Updates a farm.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateFarmError>> UpdateFarmAsResult(UpdateFarmRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateFarmError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

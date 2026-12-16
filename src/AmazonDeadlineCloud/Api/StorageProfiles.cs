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
using AmazonDeadlineCloud.Requests.StorageProfiles;

namespace AmazonDeadlineCloud.Api;

public sealed class StorageProfiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal StorageProfiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Storage Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateStorageProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateStorageProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a storage profile that specifies the operating system, file type, and file location of resources used on a farm.
    /// </remarks>
    public Task<CreateStorageProfileResponse> CreateStorageProfile(CreateStorageProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateStorageProfileResponse>(),
            CreateStorageProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Storage Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateStorageProfileResponse"/> of <see cref="CreateStorageProfileError"/> instance.</returns>
    /// <remarks>
    /// Creates a storage profile that specifies the operating system, file type, and file location of resources used on a farm.
    /// </remarks>
    public Task<ApiResult<CreateStorageProfileResponse, CreateStorageProfileError>> CreateStorageProfileAsResult(CreateStorageProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles"),
            [new TemplateParam("farmId", request.FarmId)],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateStorageProfileResponse>(),
            CreateStorageProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Storage Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteStorageProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a storage profile.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteStorageProfile(DeleteStorageProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles/{storageProfileId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("storageProfileId", request.StorageProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteStorageProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Storage Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteStorageProfileError"/> instance.</returns>
    /// <remarks>
    /// Deletes a storage profile.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteStorageProfileError>> DeleteStorageProfileAsResult(DeleteStorageProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles/{storageProfileId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("storageProfileId", request.StorageProfileId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteStorageProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Storage Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStorageProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStorageProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a storage profile.
    /// </remarks>
    public Task<GetStorageProfileResponse> GetStorageProfile(GetStorageProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles/{storageProfileId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("storageProfileId", request.StorageProfileId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStorageProfileResponse>(),
            GetStorageProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Storage Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetStorageProfileResponse"/> of <see cref="GetStorageProfileError"/> instance.</returns>
    /// <remarks>
    /// Gets a storage profile.
    /// </remarks>
    public Task<ApiResult<GetStorageProfileResponse, GetStorageProfileError>> GetStorageProfileAsResult(GetStorageProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles/{storageProfileId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("storageProfileId", request.StorageProfileId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStorageProfileResponse>(),
            GetStorageProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Storage Profile For Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetStorageProfileForQueueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStorageProfileForQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a storage profile for a queue.
    /// </remarks>
    public Task<GetStorageProfileForQueueResponse> GetStorageProfileForQueue(GetStorageProfileForQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/storage-profiles/{storageProfileId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("storageProfileId", request.StorageProfileId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStorageProfileForQueueResponse>(),
            GetStorageProfileForQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Storage Profile For Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetStorageProfileForQueueResponse"/> of <see cref="GetStorageProfileForQueueError"/> instance.</returns>
    /// <remarks>
    /// Gets a storage profile for a queue.
    /// </remarks>
    public Task<ApiResult<GetStorageProfileForQueueResponse, GetStorageProfileForQueueError>> GetStorageProfileForQueueAsResult(GetStorageProfileForQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/storage-profiles/{storageProfileId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("queueId", request.QueueId),
                new TemplateParam("storageProfileId", request.StorageProfileId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetStorageProfileForQueueResponse>(),
            GetStorageProfileForQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Storage Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListStorageProfilesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStorageProfilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists storage profiles.
    /// </remarks>
    public Task<ListStorageProfilesResponse> ListStorageProfiles(ListStorageProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles"),
            [new TemplateParam("farmId", request.FarmId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStorageProfilesResponse>(),
            ListStorageProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Storage Profiles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListStorageProfilesResponse"/> of <see cref="ListStorageProfilesError"/> instance.</returns>
    /// <remarks>
    /// Lists storage profiles.
    /// </remarks>
    public Task<ApiResult<ListStorageProfilesResponse, ListStorageProfilesError>> ListStorageProfilesAsResult(ListStorageProfilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles"),
            [new TemplateParam("farmId", request.FarmId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStorageProfilesResponse>(),
            ListStorageProfilesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Storage Profiles For Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListStorageProfilesForQueueResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListStorageProfilesForQueueError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists storage profiles for a queue.
    /// </remarks>
    public Task<ListStorageProfilesForQueueResponse> ListStorageProfilesForQueue(ListStorageProfilesForQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/storage-profiles"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStorageProfilesForQueueResponse>(),
            ListStorageProfilesForQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Storage Profiles For Queue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListStorageProfilesForQueueResponse"/> of <see cref="ListStorageProfilesForQueueError"/> instance.</returns>
    /// <remarks>
    /// Lists storage profiles for a queue.
    /// </remarks>
    public Task<ApiResult<ListStorageProfilesForQueueResponse, ListStorageProfilesForQueueError>> ListStorageProfilesForQueueAsResult(ListStorageProfilesForQueueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/queues/{queueId}/storage-profiles"),
            [new TemplateParam("farmId", request.FarmId), new TemplateParam("queueId", request.QueueId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListStorageProfilesForQueueResponse>(),
            ListStorageProfilesForQueueError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Storage Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateStorageProfileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a storage profile.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateStorageProfile(UpdateStorageProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles/{storageProfileId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("storageProfileId", request.StorageProfileId),
            ],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateStorageProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Storage Profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateStorageProfileError"/> instance.</returns>
    /// <remarks>
    /// Updates a storage profile.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateStorageProfileError>> UpdateStorageProfileAsResult(UpdateStorageProfileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/farms/{farmId}/storage-profiles/{storageProfileId}"),
            [
                new TemplateParam("farmId", request.FarmId),
                new TemplateParam("storageProfileId", request.StorageProfileId),
            ],
            [],
            [
                new HeaderParam("X-Amz-Client-Token", request.XAmzClientToken),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateStorageProfileError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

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
using AmazonDeadlineCloud.Requests.MeteredProducts;

namespace AmazonDeadlineCloud.Api;

public sealed class MeteredProducts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MeteredProducts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Metered Product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMeteredProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a metered product.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteMeteredProduct(DeleteMeteredProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/license-endpoints/{licenseEndpointId}/metered-products/{productId}"),
            [
                new TemplateParam("licenseEndpointId", request.LicenseEndpointId),
                new TemplateParam("productId", request.ProductId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteMeteredProductError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Metered Product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteMeteredProductError"/> instance.</returns>
    /// <remarks>
    /// Deletes a metered product.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteMeteredProductError>> DeleteMeteredProductAsResult(DeleteMeteredProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/license-endpoints/{licenseEndpointId}/metered-products/{productId}"),
            [
                new TemplateParam("licenseEndpointId", request.LicenseEndpointId),
                new TemplateParam("productId", request.ProductId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteMeteredProductError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Available Metered Products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAvailableMeteredProductsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAvailableMeteredProductsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of the available metered products.
    /// </remarks>
    public Task<ListAvailableMeteredProductsResponse> ListAvailableMeteredProducts(ListAvailableMeteredProductsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/metered-products"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAvailableMeteredProductsResponse>(),
            ListAvailableMeteredProductsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Available Metered Products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAvailableMeteredProductsResponse"/> of <see cref="ListAvailableMeteredProductsError"/> instance.</returns>
    /// <remarks>
    /// A list of the available metered products.
    /// </remarks>
    public Task<ApiResult<ListAvailableMeteredProductsResponse, ListAvailableMeteredProductsError>> ListAvailableMeteredProductsAsResult(ListAvailableMeteredProductsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/metered-products"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAvailableMeteredProductsResponse>(),
            ListAvailableMeteredProductsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Metered Products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMeteredProductsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMeteredProductsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists metered products.
    /// </remarks>
    public Task<ListMeteredProductsResponse> ListMeteredProducts(ListMeteredProductsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/license-endpoints/{licenseEndpointId}/metered-products"),
            [new TemplateParam("licenseEndpointId", request.LicenseEndpointId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMeteredProductsResponse>(),
            ListMeteredProductsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Metered Products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMeteredProductsResponse"/> of <see cref="ListMeteredProductsError"/> instance.</returns>
    /// <remarks>
    /// Lists metered products.
    /// </remarks>
    public Task<ApiResult<ListMeteredProductsResponse, ListMeteredProductsError>> ListMeteredProductsAsResult(ListMeteredProductsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/license-endpoints/{licenseEndpointId}/metered-products"),
            [new TemplateParam("licenseEndpointId", request.LicenseEndpointId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMeteredProductsResponse>(),
            ListMeteredProductsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Metered Product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutMeteredProductError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a metered product.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> PutMeteredProduct(PutMeteredProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/2023-10-12/license-endpoints/{licenseEndpointId}/metered-products/{productId}"),
            [
                new TemplateParam("licenseEndpointId", request.LicenseEndpointId),
                new TemplateParam("productId", request.ProductId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PutMeteredProductError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Metered Product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="PutMeteredProductError"/> instance.</returns>
    /// <remarks>
    /// Adds a metered product.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutMeteredProductError>> PutMeteredProductAsResult(PutMeteredProductRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/2023-10-12/license-endpoints/{licenseEndpointId}/metered-products/{productId}"),
            [
                new TemplateParam("licenseEndpointId", request.LicenseEndpointId),
                new TemplateParam("productId", request.ProductId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PutMeteredProductError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}

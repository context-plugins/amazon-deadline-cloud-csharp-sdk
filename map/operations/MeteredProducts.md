<!-- Generated file — do not edit; regenerated with the SDK. -->

# MeteredProducts — operations

Accessor: `client.MeteredProducts` · Source: `src/AmazonDeadlineCloud/Api/MeteredProducts.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteMeteredProduct

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMeteredProduct(DeleteMeteredProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LicenseEndpointId`, `ProductId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteMeteredProductError>> DeleteMeteredProductAsResult(DeleteMeteredProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMeteredProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMeteredProductRequest` | `src/AmazonDeadlineCloud/Requests/MeteredProducts/DeleteMeteredProductRequest.cs` |
| `DeleteMeteredProductError` | `src/AmazonDeadlineCloud/Errors/DeleteMeteredProductError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListAvailableMeteredProducts

- **Auth**: `options.Sigv4`
- **Signature**: `ListAvailableMeteredProducts(ListAvailableMeteredProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAvailableMeteredProductsResponse`
- **Result**: `Task<ApiResult<ListAvailableMeteredProductsResponse, ListAvailableMeteredProductsError>> ListAvailableMeteredProductsAsResult(ListAvailableMeteredProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAvailableMeteredProductsError>` — **Case A (typed)**
- **Error accessors**: `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAvailableMeteredProductsRequest` | `src/AmazonDeadlineCloud/Requests/MeteredProducts/ListAvailableMeteredProductsRequest.cs` |
| `ListAvailableMeteredProductsResponse` | `src/AmazonDeadlineCloud/Models/ListAvailableMeteredProductsResponse.cs` |
| `ListAvailableMeteredProductsError` | `src/AmazonDeadlineCloud/Errors/ListAvailableMeteredProductsError.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListMeteredProducts

- **Auth**: `options.Sigv4`
- **Signature**: `ListMeteredProducts(ListMeteredProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LicenseEndpointId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListMeteredProductsResponse`
- **Result**: `Task<ApiResult<ListMeteredProductsResponse, ListMeteredProductsError>> ListMeteredProductsAsResult(ListMeteredProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMeteredProductsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMeteredProductsRequest` | `src/AmazonDeadlineCloud/Requests/MeteredProducts/ListMeteredProductsRequest.cs` |
| `ListMeteredProductsResponse` | `src/AmazonDeadlineCloud/Models/ListMeteredProductsResponse.cs` |
| `ListMeteredProductsError` | `src/AmazonDeadlineCloud/Errors/ListMeteredProductsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### PutMeteredProduct

- **Auth**: `options.Sigv4`
- **Signature**: `PutMeteredProduct(PutMeteredProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LicenseEndpointId`, `ProductId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutMeteredProductError>> PutMeteredProductAsResult(PutMeteredProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutMeteredProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMeteredProductRequest` | `src/AmazonDeadlineCloud/Requests/MeteredProducts/PutMeteredProductRequest.cs` |
| `PutMeteredProductError` | `src/AmazonDeadlineCloud/Errors/PutMeteredProductError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


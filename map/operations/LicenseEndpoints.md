<!-- Generated file — do not edit; regenerated with the SDK. -->

# LicenseEndpoints — operations

Accessor: `client.LicenseEndpoints` · Source: `src/AmazonDeadlineCloud/Api/LicenseEndpoints.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLicenseEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLicenseEndpoint(CreateLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateLicenseEndpointResponse`
- **Result**: `Task<ApiResult<CreateLicenseEndpointResponse, CreateLicenseEndpointError>> CreateLicenseEndpointAsResult(CreateLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLicenseEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi([NotNullWhen(true)] out ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLicenseEndpointRequest` | `src/AmazonDeadlineCloud/Requests/LicenseEndpoints/CreateLicenseEndpointRequest.cs` |
| `LicenseEndpoints20231012Request` | `src/AmazonDeadlineCloud/Models/LicenseEndpoints20231012Request.cs` |
| `CreateLicenseEndpointResponse` | `src/AmazonDeadlineCloud/Models/CreateLicenseEndpointResponse.cs` |
| `CreateLicenseEndpointError` | `src/AmazonDeadlineCloud/Errors/CreateLicenseEndpointError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi` | `src/AmazonDeadlineCloud/Models/ServiceQuotaExceededExceptionAwsDeadlineCloudFleetsApi.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonDeadlineCloud/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### DeleteLicenseEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLicenseEndpoint(DeleteLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LicenseEndpointId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLicenseEndpointError>> DeleteLicenseEndpointAsResult(DeleteLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLicenseEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLicenseEndpointRequest` | `src/AmazonDeadlineCloud/Requests/LicenseEndpoints/DeleteLicenseEndpointRequest.cs` |
| `DeleteLicenseEndpointError` | `src/AmazonDeadlineCloud/Errors/DeleteLicenseEndpointError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDeadlineCloud/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetLicenseEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `GetLicenseEndpoint(GetLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `LicenseEndpointId`
- **Returns**: `GetLicenseEndpointResponse`
- **Result**: `Task<ApiResult<GetLicenseEndpointResponse, GetLicenseEndpointError>> GetLicenseEndpointAsResult(GetLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLicenseEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLicenseEndpointRequest` | `src/AmazonDeadlineCloud/Requests/LicenseEndpoints/GetLicenseEndpointRequest.cs` |
| `GetLicenseEndpointResponse` | `src/AmazonDeadlineCloud/Models/GetLicenseEndpointResponse.cs` |
| `GetLicenseEndpointError` | `src/AmazonDeadlineCloud/Errors/GetLicenseEndpointError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListLicenseEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `ListLicenseEndpoints(ListLicenseEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListLicenseEndpointsResponse`
- **Result**: `Task<ApiResult<ListLicenseEndpointsResponse, ListLicenseEndpointsError>> ListLicenseEndpointsAsResult(ListLicenseEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLicenseEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLicenseEndpointsRequest` | `src/AmazonDeadlineCloud/Requests/LicenseEndpoints/ListLicenseEndpointsRequest.cs` |
| `ListLicenseEndpointsResponse` | `src/AmazonDeadlineCloud/Models/ListLicenseEndpointsResponse.cs` |
| `ListLicenseEndpointsError` | `src/AmazonDeadlineCloud/Errors/ListLicenseEndpointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


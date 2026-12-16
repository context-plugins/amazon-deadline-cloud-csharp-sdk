<!-- Generated file — do not edit; regenerated with the SDK. -->

# Limits — operations

Accessor: `client.Limits` · Source: `src/AmazonDeadlineCloud/Api/Limits.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLimit

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLimit(CreateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `CreateLimitResponse`
- **Result**: `Task<ApiResult<CreateLimitResponse, CreateLimitError>> CreateLimitAsResult(CreateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLimitRequest` | `src/AmazonDeadlineCloud/Requests/Limits/CreateLimitRequest.cs` |
| `FarmsLimits20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsLimits20231012Request.cs` |
| `CreateLimitResponse` | `src/AmazonDeadlineCloud/Models/CreateLimitResponse.cs` |
| `CreateLimitError` | `src/AmazonDeadlineCloud/Errors/CreateLimitError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDeadlineCloud/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### DeleteLimit

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLimit(DeleteLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `LimitId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLimitError>> DeleteLimitAsResult(DeleteLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLimitRequest` | `src/AmazonDeadlineCloud/Requests/Limits/DeleteLimitRequest.cs` |
| `DeleteLimitError` | `src/AmazonDeadlineCloud/Errors/DeleteLimitError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetLimit

- **Auth**: `options.Sigv4`
- **Signature**: `GetLimit(GetLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `LimitId`
- **Returns**: `GetLimitResponse`
- **Result**: `Task<ApiResult<GetLimitResponse, GetLimitError>> GetLimitAsResult(GetLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLimitRequest` | `src/AmazonDeadlineCloud/Requests/Limits/GetLimitRequest.cs` |
| `GetLimitResponse` | `src/AmazonDeadlineCloud/Models/GetLimitResponse.cs` |
| `GetLimitError` | `src/AmazonDeadlineCloud/Errors/GetLimitError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListLimits

- **Auth**: `options.Sigv4`
- **Signature**: `ListLimits(ListLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListLimitsResponse`
- **Result**: `Task<ApiResult<ListLimitsResponse, ListLimitsError>> ListLimitsAsResult(ListLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLimitsRequest` | `src/AmazonDeadlineCloud/Requests/Limits/ListLimitsRequest.cs` |
| `ListLimitsResponse` | `src/AmazonDeadlineCloud/Models/ListLimitsResponse.cs` |
| `ListLimitsError` | `src/AmazonDeadlineCloud/Errors/ListLimitsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateLimit

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLimit(UpdateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `LimitId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLimitError>> UpdateLimitAsResult(UpdateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLimitRequest` | `src/AmazonDeadlineCloud/Requests/Limits/UpdateLimitRequest.cs` |
| `FarmsLimits20231012RequestUpdateLimit` | `src/AmazonDeadlineCloud/Models/FarmsLimits20231012RequestUpdateLimit.cs` |
| `UpdateLimitError` | `src/AmazonDeadlineCloud/Errors/UpdateLimitError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


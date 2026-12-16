<!-- Generated file — do not edit; regenerated with the SDK. -->

# Environments — operations

Accessor: `client.Environments` · Source: `src/AmazonDeadlineCloud/Api/Environments.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQueueEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQueueEnvironment(CreateQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`
- **Returns**: `CreateQueueEnvironmentResponse`
- **Result**: `Task<ApiResult<CreateQueueEnvironmentResponse, CreateQueueEnvironmentError>> CreateQueueEnvironmentAsResult(CreateQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateQueueEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQueueEnvironmentRequest` | `src/AmazonDeadlineCloud/Requests/Environments/CreateQueueEnvironmentRequest.cs` |
| `FarmsQueuesEnvironments20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsQueuesEnvironments20231012Request.cs` |
| `CreateQueueEnvironmentResponse` | `src/AmazonDeadlineCloud/Models/CreateQueueEnvironmentResponse.cs` |
| `CreateQueueEnvironmentError` | `src/AmazonDeadlineCloud/Errors/CreateQueueEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDeadlineCloud/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### DeleteQueueEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQueueEnvironment(DeleteQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `QueueEnvironmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteQueueEnvironmentError>> DeleteQueueEnvironmentAsResult(DeleteQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteQueueEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQueueEnvironmentRequest` | `src/AmazonDeadlineCloud/Requests/Environments/DeleteQueueEnvironmentRequest.cs` |
| `DeleteQueueEnvironmentError` | `src/AmazonDeadlineCloud/Errors/DeleteQueueEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetQueueEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueueEnvironment(GetQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `QueueEnvironmentId`
- **Returns**: `GetQueueEnvironmentResponse`
- **Result**: `Task<ApiResult<GetQueueEnvironmentResponse, GetQueueEnvironmentError>> GetQueueEnvironmentAsResult(GetQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueueEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueueEnvironmentRequest` | `src/AmazonDeadlineCloud/Requests/Environments/GetQueueEnvironmentRequest.cs` |
| `GetQueueEnvironmentResponse` | `src/AmazonDeadlineCloud/Models/GetQueueEnvironmentResponse.cs` |
| `GetQueueEnvironmentError` | `src/AmazonDeadlineCloud/Errors/GetQueueEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListQueueEnvironments

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueueEnvironments(ListQueueEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListQueueEnvironmentsResponse`
- **Result**: `Task<ApiResult<ListQueueEnvironmentsResponse, ListQueueEnvironmentsError>> ListQueueEnvironmentsAsResult(ListQueueEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueueEnvironmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueueEnvironmentsRequest` | `src/AmazonDeadlineCloud/Requests/Environments/ListQueueEnvironmentsRequest.cs` |
| `ListQueueEnvironmentsResponse` | `src/AmazonDeadlineCloud/Models/ListQueueEnvironmentsResponse.cs` |
| `ListQueueEnvironmentsError` | `src/AmazonDeadlineCloud/Errors/ListQueueEnvironmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateQueueEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueueEnvironment(UpdateQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `QueueEnvironmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateQueueEnvironmentError>> UpdateQueueEnvironmentAsResult(UpdateQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateQueueEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueEnvironmentRequest` | `src/AmazonDeadlineCloud/Requests/Environments/UpdateQueueEnvironmentRequest.cs` |
| `FarmsQueuesEnvironmentsQueueEnvironmentId20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsQueuesEnvironmentsQueueEnvironmentId20231012Request.cs` |
| `UpdateQueueEnvironmentError` | `src/AmazonDeadlineCloud/Errors/UpdateQueueEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# QueueLimitAssociations — operations

Accessor: `client.QueueLimitAssociations` · Source: `src/AmazonDeadlineCloud/Api/QueueLimitAssociations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQueueLimitAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQueueLimitAssociation(CreateQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CreateQueueLimitAssociationError>> CreateQueueLimitAssociationAsResult(CreateQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateQueueLimitAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQueueLimitAssociationRequest` | `src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/CreateQueueLimitAssociationRequest.cs` |
| `FarmsQueueLimitAssociations20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsQueueLimitAssociations20231012Request.cs` |
| `CreateQueueLimitAssociationError` | `src/AmazonDeadlineCloud/Errors/CreateQueueLimitAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### DeleteQueueLimitAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQueueLimitAssociation(DeleteQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `LimitId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteQueueLimitAssociationError>> DeleteQueueLimitAssociationAsResult(DeleteQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteQueueLimitAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQueueLimitAssociationRequest` | `src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/DeleteQueueLimitAssociationRequest.cs` |
| `DeleteQueueLimitAssociationError` | `src/AmazonDeadlineCloud/Errors/DeleteQueueLimitAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDeadlineCloud/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetQueueLimitAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueueLimitAssociation(GetQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `LimitId`
- **Returns**: `GetQueueLimitAssociationResponse`
- **Result**: `Task<ApiResult<GetQueueLimitAssociationResponse, GetQueueLimitAssociationError>> GetQueueLimitAssociationAsResult(GetQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueueLimitAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueueLimitAssociationRequest` | `src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/GetQueueLimitAssociationRequest.cs` |
| `GetQueueLimitAssociationResponse` | `src/AmazonDeadlineCloud/Models/GetQueueLimitAssociationResponse.cs` |
| `GetQueueLimitAssociationError` | `src/AmazonDeadlineCloud/Errors/GetQueueLimitAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListQueueLimitAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueueLimitAssociations(ListQueueLimitAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `queueId` ← `QueueId`, `limitId` ← `LimitId`
- **Returns**: `ListQueueLimitAssociationsResponse`
- **Result**: `Task<ApiResult<ListQueueLimitAssociationsResponse, ListQueueLimitAssociationsError>> ListQueueLimitAssociationsAsResult(ListQueueLimitAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueueLimitAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueueLimitAssociationsRequest` | `src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/ListQueueLimitAssociationsRequest.cs` |
| `ListQueueLimitAssociationsResponse` | `src/AmazonDeadlineCloud/Models/ListQueueLimitAssociationsResponse.cs` |
| `ListQueueLimitAssociationsError` | `src/AmazonDeadlineCloud/Errors/ListQueueLimitAssociationsError.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateQueueLimitAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueueLimitAssociation(UpdateQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `LimitId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateQueueLimitAssociationError>> UpdateQueueLimitAssociationAsResult(UpdateQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateQueueLimitAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueLimitAssociationRequest` | `src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/UpdateQueueLimitAssociationRequest.cs` |
| `FarmsQueueLimitAssociationsLimitId20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsQueueLimitAssociationsLimitId20231012Request.cs` |
| `UpdateQueueLimitAssociationError` | `src/AmazonDeadlineCloud/Errors/UpdateQueueLimitAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


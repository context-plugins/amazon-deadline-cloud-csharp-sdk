<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDeadlineCloud/Api/Operations.cs` · 26 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssumeFleetRoleForRead

- **Auth**: `options.Sigv4`
- **Signature**: `AssumeFleetRoleForRead(AssumeFleetRoleForReadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `FleetId`
- **Returns**: `AssumeFleetRoleForReadResponse`
- **Result**: `Task<ApiResult<AssumeFleetRoleForReadResponse, AssumeFleetRoleForReadError>> AssumeFleetRoleForReadAsResult(AssumeFleetRoleForReadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeFleetRoleForReadError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeFleetRoleForReadRequest` | `src/AmazonDeadlineCloud/Requests/Operations/AssumeFleetRoleForReadRequest.cs` |
| `AssumeFleetRoleForReadResponse` | `src/AmazonDeadlineCloud/Models/AssumeFleetRoleForReadResponse.cs` |
| `AssumeFleetRoleForReadError` | `src/AmazonDeadlineCloud/Errors/AssumeFleetRoleForReadError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### AssumeFleetRoleForWorker

- **Auth**: `options.Sigv4`
- **Signature**: `AssumeFleetRoleForWorker(AssumeFleetRoleForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `FleetId`, `WorkerId`
- **Returns**: `AssumeFleetRoleForWorkerResponse`
- **Result**: `Task<ApiResult<AssumeFleetRoleForWorkerResponse, AssumeFleetRoleForWorkerError>> AssumeFleetRoleForWorkerAsResult(AssumeFleetRoleForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeFleetRoleForWorkerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeFleetRoleForWorkerRequest` | `src/AmazonDeadlineCloud/Requests/Operations/AssumeFleetRoleForWorkerRequest.cs` |
| `AssumeFleetRoleForWorkerResponse` | `src/AmazonDeadlineCloud/Models/AssumeFleetRoleForWorkerResponse.cs` |
| `AssumeFleetRoleForWorkerError` | `src/AmazonDeadlineCloud/Errors/AssumeFleetRoleForWorkerError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDeadlineCloud/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### AssumeQueueRoleForRead

- **Auth**: `options.Sigv4`
- **Signature**: `AssumeQueueRoleForRead(AssumeQueueRoleForReadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`
- **Returns**: `AssumeQueueRoleForReadResponse`
- **Result**: `Task<ApiResult<AssumeQueueRoleForReadResponse, AssumeQueueRoleForReadError>> AssumeQueueRoleForReadAsResult(AssumeQueueRoleForReadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeQueueRoleForReadError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeQueueRoleForReadRequest` | `src/AmazonDeadlineCloud/Requests/Operations/AssumeQueueRoleForReadRequest.cs` |
| `AssumeQueueRoleForReadResponse` | `src/AmazonDeadlineCloud/Models/AssumeQueueRoleForReadResponse.cs` |
| `AssumeQueueRoleForReadError` | `src/AmazonDeadlineCloud/Errors/AssumeQueueRoleForReadError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### AssumeQueueRoleForUser

- **Auth**: `options.Sigv4`
- **Signature**: `AssumeQueueRoleForUser(AssumeQueueRoleForUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`
- **Returns**: `AssumeQueueRoleForUserResponse`
- **Result**: `Task<ApiResult<AssumeQueueRoleForUserResponse, AssumeQueueRoleForUserError>> AssumeQueueRoleForUserAsResult(AssumeQueueRoleForUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeQueueRoleForUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeQueueRoleForUserRequest` | `src/AmazonDeadlineCloud/Requests/Operations/AssumeQueueRoleForUserRequest.cs` |
| `AssumeQueueRoleForUserResponse` | `src/AmazonDeadlineCloud/Models/AssumeQueueRoleForUserResponse.cs` |
| `AssumeQueueRoleForUserError` | `src/AmazonDeadlineCloud/Errors/AssumeQueueRoleForUserError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### AssumeQueueRoleForWorker

- **Auth**: `options.Sigv4`
- **Signature**: `AssumeQueueRoleForWorker(AssumeQueueRoleForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `FleetId`, `WorkerId`, `QueueId`
- **Query params (wire ← C#)**: `queueId` ← `QueueId`
- **Returns**: `AssumeQueueRoleForWorkerResponse`
- **Result**: `Task<ApiResult<AssumeQueueRoleForWorkerResponse, AssumeQueueRoleForWorkerError>> AssumeQueueRoleForWorkerAsResult(AssumeQueueRoleForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssumeQueueRoleForWorkerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssumeQueueRoleForWorkerRequest` | `src/AmazonDeadlineCloud/Requests/Operations/AssumeQueueRoleForWorkerRequest.cs` |
| `AssumeQueueRoleForWorkerResponse` | `src/AmazonDeadlineCloud/Models/AssumeQueueRoleForWorkerResponse.cs` |
| `AssumeQueueRoleForWorkerError` | `src/AmazonDeadlineCloud/Errors/AssumeQueueRoleForWorkerError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDeadlineCloud/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchGetJob

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetJob(BatchGetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetJobResponse`
- **Result**: `Task<ApiResult<BatchGetJobResponse, BatchGetJobApiError>> BatchGetJobAsResult(BatchGetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetJobApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetJobRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchGetJobRequest.cs` |
| `BatchGetJob20231012Request` | `src/AmazonDeadlineCloud/Models/BatchGetJob20231012Request.cs` |
| `BatchGetJobResponse` | `src/AmazonDeadlineCloud/Models/BatchGetJobResponse.cs` |
| `BatchGetJobApiError` | `src/AmazonDeadlineCloud/Errors/BatchGetJobApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchGetJobEntity

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetJobEntity(BatchGetJobEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `FleetId`, `WorkerId`
- **Returns**: `BatchGetJobEntityResponse`
- **Result**: `Task<ApiResult<BatchGetJobEntityResponse, BatchGetJobEntityError>> BatchGetJobEntityAsResult(BatchGetJobEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetJobEntityError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetJobEntityRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchGetJobEntityRequest.cs` |
| `FarmsFleetsWorkersWorkerIdBatchGetJobEntity20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsFleetsWorkersWorkerIdBatchGetJobEntity20231012Request.cs` |
| `BatchGetJobEntityResponse` | `src/AmazonDeadlineCloud/Models/BatchGetJobEntityResponse.cs` |
| `BatchGetJobEntityError` | `src/AmazonDeadlineCloud/Errors/BatchGetJobEntityError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchGetSession

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetSession(BatchGetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetSessionResponse`
- **Result**: `Task<ApiResult<BatchGetSessionResponse, BatchGetSessionApiError>> BatchGetSessionAsResult(BatchGetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetSessionApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetSessionRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchGetSessionRequest.cs` |
| `BatchGetSession20231012Request` | `src/AmazonDeadlineCloud/Models/BatchGetSession20231012Request.cs` |
| `BatchGetSessionResponse` | `src/AmazonDeadlineCloud/Models/BatchGetSessionResponse.cs` |
| `BatchGetSessionApiError` | `src/AmazonDeadlineCloud/Errors/BatchGetSessionApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchGetSessionAction

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetSessionAction(BatchGetSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetSessionActionResponse`
- **Result**: `Task<ApiResult<BatchGetSessionActionResponse, BatchGetSessionActionApiError>> BatchGetSessionActionAsResult(BatchGetSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetSessionActionApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetSessionActionRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchGetSessionActionRequest.cs` |
| `BatchGetSessionAction20231012Request` | `src/AmazonDeadlineCloud/Models/BatchGetSessionAction20231012Request.cs` |
| `BatchGetSessionActionResponse` | `src/AmazonDeadlineCloud/Models/BatchGetSessionActionResponse.cs` |
| `BatchGetSessionActionApiError` | `src/AmazonDeadlineCloud/Errors/BatchGetSessionActionApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchGetStep

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetStep(BatchGetStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetStepResponse`
- **Result**: `Task<ApiResult<BatchGetStepResponse, BatchGetStepApiError>> BatchGetStepAsResult(BatchGetStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetStepApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetStepRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchGetStepRequest.cs` |
| `BatchGetStep20231012Request` | `src/AmazonDeadlineCloud/Models/BatchGetStep20231012Request.cs` |
| `BatchGetStepResponse` | `src/AmazonDeadlineCloud/Models/BatchGetStepResponse.cs` |
| `BatchGetStepApiError` | `src/AmazonDeadlineCloud/Errors/BatchGetStepApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchGetTask

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetTask(BatchGetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetTaskResponse`
- **Result**: `Task<ApiResult<BatchGetTaskResponse, BatchGetTaskApiError>> BatchGetTaskAsResult(BatchGetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetTaskApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetTaskRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchGetTaskRequest.cs` |
| `BatchGetTask20231012Request` | `src/AmazonDeadlineCloud/Models/BatchGetTask20231012Request.cs` |
| `BatchGetTaskResponse` | `src/AmazonDeadlineCloud/Models/BatchGetTaskResponse.cs` |
| `BatchGetTaskApiError` | `src/AmazonDeadlineCloud/Errors/BatchGetTaskApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchGetWorker

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetWorker(BatchGetWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetWorkerResponse`
- **Result**: `Task<ApiResult<BatchGetWorkerResponse, BatchGetWorkerApiError>> BatchGetWorkerAsResult(BatchGetWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetWorkerApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetWorkerRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchGetWorkerRequest.cs` |
| `BatchGetWorker20231012Request` | `src/AmazonDeadlineCloud/Models/BatchGetWorker20231012Request.cs` |
| `BatchGetWorkerResponse` | `src/AmazonDeadlineCloud/Models/BatchGetWorkerResponse.cs` |
| `BatchGetWorkerApiError` | `src/AmazonDeadlineCloud/Errors/BatchGetWorkerApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchUpdateJob

- **Auth**: `options.Sigv4`
- **Signature**: `BatchUpdateJob(BatchUpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchUpdateJobResponse`
- **Result**: `Task<ApiResult<BatchUpdateJobResponse, BatchUpdateJobApiError>> BatchUpdateJobAsResult(BatchUpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchUpdateJobApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpdateJobRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchUpdateJobRequest.cs` |
| `BatchUpdateJob20231012Request` | `src/AmazonDeadlineCloud/Models/BatchUpdateJob20231012Request.cs` |
| `BatchUpdateJobResponse` | `src/AmazonDeadlineCloud/Models/BatchUpdateJobResponse.cs` |
| `BatchUpdateJobApiError` | `src/AmazonDeadlineCloud/Errors/BatchUpdateJobApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### BatchUpdateTask

- **Auth**: `options.Sigv4`
- **Signature**: `BatchUpdateTask(BatchUpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchUpdateTaskResponse`
- **Result**: `Task<ApiResult<BatchUpdateTaskResponse, BatchUpdateTaskApiError>> BatchUpdateTaskAsResult(BatchUpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchUpdateTaskApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpdateTaskRequest` | `src/AmazonDeadlineCloud/Requests/Operations/BatchUpdateTaskRequest.cs` |
| `BatchUpdateTask20231012Request` | `src/AmazonDeadlineCloud/Models/BatchUpdateTask20231012Request.cs` |
| `BatchUpdateTaskResponse` | `src/AmazonDeadlineCloud/Models/BatchUpdateTaskResponse.cs` |
| `BatchUpdateTaskApiError` | `src/AmazonDeadlineCloud/Errors/BatchUpdateTaskApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### CopyJobTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CopyJobTemplate(CopyJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`
- **Returns**: `CopyJobTemplateResponse`
- **Result**: `Task<ApiResult<CopyJobTemplateResponse, CopyJobTemplateError>> CopyJobTemplateAsResult(CopyJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyJobTemplateRequest` | `src/AmazonDeadlineCloud/Requests/Operations/CopyJobTemplateRequest.cs` |
| `FarmsQueuesJobsJobIdTemplate20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsQueuesJobsJobIdTemplate20231012Request.cs` |
| `CopyJobTemplateResponse` | `src/AmazonDeadlineCloud/Models/CopyJobTemplateResponse.cs` |
| `CopyJobTemplateError` | `src/AmazonDeadlineCloud/Errors/CopyJobTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetMonitorSettings

- **Auth**: `options.Sigv4`
- **Signature**: `GetMonitorSettings(GetMonitorSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorId`
- **Returns**: `GetMonitorSettingsResponse`
- **Result**: `Task<ApiResult<GetMonitorSettingsResponse, GetMonitorSettingsError>> GetMonitorSettingsAsResult(GetMonitorSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMonitorSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMonitorSettingsRequest` | `src/AmazonDeadlineCloud/Requests/Operations/GetMonitorSettingsRequest.cs` |
| `GetMonitorSettingsResponse` | `src/AmazonDeadlineCloud/Models/GetMonitorSettingsResponse.cs` |
| `GetMonitorSettingsError` | `src/AmazonDeadlineCloud/Errors/GetMonitorSettingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetSessionAction

- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionAction(GetSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`, `SessionActionId`
- **Returns**: `GetSessionActionResponse`
- **Result**: `Task<ApiResult<GetSessionActionResponse, GetSessionActionError>> GetSessionActionAsResult(GetSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionActionRequest` | `src/AmazonDeadlineCloud/Requests/Operations/GetSessionActionRequest.cs` |
| `GetSessionActionResponse` | `src/AmazonDeadlineCloud/Models/GetSessionActionResponse.cs` |
| `GetSessionActionError` | `src/AmazonDeadlineCloud/Errors/GetSessionActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetSessionsStatisticsAggregation

- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionsStatisticsAggregation(GetSessionsStatisticsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `AggregationId`
- **Query params (wire ← C#)**: `aggregationId` ← `AggregationId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetSessionsStatisticsAggregationResponse`
- **Result**: `Task<ApiResult<GetSessionsStatisticsAggregationResponse, GetSessionsStatisticsAggregationError>> GetSessionsStatisticsAggregationAsResult(GetSessionsStatisticsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionsStatisticsAggregationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionsStatisticsAggregationRequest` | `src/AmazonDeadlineCloud/Requests/Operations/GetSessionsStatisticsAggregationRequest.cs` |
| `GetSessionsStatisticsAggregationResponse` | `src/AmazonDeadlineCloud/Models/GetSessionsStatisticsAggregationResponse.cs` |
| `GetSessionsStatisticsAggregationError` | `src/AmazonDeadlineCloud/Errors/GetSessionsStatisticsAggregationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListJobParameterDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobParameterDefinitions(ListJobParameterDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListJobParameterDefinitionsResponse`
- **Result**: `Task<ApiResult<ListJobParameterDefinitionsResponse, ListJobParameterDefinitionsError>> ListJobParameterDefinitionsAsResult(ListJobParameterDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobParameterDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobParameterDefinitionsRequest` | `src/AmazonDeadlineCloud/Requests/Operations/ListJobParameterDefinitionsRequest.cs` |
| `ListJobParameterDefinitionsResponse` | `src/AmazonDeadlineCloud/Models/ListJobParameterDefinitionsResponse.cs` |
| `ListJobParameterDefinitionsError` | `src/AmazonDeadlineCloud/Errors/ListJobParameterDefinitionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListMemberships

- **Auth**: `options.Sigv4`
- **Signature**: `ListMemberships(ListMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PrincipalId`
- **Query params (wire ← C#)**: `principalId` ← `PrincipalId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `identityStoreId` ← `IdentityStoreId`, `identityCenterRegion` ← `IdentityCenterRegion`, `resourceTypes` ← `ResourceTypes`
- **Returns**: `ListMembershipsResponse`
- **Result**: `Task<ApiResult<ListMembershipsResponse, ListMembershipsError>> ListMembershipsAsResult(ListMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMembershipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembershipsRequest` | `src/AmazonDeadlineCloud/Requests/Operations/ListMembershipsRequest.cs` |
| `ResourceType` | `src/AmazonDeadlineCloud/Models/Enums/ResourceType.cs` |
| `ListMembershipsResponse` | `src/AmazonDeadlineCloud/Models/ListMembershipsResponse.cs` |
| `ListMembershipsError` | `src/AmazonDeadlineCloud/Errors/ListMembershipsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListSessionActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListSessionActions(ListSessionActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `sessionId` ← `SessionId`, `taskId` ← `TaskId`
- **Returns**: `ListSessionActionsResponse`
- **Result**: `Task<ApiResult<ListSessionActionsResponse, ListSessionActionsError>> ListSessionActionsAsResult(ListSessionActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSessionActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSessionActionsRequest` | `src/AmazonDeadlineCloud/Requests/Operations/ListSessionActionsRequest.cs` |
| `ListSessionActionsResponse` | `src/AmazonDeadlineCloud/Models/ListSessionActionsResponse.cs` |
| `ListSessionActionsError` | `src/AmazonDeadlineCloud/Errors/ListSessionActionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListStepConsumers

- **Auth**: `options.Sigv4`
- **Signature**: `ListStepConsumers(ListStepConsumersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`, `StepId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListStepConsumersResponse`
- **Result**: `Task<ApiResult<ListStepConsumersResponse, ListStepConsumersError>> ListStepConsumersAsResult(ListStepConsumersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStepConsumersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStepConsumersRequest` | `src/AmazonDeadlineCloud/Requests/Operations/ListStepConsumersRequest.cs` |
| `ListStepConsumersResponse` | `src/AmazonDeadlineCloud/Models/ListStepConsumersResponse.cs` |
| `ListStepConsumersError` | `src/AmazonDeadlineCloud/Errors/ListStepConsumersError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListStepDependencies

- **Auth**: `options.Sigv4`
- **Signature**: `ListStepDependencies(ListStepDependenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`, `StepId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListStepDependenciesResponse`
- **Result**: `Task<ApiResult<ListStepDependenciesResponse, ListStepDependenciesError>> ListStepDependenciesAsResult(ListStepDependenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStepDependenciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStepDependenciesRequest` | `src/AmazonDeadlineCloud/Requests/Operations/ListStepDependenciesRequest.cs` |
| `ListStepDependenciesResponse` | `src/AmazonDeadlineCloud/Models/ListStepDependenciesResponse.cs` |
| `ListStepDependenciesError` | `src/AmazonDeadlineCloud/Errors/ListStepDependenciesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### StartSessionsStatisticsAggregation

- **Auth**: `options.Sigv4`
- **Signature**: `StartSessionsStatisticsAggregation(StartSessionsStatisticsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `StartSessionsStatisticsAggregationResponse`
- **Result**: `Task<ApiResult<StartSessionsStatisticsAggregationResponse, StartSessionsStatisticsAggregationError>> StartSessionsStatisticsAggregationAsResult(StartSessionsStatisticsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartSessionsStatisticsAggregationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSessionsStatisticsAggregationRequest` | `src/AmazonDeadlineCloud/Requests/Operations/StartSessionsStatisticsAggregationRequest.cs` |
| `FarmsSessionsStatisticsAggregation20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsSessionsStatisticsAggregation20231012Request.cs` |
| `StartSessionsStatisticsAggregationResponse` | `src/AmazonDeadlineCloud/Models/StartSessionsStatisticsAggregationResponse.cs` |
| `StartSessionsStatisticsAggregationError` | `src/AmazonDeadlineCloud/Errors/StartSessionsStatisticsAggregationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateMonitorSettings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMonitorSettings(UpdateMonitorSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateMonitorSettingsError>> UpdateMonitorSettingsAsResult(UpdateMonitorSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMonitorSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMonitorSettingsRequest` | `src/AmazonDeadlineCloud/Requests/Operations/UpdateMonitorSettingsRequest.cs` |
| `MonitorsSettings20231012Request` | `src/AmazonDeadlineCloud/Models/MonitorsSettings20231012Request.cs` |
| `UpdateMonitorSettingsError` | `src/AmazonDeadlineCloud/Errors/UpdateMonitorSettingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateWorkerSchedule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkerSchedule(UpdateWorkerScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `FleetId`, `WorkerId`
- **Returns**: `UpdateWorkerScheduleResponse`
- **Result**: `Task<ApiResult<UpdateWorkerScheduleResponse, UpdateWorkerScheduleError>> UpdateWorkerScheduleAsResult(UpdateWorkerScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkerScheduleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkerScheduleRequest` | `src/AmazonDeadlineCloud/Requests/Operations/UpdateWorkerScheduleRequest.cs` |
| `FarmsFleetsWorkersWorkerIdSchedule20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsFleetsWorkersWorkerIdSchedule20231012Request.cs` |
| `UpdateWorkerScheduleResponse` | `src/AmazonDeadlineCloud/Models/UpdateWorkerScheduleResponse.cs` |
| `UpdateWorkerScheduleError` | `src/AmazonDeadlineCloud/Errors/UpdateWorkerScheduleError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDeadlineCloud/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


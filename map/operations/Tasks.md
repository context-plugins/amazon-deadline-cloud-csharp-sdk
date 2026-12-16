<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tasks — operations

Accessor: `client.Tasks` · Source: `src/AmazonDeadlineCloud/Api/Tasks.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetTask

- **Auth**: `options.Sigv4`
- **Signature**: `GetTask(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`, `StepId`, `TaskId`
- **Returns**: `GetTaskResponse`
- **Result**: `Task<ApiResult<GetTaskResponse, GetTaskError>> GetTaskAsResult(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTaskRequest` | `src/AmazonDeadlineCloud/Requests/Tasks/GetTaskRequest.cs` |
| `GetTaskResponse` | `src/AmazonDeadlineCloud/Models/GetTaskResponse.cs` |
| `GetTaskError` | `src/AmazonDeadlineCloud/Errors/GetTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListTasks

- **Auth**: `options.Sigv4`
- **Signature**: `ListTasks(ListTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`, `StepId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListTasksResponse`
- **Result**: `Task<ApiResult<ListTasksResponse, ListTasksError>> ListTasksAsResult(ListTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTasksRequest` | `src/AmazonDeadlineCloud/Requests/Tasks/ListTasksRequest.cs` |
| `ListTasksResponse` | `src/AmazonDeadlineCloud/Models/ListTasksResponse.cs` |
| `ListTasksError` | `src/AmazonDeadlineCloud/Errors/ListTasksError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateTask

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `JobId`, `StepId`, `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateTaskError>> UpdateTaskAsResult(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskRequest` | `src/AmazonDeadlineCloud/Requests/Tasks/UpdateTaskRequest.cs` |
| `FarmsQueuesJobsJobIdStepsStepIdTasksTaskId20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsQueuesJobsJobIdStepsStepIdTasksTaskId20231012Request.cs` |
| `UpdateTaskError` | `src/AmazonDeadlineCloud/Errors/UpdateTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDeadlineCloud/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


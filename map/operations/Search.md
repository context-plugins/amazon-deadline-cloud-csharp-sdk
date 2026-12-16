<!-- Generated file — do not edit; regenerated with the SDK. -->

# Search — operations

Accessor: `client.Search` · Source: `src/AmazonDeadlineCloud/Api/Search.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SearchJobs

- **Auth**: `options.Sigv4`
- **Signature**: `SearchJobs(SearchJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `SearchJobsResponse`
- **Result**: `Task<ApiResult<SearchJobsResponse, SearchJobsError>> SearchJobsAsResult(SearchJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchJobsRequest` | `src/AmazonDeadlineCloud/Requests/Search/SearchJobsRequest.cs` |
| `FarmsSearchJobs20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsSearchJobs20231012Request.cs` |
| `SearchJobsResponse` | `src/AmazonDeadlineCloud/Models/SearchJobsResponse.cs` |
| `SearchJobsError` | `src/AmazonDeadlineCloud/Errors/SearchJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### SearchSteps

- **Auth**: `options.Sigv4`
- **Signature**: `SearchSteps(SearchStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `SearchStepsResponse`
- **Result**: `Task<ApiResult<SearchStepsResponse, SearchStepsError>> SearchStepsAsResult(SearchStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchStepsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchStepsRequest` | `src/AmazonDeadlineCloud/Requests/Search/SearchStepsRequest.cs` |
| `FarmsSearchSteps20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsSearchSteps20231012Request.cs` |
| `SearchStepsResponse` | `src/AmazonDeadlineCloud/Models/SearchStepsResponse.cs` |
| `SearchStepsError` | `src/AmazonDeadlineCloud/Errors/SearchStepsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### SearchTasks

- **Auth**: `options.Sigv4`
- **Signature**: `SearchTasks(SearchTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `SearchTasksResponse`
- **Result**: `Task<ApiResult<SearchTasksResponse, SearchTasksError>> SearchTasksAsResult(SearchTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchTasksRequest` | `src/AmazonDeadlineCloud/Requests/Search/SearchTasksRequest.cs` |
| `FarmsSearchTasks20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsSearchTasks20231012Request.cs` |
| `SearchTasksResponse` | `src/AmazonDeadlineCloud/Models/SearchTasksResponse.cs` |
| `SearchTasksError` | `src/AmazonDeadlineCloud/Errors/SearchTasksError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### SearchWorkers

- **Auth**: `options.Sigv4`
- **Signature**: `SearchWorkers(SearchWorkersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `SearchWorkersResponse`
- **Result**: `Task<ApiResult<SearchWorkersResponse, SearchWorkersError>> SearchWorkersAsResult(SearchWorkersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchWorkersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchWorkersRequest` | `src/AmazonDeadlineCloud/Requests/Search/SearchWorkersRequest.cs` |
| `FarmsSearchWorkers20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsSearchWorkers20231012Request.cs` |
| `SearchWorkersResponse` | `src/AmazonDeadlineCloud/Models/SearchWorkersResponse.cs` |
| `SearchWorkersError` | `src/AmazonDeadlineCloud/Errors/SearchWorkersError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


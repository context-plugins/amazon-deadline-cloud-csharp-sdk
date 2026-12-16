<!-- Generated file — do not edit; regenerated with the SDK. -->

# StorageProfiles — operations

Accessor: `client.StorageProfiles` · Source: `src/AmazonDeadlineCloud/Api/StorageProfiles.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStorageProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStorageProfile(CreateStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `CreateStorageProfileResponse`
- **Result**: `Task<ApiResult<CreateStorageProfileResponse, CreateStorageProfileError>> CreateStorageProfileAsResult(CreateStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateStorageProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStorageProfileRequest` | `src/AmazonDeadlineCloud/Requests/StorageProfiles/CreateStorageProfileRequest.cs` |
| `FarmsStorageProfiles20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsStorageProfiles20231012Request.cs` |
| `CreateStorageProfileResponse` | `src/AmazonDeadlineCloud/Models/CreateStorageProfileResponse.cs` |
| `CreateStorageProfileError` | `src/AmazonDeadlineCloud/Errors/CreateStorageProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDeadlineCloud/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### DeleteStorageProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStorageProfile(DeleteStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `StorageProfileId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteStorageProfileError>> DeleteStorageProfileAsResult(DeleteStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteStorageProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStorageProfileRequest` | `src/AmazonDeadlineCloud/Requests/StorageProfiles/DeleteStorageProfileRequest.cs` |
| `DeleteStorageProfileError` | `src/AmazonDeadlineCloud/Errors/DeleteStorageProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetStorageProfile

- **Auth**: `options.Sigv4`
- **Signature**: `GetStorageProfile(GetStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `StorageProfileId`
- **Returns**: `GetStorageProfileResponse`
- **Result**: `Task<ApiResult<GetStorageProfileResponse, GetStorageProfileError>> GetStorageProfileAsResult(GetStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStorageProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStorageProfileRequest` | `src/AmazonDeadlineCloud/Requests/StorageProfiles/GetStorageProfileRequest.cs` |
| `GetStorageProfileResponse` | `src/AmazonDeadlineCloud/Models/GetStorageProfileResponse.cs` |
| `GetStorageProfileError` | `src/AmazonDeadlineCloud/Errors/GetStorageProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetStorageProfileForQueue

- **Auth**: `options.Sigv4`
- **Signature**: `GetStorageProfileForQueue(GetStorageProfileForQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `StorageProfileId`
- **Returns**: `GetStorageProfileForQueueResponse`
- **Result**: `Task<ApiResult<GetStorageProfileForQueueResponse, GetStorageProfileForQueueError>> GetStorageProfileForQueueAsResult(GetStorageProfileForQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStorageProfileForQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStorageProfileForQueueRequest` | `src/AmazonDeadlineCloud/Requests/StorageProfiles/GetStorageProfileForQueueRequest.cs` |
| `GetStorageProfileForQueueResponse` | `src/AmazonDeadlineCloud/Models/GetStorageProfileForQueueResponse.cs` |
| `GetStorageProfileForQueueError` | `src/AmazonDeadlineCloud/Errors/GetStorageProfileForQueueError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListStorageProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `ListStorageProfiles(ListStorageProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListStorageProfilesResponse`
- **Result**: `Task<ApiResult<ListStorageProfilesResponse, ListStorageProfilesError>> ListStorageProfilesAsResult(ListStorageProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStorageProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStorageProfilesRequest` | `src/AmazonDeadlineCloud/Requests/StorageProfiles/ListStorageProfilesRequest.cs` |
| `ListStorageProfilesResponse` | `src/AmazonDeadlineCloud/Models/ListStorageProfilesResponse.cs` |
| `ListStorageProfilesError` | `src/AmazonDeadlineCloud/Errors/ListStorageProfilesError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListStorageProfilesForQueue

- **Auth**: `options.Sigv4`
- **Signature**: `ListStorageProfilesForQueue(ListStorageProfilesForQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListStorageProfilesForQueueResponse`
- **Result**: `Task<ApiResult<ListStorageProfilesForQueueResponse, ListStorageProfilesForQueueError>> ListStorageProfilesForQueueAsResult(ListStorageProfilesForQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStorageProfilesForQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStorageProfilesForQueueRequest` | `src/AmazonDeadlineCloud/Requests/StorageProfiles/ListStorageProfilesForQueueRequest.cs` |
| `ListStorageProfilesForQueueResponse` | `src/AmazonDeadlineCloud/Models/ListStorageProfilesForQueueResponse.cs` |
| `ListStorageProfilesForQueueError` | `src/AmazonDeadlineCloud/Errors/ListStorageProfilesForQueueError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateStorageProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStorageProfile(UpdateStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `StorageProfileId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateStorageProfileError>> UpdateStorageProfileAsResult(UpdateStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateStorageProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStorageProfileRequest` | `src/AmazonDeadlineCloud/Requests/StorageProfiles/UpdateStorageProfileRequest.cs` |
| `FarmsStorageProfiles20231012RequestUpdateStorageProfile` | `src/AmazonDeadlineCloud/Models/FarmsStorageProfiles20231012RequestUpdateStorageProfile.cs` |
| `UpdateStorageProfileError` | `src/AmazonDeadlineCloud/Errors/UpdateStorageProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


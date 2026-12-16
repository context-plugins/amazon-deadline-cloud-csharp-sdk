<!-- Generated file — do not edit; regenerated with the SDK. -->

# Farms — operations

Accessor: `client.Farms` · Source: `src/AmazonDeadlineCloud/Api/Farms.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFarm

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFarm(CreateFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFarmResponse`
- **Result**: `Task<ApiResult<CreateFarmResponse, CreateFarmError>> CreateFarmAsResult(CreateFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFarmError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFarmRequest` | `src/AmazonDeadlineCloud/Requests/Farms/CreateFarmRequest.cs` |
| `Farms20231012Request` | `src/AmazonDeadlineCloud/Models/Farms20231012Request.cs` |
| `CreateFarmResponse` | `src/AmazonDeadlineCloud/Models/CreateFarmResponse.cs` |
| `CreateFarmError` | `src/AmazonDeadlineCloud/Errors/CreateFarmError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonDeadlineCloud/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### DeleteFarm

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFarm(DeleteFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteFarmError>> DeleteFarmAsResult(DeleteFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFarmError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFarmRequest` | `src/AmazonDeadlineCloud/Requests/Farms/DeleteFarmRequest.cs` |
| `DeleteFarmError` | `src/AmazonDeadlineCloud/Errors/DeleteFarmError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetFarm

- **Auth**: `options.Sigv4`
- **Signature**: `GetFarm(GetFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `GetFarmResponse`
- **Result**: `Task<ApiResult<GetFarmResponse, GetFarmError>> GetFarmAsResult(GetFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFarmError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFarmRequest` | `src/AmazonDeadlineCloud/Requests/Farms/GetFarmRequest.cs` |
| `GetFarmResponse` | `src/AmazonDeadlineCloud/Models/GetFarmResponse.cs` |
| `GetFarmError` | `src/AmazonDeadlineCloud/Errors/GetFarmError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListFarms

- **Auth**: `options.Sigv4`
- **Signature**: `ListFarms(ListFarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `principalId` ← `PrincipalId`
- **Returns**: `ListFarmsResponse`
- **Result**: `Task<ApiResult<ListFarmsResponse, ListFarmsError>> ListFarmsAsResult(ListFarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFarmsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFarmsRequest` | `src/AmazonDeadlineCloud/Requests/Farms/ListFarmsRequest.cs` |
| `ListFarmsResponse` | `src/AmazonDeadlineCloud/Models/ListFarmsResponse.cs` |
| `ListFarmsError` | `src/AmazonDeadlineCloud/Errors/ListFarmsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateFarm

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFarm(UpdateFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateFarmError>> UpdateFarmAsResult(UpdateFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFarmError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFarmRequest` | `src/AmazonDeadlineCloud/Requests/Farms/UpdateFarmRequest.cs` |
| `Farms20231012RequestUpdateFarm` | `src/AmazonDeadlineCloud/Models/Farms20231012RequestUpdateFarm.cs` |
| `UpdateFarmError` | `src/AmazonDeadlineCloud/Errors/UpdateFarmError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


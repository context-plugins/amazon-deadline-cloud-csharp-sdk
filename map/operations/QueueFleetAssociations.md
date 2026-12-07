<!-- Generated file — do not edit; regenerated with the SDK. -->

# QueueFleetAssociations — operations

Accessor: `client.QueueFleetAssociations` · Source: `src/AmazonDeadlineCloud/Api/QueueFleetAssociations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateQueueFleetAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateQueueFleetAssociation(CreateQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CreateQueueFleetAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateQueueFleetAssociationRequest` | `src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/CreateQueueFleetAssociationRequest.cs` |
| `FarmsQueueFleetAssociations20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsQueueFleetAssociations20231012Request.cs` |
| `CreateQueueFleetAssociationError` | `src/AmazonDeadlineCloud/Errors/CreateQueueFleetAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### DeleteQueueFleetAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQueueFleetAssociation(DeleteQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `FleetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteQueueFleetAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQueueFleetAssociationRequest` | `src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/DeleteQueueFleetAssociationRequest.cs` |
| `DeleteQueueFleetAssociationError` | `src/AmazonDeadlineCloud/Errors/DeleteQueueFleetAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDeadlineCloud/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### GetQueueFleetAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueueFleetAssociation(GetQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `FleetId`
- **Returns**: `GetQueueFleetAssociationResponse`
- **Error**: `ApiException<GetQueueFleetAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueueFleetAssociationRequest` | `src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/GetQueueFleetAssociationRequest.cs` |
| `GetQueueFleetAssociationResponse` | `src/AmazonDeadlineCloud/Models/GetQueueFleetAssociationResponse.cs` |
| `GetQueueFleetAssociationError` | `src/AmazonDeadlineCloud/Errors/GetQueueFleetAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### ListQueueFleetAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueueFleetAssociations(ListQueueFleetAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `queueId` ← `QueueId`, `fleetId` ← `FleetId`
- **Returns**: `ListQueueFleetAssociationsResponse`
- **Error**: `ApiException<ListQueueFleetAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueueFleetAssociationsRequest` | `src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/ListQueueFleetAssociationsRequest.cs` |
| `ListQueueFleetAssociationsResponse` | `src/AmazonDeadlineCloud/Models/ListQueueFleetAssociationsResponse.cs` |
| `ListQueueFleetAssociationsError` | `src/AmazonDeadlineCloud/Errors/ListQueueFleetAssociationsError.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |

### UpdateQueueFleetAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateQueueFleetAssociation(UpdateQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FarmId`, `QueueId`, `FleetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UpdateQueueFleetAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateQueueFleetAssociationRequest` | `src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/UpdateQueueFleetAssociationRequest.cs` |
| `FarmsQueueFleetAssociationsFleetId20231012Request` | `src/AmazonDeadlineCloud/Models/FarmsQueueFleetAssociationsFleetId20231012Request.cs` |
| `UpdateQueueFleetAssociationError` | `src/AmazonDeadlineCloud/Errors/UpdateQueueFleetAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDeadlineCloud/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDeadlineCloud/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDeadlineCloud/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDeadlineCloud/Models/ThrottlingException.cs` |
| `InternalServerErrorException` | `src/AmazonDeadlineCloud/Models/InternalServerErrorException.cs` |


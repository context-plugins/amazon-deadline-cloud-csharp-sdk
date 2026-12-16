# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDeadlineCloudClient](src/AmazonDeadlineCloud/AmazonDeadlineCloudClient.cs)

## Budgets

> Source: [Budgets](src/AmazonDeadlineCloud/Api/Budgets.cs)

<details>
<summary><code>Task&lt;CreateBudgetResponse&gt; CreateBudget(CreateBudgetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a budget to set spending thresholds for your rendering activity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Budgets.CreateBudget(new CreateBudgetRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type CreateBudgetResponse
}
catch (ApiException<CreateBudgetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Budgets.CreateBudgetAsResult(new CreateBudgetRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateBudgetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBudgetRequest](src/AmazonDeadlineCloud/Requests/Budgets/CreateBudgetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateBudgetResponse](src/AmazonDeadlineCloud/Models/CreateBudgetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateBudgetError](src/AmazonDeadlineCloud/Errors/CreateBudgetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateBudgetResponse, CreateBudgetError&gt;&gt; CreateBudgetAsResult(CreateBudgetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteBudget(DeleteBudgetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a budget.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Budgets.DeleteBudget(new DeleteBudgetRequest
    {
        FarmId = "some example string",
        BudgetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteBudgetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Budgets.DeleteBudgetAsResult(new DeleteBudgetRequest
{
    FarmId = "some example string",
    BudgetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBudgetRequest](src/AmazonDeadlineCloud/Requests/Budgets/DeleteBudgetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteBudgetError](src/AmazonDeadlineCloud/Errors/DeleteBudgetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteBudgetError&gt;&gt; DeleteBudgetAsResult(DeleteBudgetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBudgetResponse&gt; GetBudget(GetBudgetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a budget.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Budgets.GetBudget(new GetBudgetRequest
    {
        FarmId = "some example string",
        BudgetId = "some example string",
    });
    // TODO: Handle 'response' of type GetBudgetResponse
}
catch (ApiException<GetBudgetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Budgets.GetBudgetAsResult(new GetBudgetRequest
{
    FarmId = "some example string",
    BudgetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBudgetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBudgetRequest](src/AmazonDeadlineCloud/Requests/Budgets/GetBudgetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBudgetResponse](src/AmazonDeadlineCloud/Models/GetBudgetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetBudgetError](src/AmazonDeadlineCloud/Errors/GetBudgetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBudgetResponse, GetBudgetError&gt;&gt; GetBudgetAsResult(GetBudgetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBudgetsResponse&gt; ListBudgets(ListBudgetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of budgets in a farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Budgets.ListBudgets(new ListBudgetsRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type ListBudgetsResponse
}
catch (ApiException<ListBudgetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Budgets.ListBudgetsAsResult(new ListBudgetsRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBudgetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBudgetsRequest](src/AmazonDeadlineCloud/Requests/Budgets/ListBudgetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBudgetsResponse](src/AmazonDeadlineCloud/Models/ListBudgetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListBudgetsError](src/AmazonDeadlineCloud/Errors/ListBudgetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBudgetsResponse, ListBudgetsError&gt;&gt; ListBudgetsAsResult(ListBudgetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateBudget(UpdateBudgetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a budget that sets spending thresholds for rendering activity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Budgets.UpdateBudget(new UpdateBudgetRequest
    {
        FarmId = "some example string",
        BudgetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateBudgetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Budgets.UpdateBudgetAsResult(new UpdateBudgetRequest
{
    FarmId = "some example string",
    BudgetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBudgetRequest](src/AmazonDeadlineCloud/Requests/Budgets/UpdateBudgetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateBudgetError](src/AmazonDeadlineCloud/Errors/UpdateBudgetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateBudgetError&gt;&gt; UpdateBudgetAsResult(UpdateBudgetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Environments

> Source: [Environments](src/AmazonDeadlineCloud/Api/Environments.cs)

<details>
<summary><code>Task&lt;CreateQueueEnvironmentResponse&gt; CreateQueueEnvironment(CreateQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an environment for a queue that defines how jobs in the queue run.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.CreateQueueEnvironment(new CreateQueueEnvironmentRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type CreateQueueEnvironmentResponse
}
catch (ApiException<CreateQueueEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.CreateQueueEnvironmentAsResult(new CreateQueueEnvironmentRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateQueueEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateQueueEnvironmentRequest](src/AmazonDeadlineCloud/Requests/Environments/CreateQueueEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateQueueEnvironmentResponse](src/AmazonDeadlineCloud/Models/CreateQueueEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateQueueEnvironmentError](src/AmazonDeadlineCloud/Errors/CreateQueueEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateQueueEnvironmentResponse, CreateQueueEnvironmentError&gt;&gt; CreateQueueEnvironmentAsResult(CreateQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteQueueEnvironment(DeleteQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a queue environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.DeleteQueueEnvironment(new DeleteQueueEnvironmentRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        QueueEnvironmentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteQueueEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.DeleteQueueEnvironmentAsResult(new DeleteQueueEnvironmentRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    QueueEnvironmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQueueEnvironmentRequest](src/AmazonDeadlineCloud/Requests/Environments/DeleteQueueEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteQueueEnvironmentError](src/AmazonDeadlineCloud/Errors/DeleteQueueEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteQueueEnvironmentError&gt;&gt; DeleteQueueEnvironmentAsResult(DeleteQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueueEnvironmentResponse&gt; GetQueueEnvironment(GetQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a queue environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.GetQueueEnvironment(new GetQueueEnvironmentRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        QueueEnvironmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetQueueEnvironmentResponse
}
catch (ApiException<GetQueueEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.GetQueueEnvironmentAsResult(new GetQueueEnvironmentRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    QueueEnvironmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetQueueEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueueEnvironmentRequest](src/AmazonDeadlineCloud/Requests/Environments/GetQueueEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueueEnvironmentResponse](src/AmazonDeadlineCloud/Models/GetQueueEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetQueueEnvironmentError](src/AmazonDeadlineCloud/Errors/GetQueueEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetQueueEnvironmentResponse, GetQueueEnvironmentError&gt;&gt; GetQueueEnvironmentAsResult(GetQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQueueEnvironmentsResponse&gt; ListQueueEnvironments(ListQueueEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists queue environments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.ListQueueEnvironments(new ListQueueEnvironmentsRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type ListQueueEnvironmentsResponse
}
catch (ApiException<ListQueueEnvironmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.ListQueueEnvironmentsAsResult(new ListQueueEnvironmentsRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListQueueEnvironmentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueueEnvironmentsRequest](src/AmazonDeadlineCloud/Requests/Environments/ListQueueEnvironmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQueueEnvironmentsResponse](src/AmazonDeadlineCloud/Models/ListQueueEnvironmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListQueueEnvironmentsError](src/AmazonDeadlineCloud/Errors/ListQueueEnvironmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListQueueEnvironmentsResponse, ListQueueEnvironmentsError&gt;&gt; ListQueueEnvironmentsAsResult(ListQueueEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateQueueEnvironment(UpdateQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the queue environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.UpdateQueueEnvironment(new UpdateQueueEnvironmentRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        QueueEnvironmentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateQueueEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.UpdateQueueEnvironmentAsResult(new UpdateQueueEnvironmentRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    QueueEnvironmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQueueEnvironmentRequest](src/AmazonDeadlineCloud/Requests/Environments/UpdateQueueEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateQueueEnvironmentError](src/AmazonDeadlineCloud/Errors/UpdateQueueEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateQueueEnvironmentError&gt;&gt; UpdateQueueEnvironmentAsResult(UpdateQueueEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Farms

> Source: [Farms](src/AmazonDeadlineCloud/Api/Farms.cs)

<details>
<summary><code>Task&lt;CreateFarmResponse&gt; CreateFarm(CreateFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a farm to allow space for queues and fleets. Farms are the space where the components of your renders gather and are pieced together in the cloud. Farms contain budgets and allow you to enforce permissions. Deadline Cloud farms are a useful container for large projects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Farms.CreateFarm(new CreateFarmRequest());
    // TODO: Handle 'response' of type CreateFarmResponse
}
catch (ApiException<CreateFarmError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Farms.CreateFarmAsResult(new CreateFarmRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFarmResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFarmRequest](src/AmazonDeadlineCloud/Requests/Farms/CreateFarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFarmResponse](src/AmazonDeadlineCloud/Models/CreateFarmResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateFarmError](src/AmazonDeadlineCloud/Errors/CreateFarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFarmResponse, CreateFarmError&gt;&gt; CreateFarmAsResult(CreateFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFarm(DeleteFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Farms.DeleteFarm(new DeleteFarmRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFarmError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Farms.DeleteFarmAsResult(new DeleteFarmRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFarmRequest](src/AmazonDeadlineCloud/Requests/Farms/DeleteFarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteFarmError](src/AmazonDeadlineCloud/Errors/DeleteFarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteFarmError&gt;&gt; DeleteFarmAsResult(DeleteFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFarmResponse&gt; GetFarm(GetFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Farms.GetFarm(new GetFarmRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type GetFarmResponse
}
catch (ApiException<GetFarmError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Farms.GetFarmAsResult(new GetFarmRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFarmResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFarmRequest](src/AmazonDeadlineCloud/Requests/Farms/GetFarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFarmResponse](src/AmazonDeadlineCloud/Models/GetFarmResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetFarmError](src/AmazonDeadlineCloud/Errors/GetFarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFarmResponse, GetFarmError&gt;&gt; GetFarmAsResult(GetFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFarmsResponse&gt; ListFarms(ListFarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists farms.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Farms.ListFarms(new ListFarmsRequest());
    // TODO: Handle 'response' of type ListFarmsResponse
}
catch (ApiException<ListFarmsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Farms.ListFarmsAsResult(new ListFarmsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFarmsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFarmsRequest](src/AmazonDeadlineCloud/Requests/Farms/ListFarmsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFarmsResponse](src/AmazonDeadlineCloud/Models/ListFarmsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListFarmsError](src/AmazonDeadlineCloud/Errors/ListFarmsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFarmsResponse, ListFarmsError&gt;&gt; ListFarmsAsResult(ListFarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateFarm(UpdateFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Farms.UpdateFarm(new UpdateFarmRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateFarmError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Farms.UpdateFarmAsResult(new UpdateFarmRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFarmRequest](src/AmazonDeadlineCloud/Requests/Farms/UpdateFarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateFarmError](src/AmazonDeadlineCloud/Errors/UpdateFarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateFarmError&gt;&gt; UpdateFarmAsResult(UpdateFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Fleets

> Source: [Fleets](src/AmazonDeadlineCloud/Api/Fleets.cs)

<details>
<summary><code>Task&lt;CreateFleetResponse&gt; CreateFleet(CreateFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a fleet. Fleets gather information relating to compute, or capacity, for renders within your farms. You can choose to manage your own capacity or opt to have fleets fully managed by Deadline Cloud.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fleets.CreateFleet(new CreateFleetRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type CreateFleetResponse
}
catch (ApiException<CreateFleetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fleets.CreateFleetAsResult(new CreateFleetRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFleetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFleetRequest](src/AmazonDeadlineCloud/Requests/Fleets/CreateFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFleetResponse](src/AmazonDeadlineCloud/Models/CreateFleetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateFleetError](src/AmazonDeadlineCloud/Errors/CreateFleetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFleetResponse, CreateFleetError&gt;&gt; CreateFleetAsResult(CreateFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFleet(DeleteFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fleets.DeleteFleet(new DeleteFleetRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFleetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fleets.DeleteFleetAsResult(new DeleteFleetRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFleetRequest](src/AmazonDeadlineCloud/Requests/Fleets/DeleteFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteFleetError](src/AmazonDeadlineCloud/Errors/DeleteFleetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteFleetError&gt;&gt; DeleteFleetAsResult(DeleteFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetFleetResponse&gt; GetFleet(GetFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fleets.GetFleet(new GetFleetRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type GetFleetResponse
}
catch (ApiException<GetFleetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fleets.GetFleetAsResult(new GetFleetRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetFleetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFleetRequest](src/AmazonDeadlineCloud/Requests/Fleets/GetFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetFleetResponse](src/AmazonDeadlineCloud/Models/GetFleetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetFleetError](src/AmazonDeadlineCloud/Errors/GetFleetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetFleetResponse, GetFleetError&gt;&gt; GetFleetAsResult(GetFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFleetsResponse&gt; ListFleets(ListFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists fleets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fleets.ListFleets(new ListFleetsRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type ListFleetsResponse
}
catch (ApiException<ListFleetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fleets.ListFleetsAsResult(new ListFleetsRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFleetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetsRequest](src/AmazonDeadlineCloud/Requests/Fleets/ListFleetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFleetsResponse](src/AmazonDeadlineCloud/Models/ListFleetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListFleetsError](src/AmazonDeadlineCloud/Errors/ListFleetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFleetsResponse, ListFleetsError&gt;&gt; ListFleetsAsResult(ListFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateFleet(UpdateFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a fleet. Workers that are running when you call UpdateFleet keep the instance type and capabilities that they launched with until they scale in. Deadline Cloud can schedule jobs that you submit after the update on these existing workers, so the new configuration might not take effect immediately. To make sure that all workers use the new configuration, set maxWorkerCount to 0, use the ListWorkers operation to confirm that the fleet has no workers, and then restore maxWorkerCount.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Fleets.UpdateFleet(new UpdateFleetRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateFleetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Fleets.UpdateFleetAsResult(new UpdateFleetRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFleetRequest](src/AmazonDeadlineCloud/Requests/Fleets/UpdateFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateFleetError](src/AmazonDeadlineCloud/Errors/UpdateFleetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateFleetError&gt;&gt; UpdateFleetAsResult(UpdateFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonDeadlineCloud/Api/Jobs.cs)

<details>
<summary><code>Task&lt;CreateJobResponse&gt; CreateJob(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a job. A job is a set of instructions that Deadline Cloud uses to schedule and run work on available workers. For more information, see Deadline Cloud jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CreateJob(new CreateJobRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type CreateJobResponse
}
catch (ApiException<CreateJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.CreateJobAsResult(new CreateJobRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobRequest](src/AmazonDeadlineCloud/Requests/Jobs/CreateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobResponse](src/AmazonDeadlineCloud/Models/CreateJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateJobError](src/AmazonDeadlineCloud/Errors/CreateJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateJobResponse, CreateJobError&gt;&gt; CreateJobAsResult(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobResponse&gt; GetJob(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a Deadline Cloud job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetJob(new GetJobRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type GetJobResponse
}
catch (ApiException<GetJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.GetJobAsResult(new GetJobRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobRequest](src/AmazonDeadlineCloud/Requests/Jobs/GetJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobResponse](src/AmazonDeadlineCloud/Models/GetJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetJobError](src/AmazonDeadlineCloud/Errors/GetJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetJobResponse, GetJobError&gt;&gt; GetJobAsResult(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobsResponse&gt; ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobs(new ListJobsRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type ListJobsResponse
}
catch (ApiException<ListJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.ListJobsAsResult(new ListJobsRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobsRequest](src/AmazonDeadlineCloud/Requests/Jobs/ListJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobsResponse](src/AmazonDeadlineCloud/Models/ListJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListJobsError](src/AmazonDeadlineCloud/Errors/ListJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobsResponse, ListJobsError&gt;&gt; ListJobsAsResult(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateJob(UpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a job. When you change the status of the job to ARCHIVED, the job can't be scheduled or archived. An archived jobs and its steps and tasks are deleted after 120 days. The job can't be recovered.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.UpdateJob(new UpdateJobRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.UpdateJobAsResult(new UpdateJobRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateJobRequest](src/AmazonDeadlineCloud/Requests/Jobs/UpdateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateJobError](src/AmazonDeadlineCloud/Errors/UpdateJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateJobError&gt;&gt; UpdateJobAsResult(UpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LicenseEndpoints

> Source: [LicenseEndpoints](src/AmazonDeadlineCloud/Api/LicenseEndpoints.cs)

<details>
<summary><code>Task&lt;CreateLicenseEndpointResponse&gt; CreateLicenseEndpoint(CreateLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a license endpoint to integrate your various licensed software used for rendering on Deadline Cloud.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LicenseEndpoints.CreateLicenseEndpoint(new CreateLicenseEndpointRequest());
    // TODO: Handle 'response' of type CreateLicenseEndpointResponse
}
catch (ApiException<CreateLicenseEndpointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LicenseEndpoints.CreateLicenseEndpointAsResult(new CreateLicenseEndpointRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLicenseEndpointResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLicenseEndpointRequest](src/AmazonDeadlineCloud/Requests/LicenseEndpoints/CreateLicenseEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLicenseEndpointResponse](src/AmazonDeadlineCloud/Models/CreateLicenseEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateLicenseEndpointError](src/AmazonDeadlineCloud/Errors/CreateLicenseEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLicenseEndpointResponse, CreateLicenseEndpointError&gt;&gt; CreateLicenseEndpointAsResult(CreateLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLicenseEndpoint(DeleteLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a license endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LicenseEndpoints.DeleteLicenseEndpoint(new DeleteLicenseEndpointRequest
    {
        LicenseEndpointId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLicenseEndpointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LicenseEndpoints.DeleteLicenseEndpointAsResult(new DeleteLicenseEndpointRequest
{
    LicenseEndpointId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLicenseEndpointRequest](src/AmazonDeadlineCloud/Requests/LicenseEndpoints/DeleteLicenseEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteLicenseEndpointError](src/AmazonDeadlineCloud/Errors/DeleteLicenseEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLicenseEndpointError&gt;&gt; DeleteLicenseEndpointAsResult(DeleteLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLicenseEndpointResponse&gt; GetLicenseEndpoint(GetLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a licence endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LicenseEndpoints.GetLicenseEndpoint(new GetLicenseEndpointRequest
    {
        LicenseEndpointId = "some example string",
    });
    // TODO: Handle 'response' of type GetLicenseEndpointResponse
}
catch (ApiException<GetLicenseEndpointError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LicenseEndpoints.GetLicenseEndpointAsResult(new GetLicenseEndpointRequest
{
    LicenseEndpointId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLicenseEndpointResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLicenseEndpointRequest](src/AmazonDeadlineCloud/Requests/LicenseEndpoints/GetLicenseEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLicenseEndpointResponse](src/AmazonDeadlineCloud/Models/GetLicenseEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetLicenseEndpointError](src/AmazonDeadlineCloud/Errors/GetLicenseEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLicenseEndpointResponse, GetLicenseEndpointError&gt;&gt; GetLicenseEndpointAsResult(GetLicenseEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLicenseEndpointsResponse&gt; ListLicenseEndpoints(ListLicenseEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists license endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.LicenseEndpoints.ListLicenseEndpoints(new ListLicenseEndpointsRequest());
    // TODO: Handle 'response' of type ListLicenseEndpointsResponse
}
catch (ApiException<ListLicenseEndpointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LicenseEndpoints.ListLicenseEndpointsAsResult(new ListLicenseEndpointsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLicenseEndpointsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLicenseEndpointsRequest](src/AmazonDeadlineCloud/Requests/LicenseEndpoints/ListLicenseEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLicenseEndpointsResponse](src/AmazonDeadlineCloud/Models/ListLicenseEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListLicenseEndpointsError](src/AmazonDeadlineCloud/Errors/ListLicenseEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLicenseEndpointsResponse, ListLicenseEndpointsError&gt;&gt; ListLicenseEndpointsAsResult(ListLicenseEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Limits

> Source: [Limits](src/AmazonDeadlineCloud/Api/Limits.cs)

<details>
<summary><code>Task&lt;CreateLimitResponse&gt; CreateLimit(CreateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a limit that manages the distribution of shared resources, such as floating licenses. A limit can throttle work assignments, help manage workloads, and track current usage. Before you use a limit, you must associate the limit with one or more queues. You must add the amountRequirementName to a step in a job template to declare the limit requirement.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Limits.CreateLimit(new CreateLimitRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type CreateLimitResponse
}
catch (ApiException<CreateLimitError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Limits.CreateLimitAsResult(new CreateLimitRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLimitResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLimitRequest](src/AmazonDeadlineCloud/Requests/Limits/CreateLimitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLimitResponse](src/AmazonDeadlineCloud/Models/CreateLimitResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateLimitError](src/AmazonDeadlineCloud/Errors/CreateLimitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLimitResponse, CreateLimitError&gt;&gt; CreateLimitAsResult(CreateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLimit(DeleteLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a limit from the specified farm. Before you delete a limit you must use the DeleteQueueLimitAssociation operation to remove the association with any queues.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Limits.DeleteLimit(new DeleteLimitRequest
    {
        FarmId = "some example string",
        LimitId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLimitError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Limits.DeleteLimitAsResult(new DeleteLimitRequest
{
    FarmId = "some example string",
    LimitId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLimitRequest](src/AmazonDeadlineCloud/Requests/Limits/DeleteLimitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteLimitError](src/AmazonDeadlineCloud/Errors/DeleteLimitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLimitError&gt;&gt; DeleteLimitAsResult(DeleteLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLimitResponse&gt; GetLimit(GetLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a specific limit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Limits.GetLimit(new GetLimitRequest
    {
        FarmId = "some example string",
        LimitId = "some example string",
    });
    // TODO: Handle 'response' of type GetLimitResponse
}
catch (ApiException<GetLimitError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Limits.GetLimitAsResult(new GetLimitRequest
{
    FarmId = "some example string",
    LimitId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLimitResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLimitRequest](src/AmazonDeadlineCloud/Requests/Limits/GetLimitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLimitResponse](src/AmazonDeadlineCloud/Models/GetLimitResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetLimitError](src/AmazonDeadlineCloud/Errors/GetLimitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLimitResponse, GetLimitError&gt;&gt; GetLimitAsResult(GetLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLimitsResponse&gt; ListLimits(ListLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of limits defined in the specified farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Limits.ListLimits(new ListLimitsRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type ListLimitsResponse
}
catch (ApiException<ListLimitsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Limits.ListLimitsAsResult(new ListLimitsRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLimitsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLimitsRequest](src/AmazonDeadlineCloud/Requests/Limits/ListLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLimitsResponse](src/AmazonDeadlineCloud/Models/ListLimitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListLimitsError](src/AmazonDeadlineCloud/Errors/ListLimitsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLimitsResponse, ListLimitsError&gt;&gt; ListLimitsAsResult(ListLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateLimit(UpdateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the properties of the specified limit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Limits.UpdateLimit(new UpdateLimitRequest
    {
        FarmId = "some example string",
        LimitId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateLimitError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Limits.UpdateLimitAsResult(new UpdateLimitRequest
{
    FarmId = "some example string",
    LimitId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLimitRequest](src/AmazonDeadlineCloud/Requests/Limits/UpdateLimitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateLimitError](src/AmazonDeadlineCloud/Errors/UpdateLimitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateLimitError&gt;&gt; UpdateLimitAsResult(UpdateLimitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Members

> Source: [Members](src/AmazonDeadlineCloud/Api/Members.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateMemberToFarm(AssociateMemberToFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a farm membership level to a member.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.AssociateMemberToFarm(new AssociateMemberToFarmRequest
    {
        FarmId = "some example string",
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateMemberToFarmError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.AssociateMemberToFarmAsResult(new AssociateMemberToFarmRequest
{
    FarmId = "some example string",
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateMemberToFarmRequest](src/AmazonDeadlineCloud/Requests/Members/AssociateMemberToFarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssociateMemberToFarmError](src/AmazonDeadlineCloud/Errors/AssociateMemberToFarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AssociateMemberToFarmError&gt;&gt; AssociateMemberToFarmAsResult(AssociateMemberToFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateMemberToFleet(AssociateMemberToFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a fleet membership level to a member.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.AssociateMemberToFleet(new AssociateMemberToFleetRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateMemberToFleetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.AssociateMemberToFleetAsResult(new AssociateMemberToFleetRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateMemberToFleetRequest](src/AmazonDeadlineCloud/Requests/Members/AssociateMemberToFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssociateMemberToFleetError](src/AmazonDeadlineCloud/Errors/AssociateMemberToFleetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AssociateMemberToFleetError&gt;&gt; AssociateMemberToFleetAsResult(AssociateMemberToFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateMemberToJob(AssociateMemberToJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a job membership level to a member

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.AssociateMemberToJob(new AssociateMemberToJobRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateMemberToJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.AssociateMemberToJobAsResult(new AssociateMemberToJobRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateMemberToJobRequest](src/AmazonDeadlineCloud/Requests/Members/AssociateMemberToJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssociateMemberToJobError](src/AmazonDeadlineCloud/Errors/AssociateMemberToJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AssociateMemberToJobError&gt;&gt; AssociateMemberToJobAsResult(AssociateMemberToJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateMemberToQueue(AssociateMemberToQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a queue membership level to a member

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.AssociateMemberToQueue(new AssociateMemberToQueueRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateMemberToQueueError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.AssociateMemberToQueueAsResult(new AssociateMemberToQueueRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateMemberToQueueRequest](src/AmazonDeadlineCloud/Requests/Members/AssociateMemberToQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssociateMemberToQueueError](src/AmazonDeadlineCloud/Errors/AssociateMemberToQueueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AssociateMemberToQueueError&gt;&gt; AssociateMemberToQueueAsResult(AssociateMemberToQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateMemberFromFarm(DisassociateMemberFromFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a member from a farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.DisassociateMemberFromFarm(new DisassociateMemberFromFarmRequest
    {
        FarmId = "some example string",
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateMemberFromFarmError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.DisassociateMemberFromFarmAsResult(new DisassociateMemberFromFarmRequest
{
    FarmId = "some example string",
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMemberFromFarmRequest](src/AmazonDeadlineCloud/Requests/Members/DisassociateMemberFromFarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DisassociateMemberFromFarmError](src/AmazonDeadlineCloud/Errors/DisassociateMemberFromFarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateMemberFromFarmError&gt;&gt; DisassociateMemberFromFarmAsResult(DisassociateMemberFromFarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateMemberFromFleet(DisassociateMemberFromFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a member from a fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.DisassociateMemberFromFleet(new DisassociateMemberFromFleetRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateMemberFromFleetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.DisassociateMemberFromFleetAsResult(new DisassociateMemberFromFleetRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMemberFromFleetRequest](src/AmazonDeadlineCloud/Requests/Members/DisassociateMemberFromFleetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DisassociateMemberFromFleetError](src/AmazonDeadlineCloud/Errors/DisassociateMemberFromFleetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateMemberFromFleetError&gt;&gt; DisassociateMemberFromFleetAsResult(DisassociateMemberFromFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateMemberFromJob(DisassociateMemberFromJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a member from a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.DisassociateMemberFromJob(new DisassociateMemberFromJobRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateMemberFromJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.DisassociateMemberFromJobAsResult(new DisassociateMemberFromJobRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMemberFromJobRequest](src/AmazonDeadlineCloud/Requests/Members/DisassociateMemberFromJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DisassociateMemberFromJobError](src/AmazonDeadlineCloud/Errors/DisassociateMemberFromJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateMemberFromJobError&gt;&gt; DisassociateMemberFromJobAsResult(DisassociateMemberFromJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateMemberFromQueue(DisassociateMemberFromQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a member from a queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.DisassociateMemberFromQueue(new DisassociateMemberFromQueueRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateMemberFromQueueError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.DisassociateMemberFromQueueAsResult(new DisassociateMemberFromQueueRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateMemberFromQueueRequest](src/AmazonDeadlineCloud/Requests/Members/DisassociateMemberFromQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DisassociateMemberFromQueueError](src/AmazonDeadlineCloud/Errors/DisassociateMemberFromQueueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateMemberFromQueueError&gt;&gt; DisassociateMemberFromQueueAsResult(DisassociateMemberFromQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFarmMembersResponse&gt; ListFarmMembers(ListFarmMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the members of a farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.ListFarmMembers(new ListFarmMembersRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type ListFarmMembersResponse
}
catch (ApiException<ListFarmMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.ListFarmMembersAsResult(new ListFarmMembersRequest
{
    FarmId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFarmMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFarmMembersRequest](src/AmazonDeadlineCloud/Requests/Members/ListFarmMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFarmMembersResponse](src/AmazonDeadlineCloud/Models/ListFarmMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListFarmMembersError](src/AmazonDeadlineCloud/Errors/ListFarmMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFarmMembersResponse, ListFarmMembersError&gt;&gt; ListFarmMembersAsResult(ListFarmMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFleetMembersResponse&gt; ListFleetMembers(ListFleetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists fleet members.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.ListFleetMembers(new ListFleetMembersRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type ListFleetMembersResponse
}
catch (ApiException<ListFleetMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.ListFleetMembersAsResult(new ListFleetMembersRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFleetMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFleetMembersRequest](src/AmazonDeadlineCloud/Requests/Members/ListFleetMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFleetMembersResponse](src/AmazonDeadlineCloud/Models/ListFleetMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListFleetMembersError](src/AmazonDeadlineCloud/Errors/ListFleetMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFleetMembersResponse, ListFleetMembersError&gt;&gt; ListFleetMembersAsResult(ListFleetMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobMembersResponse&gt; ListJobMembers(ListJobMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists members on a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.ListJobMembers(new ListJobMembersRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListJobMembersResponse
}
catch (ApiException<ListJobMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.ListJobMembersAsResult(new ListJobMembersRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobMembersRequest](src/AmazonDeadlineCloud/Requests/Members/ListJobMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobMembersResponse](src/AmazonDeadlineCloud/Models/ListJobMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListJobMembersError](src/AmazonDeadlineCloud/Errors/ListJobMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobMembersResponse, ListJobMembersError&gt;&gt; ListJobMembersAsResult(ListJobMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQueueMembersResponse&gt; ListQueueMembers(ListQueueMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the members in a queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Members.ListQueueMembers(new ListQueueMembersRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type ListQueueMembersResponse
}
catch (ApiException<ListQueueMembersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Members.ListQueueMembersAsResult(new ListQueueMembersRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListQueueMembersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueueMembersRequest](src/AmazonDeadlineCloud/Requests/Members/ListQueueMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQueueMembersResponse](src/AmazonDeadlineCloud/Models/ListQueueMembersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListQueueMembersError](src/AmazonDeadlineCloud/Errors/ListQueueMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListQueueMembersResponse, ListQueueMembersError&gt;&gt; ListQueueMembersAsResult(ListQueueMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MeteredProducts

> Source: [MeteredProducts](src/AmazonDeadlineCloud/Api/MeteredProducts.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMeteredProduct(DeleteMeteredProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a metered product.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MeteredProducts.DeleteMeteredProduct(new DeleteMeteredProductRequest
    {
        LicenseEndpointId = "some example string",
        ProductId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMeteredProductError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MeteredProducts.DeleteMeteredProductAsResult(new DeleteMeteredProductRequest
{
    LicenseEndpointId = "some example string",
    ProductId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMeteredProductRequest](src/AmazonDeadlineCloud/Requests/MeteredProducts/DeleteMeteredProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteMeteredProductError](src/AmazonDeadlineCloud/Errors/DeleteMeteredProductError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteMeteredProductError&gt;&gt; DeleteMeteredProductAsResult(DeleteMeteredProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAvailableMeteredProductsResponse&gt; ListAvailableMeteredProducts(ListAvailableMeteredProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of the available metered products.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MeteredProducts.ListAvailableMeteredProducts(new ListAvailableMeteredProductsRequest());
    // TODO: Handle 'response' of type ListAvailableMeteredProductsResponse
}
catch (ApiException<ListAvailableMeteredProductsError> ex)
{
    if (ex.Error.TryGetThrottlingException(out var error))
    {
        // TODO: Handle 'error' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MeteredProducts.ListAvailableMeteredProductsAsResult(
    new ListAvailableMeteredProductsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAvailableMeteredProductsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetThrottlingException(out var payload))
    {
        // TODO: Handle 'payload' of type ThrottlingException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAvailableMeteredProductsRequest](src/AmazonDeadlineCloud/Requests/MeteredProducts/ListAvailableMeteredProductsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAvailableMeteredProductsResponse](src/AmazonDeadlineCloud/Models/ListAvailableMeteredProductsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListAvailableMeteredProductsError](src/AmazonDeadlineCloud/Errors/ListAvailableMeteredProductsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAvailableMeteredProductsResponse, ListAvailableMeteredProductsError&gt;&gt; ListAvailableMeteredProductsAsResult(ListAvailableMeteredProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMeteredProductsResponse&gt; ListMeteredProducts(ListMeteredProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists metered products.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MeteredProducts.ListMeteredProducts(new ListMeteredProductsRequest
    {
        LicenseEndpointId = "some example string",
    });
    // TODO: Handle 'response' of type ListMeteredProductsResponse
}
catch (ApiException<ListMeteredProductsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MeteredProducts.ListMeteredProductsAsResult(new ListMeteredProductsRequest
{
    LicenseEndpointId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMeteredProductsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMeteredProductsRequest](src/AmazonDeadlineCloud/Requests/MeteredProducts/ListMeteredProductsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMeteredProductsResponse](src/AmazonDeadlineCloud/Models/ListMeteredProductsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListMeteredProductsError](src/AmazonDeadlineCloud/Errors/ListMeteredProductsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMeteredProductsResponse, ListMeteredProductsError&gt;&gt; ListMeteredProductsAsResult(ListMeteredProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutMeteredProduct(PutMeteredProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a metered product.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MeteredProducts.PutMeteredProduct(new PutMeteredProductRequest
    {
        LicenseEndpointId = "some example string",
        ProductId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutMeteredProductError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MeteredProducts.PutMeteredProductAsResult(new PutMeteredProductRequest
{
    LicenseEndpointId = "some example string",
    ProductId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMeteredProductRequest](src/AmazonDeadlineCloud/Requests/MeteredProducts/PutMeteredProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[PutMeteredProductError](src/AmazonDeadlineCloud/Errors/PutMeteredProductError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, PutMeteredProductError&gt;&gt; PutMeteredProductAsResult(PutMeteredProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Monitors

> Source: [Monitors](src/AmazonDeadlineCloud/Api/Monitors.cs)

<details>
<summary><code>Task&lt;CreateMonitorResponse&gt; CreateMonitor(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon Web Services Deadline Cloud monitor that you can use to view your farms, queues, and fleets. After you submit a job, you can track the progress of the tasks and steps that make up the job, and then download the job's results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.CreateMonitor(new CreateMonitorRequest());
    // TODO: Handle 'response' of type CreateMonitorResponse
}
catch (ApiException<CreateMonitorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.CreateMonitorAsResult(new CreateMonitorRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMonitorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMonitorRequest](src/AmazonDeadlineCloud/Requests/Monitors/CreateMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMonitorResponse](src/AmazonDeadlineCloud/Models/CreateMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateMonitorError](src/AmazonDeadlineCloud/Errors/CreateMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMonitorResponse, CreateMonitorError&gt;&gt; CreateMonitorAsResult(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMonitor(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a Deadline Cloud monitor. After you delete a monitor, you can create a new one and attach farms to the monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.DeleteMonitor(new DeleteMonitorRequest { MonitorId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMonitorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.DeleteMonitorAsResult(new DeleteMonitorRequest
{
    MonitorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMonitorRequest](src/AmazonDeadlineCloud/Requests/Monitors/DeleteMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteMonitorError](src/AmazonDeadlineCloud/Errors/DeleteMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteMonitorError&gt;&gt; DeleteMonitorAsResult(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMonitorResponse&gt; GetMonitor(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the specified monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.GetMonitor(new GetMonitorRequest { MonitorId = "some example string" });
    // TODO: Handle 'response' of type GetMonitorResponse
}
catch (ApiException<GetMonitorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.GetMonitorAsResult(new GetMonitorRequest { MonitorId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMonitorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMonitorRequest](src/AmazonDeadlineCloud/Requests/Monitors/GetMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMonitorResponse](src/AmazonDeadlineCloud/Models/GetMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetMonitorError](src/AmazonDeadlineCloud/Errors/GetMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMonitorResponse, GetMonitorError&gt;&gt; GetMonitorAsResult(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMonitorsResponse&gt; ListMonitors(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of your monitors in Deadline Cloud.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.ListMonitors(new ListMonitorsRequest());
    // TODO: Handle 'response' of type ListMonitorsResponse
}
catch (ApiException<ListMonitorsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.ListMonitorsAsResult(new ListMonitorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMonitorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMonitorsRequest](src/AmazonDeadlineCloud/Requests/Monitors/ListMonitorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMonitorsResponse](src/AmazonDeadlineCloud/Models/ListMonitorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListMonitorsError](src/AmazonDeadlineCloud/Errors/ListMonitorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMonitorsResponse, ListMonitorsError&gt;&gt; ListMonitorsAsResult(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateMonitor(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the settings for a Deadline Cloud monitor. You can modify one or all of the settings when you call UpdateMonitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.UpdateMonitor(new UpdateMonitorRequest { MonitorId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateMonitorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.UpdateMonitorAsResult(new UpdateMonitorRequest
{
    MonitorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMonitorRequest](src/AmazonDeadlineCloud/Requests/Monitors/UpdateMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateMonitorError](src/AmazonDeadlineCloud/Errors/UpdateMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateMonitorError&gt;&gt; UpdateMonitorAsResult(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDeadlineCloud/Api/Operations.cs)

<details>
<summary><code>Task&lt;AssumeFleetRoleForReadResponse&gt; AssumeFleetRoleForRead(AssumeFleetRoleForReadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get Amazon Web Services credentials from the fleet role. The IAM permissions of the credentials are scoped down to have read-only access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssumeFleetRoleForRead(new AssumeFleetRoleForReadRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type AssumeFleetRoleForReadResponse
}
catch (ApiException<AssumeFleetRoleForReadError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeFleetRoleForReadAsResult(new AssumeFleetRoleForReadRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssumeFleetRoleForReadResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeFleetRoleForReadRequest](src/AmazonDeadlineCloud/Requests/Operations/AssumeFleetRoleForReadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssumeFleetRoleForReadResponse](src/AmazonDeadlineCloud/Models/AssumeFleetRoleForReadResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssumeFleetRoleForReadError](src/AmazonDeadlineCloud/Errors/AssumeFleetRoleForReadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssumeFleetRoleForReadResponse, AssumeFleetRoleForReadError&gt;&gt; AssumeFleetRoleForReadAsResult(AssumeFleetRoleForReadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssumeFleetRoleForWorkerResponse&gt; AssumeFleetRoleForWorker(AssumeFleetRoleForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get credentials from the fleet role for a worker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssumeFleetRoleForWorker(new AssumeFleetRoleForWorkerRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        WorkerId = "some example string",
    });
    // TODO: Handle 'response' of type AssumeFleetRoleForWorkerResponse
}
catch (ApiException<AssumeFleetRoleForWorkerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeFleetRoleForWorkerAsResult(new AssumeFleetRoleForWorkerRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    WorkerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssumeFleetRoleForWorkerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeFleetRoleForWorkerRequest](src/AmazonDeadlineCloud/Requests/Operations/AssumeFleetRoleForWorkerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssumeFleetRoleForWorkerResponse](src/AmazonDeadlineCloud/Models/AssumeFleetRoleForWorkerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssumeFleetRoleForWorkerError](src/AmazonDeadlineCloud/Errors/AssumeFleetRoleForWorkerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssumeFleetRoleForWorkerResponse, AssumeFleetRoleForWorkerError&gt;&gt; AssumeFleetRoleForWorkerAsResult(AssumeFleetRoleForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssumeQueueRoleForReadResponse&gt; AssumeQueueRoleForRead(AssumeQueueRoleForReadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets Amazon Web Services credentials from the queue role. The IAM permissions of the credentials are scoped down to have read-only access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssumeQueueRoleForRead(new AssumeQueueRoleForReadRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type AssumeQueueRoleForReadResponse
}
catch (ApiException<AssumeQueueRoleForReadError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeQueueRoleForReadAsResult(new AssumeQueueRoleForReadRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssumeQueueRoleForReadResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeQueueRoleForReadRequest](src/AmazonDeadlineCloud/Requests/Operations/AssumeQueueRoleForReadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssumeQueueRoleForReadResponse](src/AmazonDeadlineCloud/Models/AssumeQueueRoleForReadResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssumeQueueRoleForReadError](src/AmazonDeadlineCloud/Errors/AssumeQueueRoleForReadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssumeQueueRoleForReadResponse, AssumeQueueRoleForReadError&gt;&gt; AssumeQueueRoleForReadAsResult(AssumeQueueRoleForReadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssumeQueueRoleForUserResponse&gt; AssumeQueueRoleForUser(AssumeQueueRoleForUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a user to assume a role for a queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssumeQueueRoleForUser(new AssumeQueueRoleForUserRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type AssumeQueueRoleForUserResponse
}
catch (ApiException<AssumeQueueRoleForUserError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeQueueRoleForUserAsResult(new AssumeQueueRoleForUserRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssumeQueueRoleForUserResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeQueueRoleForUserRequest](src/AmazonDeadlineCloud/Requests/Operations/AssumeQueueRoleForUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssumeQueueRoleForUserResponse](src/AmazonDeadlineCloud/Models/AssumeQueueRoleForUserResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssumeQueueRoleForUserError](src/AmazonDeadlineCloud/Errors/AssumeQueueRoleForUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssumeQueueRoleForUserResponse, AssumeQueueRoleForUserError&gt;&gt; AssumeQueueRoleForUserAsResult(AssumeQueueRoleForUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssumeQueueRoleForWorkerResponse&gt; AssumeQueueRoleForWorker(AssumeQueueRoleForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows a worker to assume a queue role.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssumeQueueRoleForWorker(new AssumeQueueRoleForWorkerRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        WorkerId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type AssumeQueueRoleForWorkerResponse
}
catch (ApiException<AssumeQueueRoleForWorkerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssumeQueueRoleForWorkerAsResult(new AssumeQueueRoleForWorkerRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    WorkerId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AssumeQueueRoleForWorkerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssumeQueueRoleForWorkerRequest](src/AmazonDeadlineCloud/Requests/Operations/AssumeQueueRoleForWorkerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssumeQueueRoleForWorkerResponse](src/AmazonDeadlineCloud/Models/AssumeQueueRoleForWorkerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[AssumeQueueRoleForWorkerError](src/AmazonDeadlineCloud/Errors/AssumeQueueRoleForWorkerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AssumeQueueRoleForWorkerResponse, AssumeQueueRoleForWorkerError&gt;&gt; AssumeQueueRoleForWorkerAsResult(AssumeQueueRoleForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetJobResponse&gt; BatchGetJob(BatchGetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple jobs in a single request. This is a batch version of the GetJob API. The result of getting each job is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetJob(new BatchGetJobRequest
    {
        Body = new BatchGetJob20231012Request
        {
            Identifiers = [
                new BatchGetJobIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                },
                new BatchGetJobIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-234567890abcdef1234567890abcdef1",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchGetJobResponse
}
catch (ApiException<BatchGetJobApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGetJobAsResult(new BatchGetJobRequest
{
    Body = new BatchGetJob20231012Request
    {
        Identifiers = [
            new BatchGetJobIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
            },
            new BatchGetJobIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-234567890abcdef1234567890abcdef1",
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetJobRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchGetJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetJobResponse](src/AmazonDeadlineCloud/Models/BatchGetJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchGetJobApiError](src/AmazonDeadlineCloud/Errors/BatchGetJobApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetJobResponse, BatchGetJobApiError&gt;&gt; BatchGetJobAsResult(BatchGetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetJobEntityResponse&gt; BatchGetJobEntity(BatchGetJobEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get batched job details for a worker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetJobEntity(new BatchGetJobEntityRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        WorkerId = "some example string",
    });
    // TODO: Handle 'response' of type BatchGetJobEntityResponse
}
catch (ApiException<BatchGetJobEntityError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGetJobEntityAsResult(new BatchGetJobEntityRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    WorkerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetJobEntityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetJobEntityRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchGetJobEntityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetJobEntityResponse](src/AmazonDeadlineCloud/Models/BatchGetJobEntityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchGetJobEntityError](src/AmazonDeadlineCloud/Errors/BatchGetJobEntityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetJobEntityResponse, BatchGetJobEntityError&gt;&gt; BatchGetJobEntityAsResult(BatchGetJobEntityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetSessionResponse&gt; BatchGetSession(BatchGetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple sessions in a single request. This is a batch version of the GetSession API. The result of getting each session is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetSession(new BatchGetSessionRequest
    {
        Body = new BatchGetSession20231012Request
        {
            Identifiers = [
                new BatchGetSessionIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    SessionId = "session-1234567890abcdef1234567890abcdef",
                },
                new BatchGetSessionIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    SessionId = "session-234567890abcdef1234567890abcdef1",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchGetSessionResponse
}
catch (ApiException<BatchGetSessionApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGetSessionAsResult(new BatchGetSessionRequest
{
    Body = new BatchGetSession20231012Request
    {
        Identifiers = [
            new BatchGetSessionIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                SessionId = "session-1234567890abcdef1234567890abcdef",
            },
            new BatchGetSessionIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                SessionId = "session-234567890abcdef1234567890abcdef1",
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetSessionRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchGetSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetSessionResponse](src/AmazonDeadlineCloud/Models/BatchGetSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchGetSessionApiError](src/AmazonDeadlineCloud/Errors/BatchGetSessionApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetSessionResponse, BatchGetSessionApiError&gt;&gt; BatchGetSessionAsResult(BatchGetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetSessionActionResponse&gt; BatchGetSessionAction(BatchGetSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple session actions in a single request. This is a batch version of the GetSessionAction API. The result of getting each session action is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetSessionAction(new BatchGetSessionActionRequest
    {
        Body = new BatchGetSessionAction20231012Request
        {
            Identifiers = [
                new BatchGetSessionActionIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    SessionActionId = "sessionaction-1234567890abcdef1234567890abcdef-0",
                },
                new BatchGetSessionActionIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    SessionActionId = "sessionaction-1234567890abcdef1234567890abcdef-1",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchGetSessionActionResponse
}
catch (ApiException<BatchGetSessionActionApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGetSessionActionAsResult(new BatchGetSessionActionRequest
{
    Body = new BatchGetSessionAction20231012Request
    {
        Identifiers = [
            new BatchGetSessionActionIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                SessionActionId = "sessionaction-1234567890abcdef1234567890abcdef-0",
            },
            new BatchGetSessionActionIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                SessionActionId = "sessionaction-1234567890abcdef1234567890abcdef-1",
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetSessionActionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetSessionActionRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchGetSessionActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetSessionActionResponse](src/AmazonDeadlineCloud/Models/BatchGetSessionActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchGetSessionActionApiError](src/AmazonDeadlineCloud/Errors/BatchGetSessionActionApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetSessionActionResponse, BatchGetSessionActionApiError&gt;&gt; BatchGetSessionActionAsResult(BatchGetSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetStepResponse&gt; BatchGetStep(BatchGetStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple steps in a single request. This is a batch version of the GetStep API. The result of getting each step is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetStep(new BatchGetStepRequest
    {
        Body = new BatchGetStep20231012Request
        {
            Identifiers = [
                new BatchGetStepIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    StepId = "step-1234567890abcdef1234567890abcdef",
                },
                new BatchGetStepIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    StepId = "step-234567890abcdef1234567890abcdef1",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchGetStepResponse
}
catch (ApiException<BatchGetStepApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGetStepAsResult(new BatchGetStepRequest
{
    Body = new BatchGetStep20231012Request
    {
        Identifiers = [
            new BatchGetStepIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                StepId = "step-1234567890abcdef1234567890abcdef",
            },
            new BatchGetStepIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                StepId = "step-234567890abcdef1234567890abcdef1",
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetStepResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetStepRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchGetStepRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetStepResponse](src/AmazonDeadlineCloud/Models/BatchGetStepResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchGetStepApiError](src/AmazonDeadlineCloud/Errors/BatchGetStepApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetStepResponse, BatchGetStepApiError&gt;&gt; BatchGetStepAsResult(BatchGetStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetTaskResponse&gt; BatchGetTask(BatchGetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple tasks in a single request. This is a batch version of the GetTask API. The result of getting each task is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetTask(new BatchGetTaskRequest
    {
        Body = new BatchGetTask20231012Request
        {
            Identifiers = [
                new BatchGetTaskIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    StepId = "step-1234567890abcdef1234567890abcdef",
                    TaskId = "task-1234567890abcdef1234567890abcdef-0",
                },
                new BatchGetTaskIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    StepId = "step-1234567890abcdef1234567890abcdef",
                    TaskId = "task-1234567890abcdef1234567890abcdef-1",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchGetTaskResponse
}
catch (ApiException<BatchGetTaskApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGetTaskAsResult(new BatchGetTaskRequest
{
    Body = new BatchGetTask20231012Request
    {
        Identifiers = [
            new BatchGetTaskIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                StepId = "step-1234567890abcdef1234567890abcdef",
                TaskId = "task-1234567890abcdef1234567890abcdef-0",
            },
            new BatchGetTaskIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                StepId = "step-1234567890abcdef1234567890abcdef",
                TaskId = "task-1234567890abcdef1234567890abcdef-1",
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetTaskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetTaskRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchGetTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetTaskResponse](src/AmazonDeadlineCloud/Models/BatchGetTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchGetTaskApiError](src/AmazonDeadlineCloud/Errors/BatchGetTaskApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetTaskResponse, BatchGetTaskApiError&gt;&gt; BatchGetTaskAsResult(BatchGetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetWorkerResponse&gt; BatchGetWorker(BatchGetWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves multiple workers in a single request. This is a batch version of the GetWorker API. The result of getting each worker is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetWorker(new BatchGetWorkerRequest
    {
        Body = new BatchGetWorker20231012Request
        {
            Identifiers = [
                new BatchGetWorkerIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    FleetId = "fleet-1234567890abcdef1234567890abcdef",
                    WorkerId = "worker-1234567890abcdef1234567890abcdef",
                },
                new BatchGetWorkerIdentifier
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    FleetId = "fleet-1234567890abcdef1234567890abcdef",
                    WorkerId = "worker-234567890abcdef1234567890abcdef1",
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchGetWorkerResponse
}
catch (ApiException<BatchGetWorkerApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGetWorkerAsResult(new BatchGetWorkerRequest
{
    Body = new BatchGetWorker20231012Request
    {
        Identifiers = [
            new BatchGetWorkerIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                FleetId = "fleet-1234567890abcdef1234567890abcdef",
                WorkerId = "worker-1234567890abcdef1234567890abcdef",
            },
            new BatchGetWorkerIdentifier
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                FleetId = "fleet-1234567890abcdef1234567890abcdef",
                WorkerId = "worker-234567890abcdef1234567890abcdef1",
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetWorkerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetWorkerRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchGetWorkerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetWorkerResponse](src/AmazonDeadlineCloud/Models/BatchGetWorkerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchGetWorkerApiError](src/AmazonDeadlineCloud/Errors/BatchGetWorkerApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetWorkerResponse, BatchGetWorkerApiError&gt;&gt; BatchGetWorkerAsResult(BatchGetWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchUpdateJobResponse&gt; BatchUpdateJob(BatchUpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates multiple jobs in a single request. This is a batch version of the UpdateJob API. The result of updating each job is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200. When you change the status of a job to ARCHIVED, the job can't be scheduled or archived. An archived job and its steps and tasks are deleted after 120 days. The job can't be recovered.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchUpdateJob(new BatchUpdateJobRequest
    {
        Body = new BatchUpdateJob20231012Request
        {
            Jobs = [
                new BatchUpdateJobItem
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    TargetTaskRunStatus = TargetTaskRunStatusBatchUpdateJobItem.Failed,
                },
                new BatchUpdateJobItem
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-234567890abcdef1234567890abcdef1",
                    TargetTaskRunStatus = TargetTaskRunStatusBatchUpdateJobItem.Failed,
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchUpdateJobResponse
}
catch (ApiException<BatchUpdateJobApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchUpdateJobAsResult(new BatchUpdateJobRequest
{
    Body = new BatchUpdateJob20231012Request
    {
        Jobs = [
            new BatchUpdateJobItem
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                TargetTaskRunStatus = TargetTaskRunStatusBatchUpdateJobItem.Failed,
            },
            new BatchUpdateJobItem
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-234567890abcdef1234567890abcdef1",
                TargetTaskRunStatus = TargetTaskRunStatusBatchUpdateJobItem.Failed,
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchUpdateJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchUpdateJobRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchUpdateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchUpdateJobResponse](src/AmazonDeadlineCloud/Models/BatchUpdateJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchUpdateJobApiError](src/AmazonDeadlineCloud/Errors/BatchUpdateJobApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchUpdateJobResponse, BatchUpdateJobApiError&gt;&gt; BatchUpdateJobAsResult(BatchUpdateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchUpdateTaskResponse&gt; BatchUpdateTask(BatchUpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates multiple tasks in a single request. This is a batch version of the UpdateTask API. The result of updating each task is reported individually in the response. Because the batch request can result in a combination of successful and unsuccessful actions, you should check for batch errors even when the call returns an HTTP status code of 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchUpdateTask(new BatchUpdateTaskRequest
    {
        Body = new BatchUpdateTask20231012Request
        {
            Tasks = [
                new BatchUpdateTaskItem
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    StepId = "step-1234567890abcdef1234567890abcdef",
                    TaskId = "task-1234567890abcdef1234567890abcdef-0",
                    TargetRunStatus = TargetRunStatus.Failed,
                },
                new BatchUpdateTaskItem
                {
                    FarmId = "farm-1234567890abcdef1234567890abcdef",
                    QueueId = "queue-1234567890abcdef1234567890abcdef",
                    JobId = "job-1234567890abcdef1234567890abcdef",
                    StepId = "step-1234567890abcdef1234567890abcdef",
                    TaskId = "task-1234567890abcdef1234567890abcdef-1",
                    TargetRunStatus = TargetRunStatus.Failed,
                },
            ],
        },
    });
    // TODO: Handle 'response' of type BatchUpdateTaskResponse
}
catch (ApiException<BatchUpdateTaskApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchUpdateTaskAsResult(new BatchUpdateTaskRequest
{
    Body = new BatchUpdateTask20231012Request
    {
        Tasks = [
            new BatchUpdateTaskItem
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                StepId = "step-1234567890abcdef1234567890abcdef",
                TaskId = "task-1234567890abcdef1234567890abcdef-0",
                TargetRunStatus = TargetRunStatus.Failed,
            },
            new BatchUpdateTaskItem
            {
                FarmId = "farm-1234567890abcdef1234567890abcdef",
                QueueId = "queue-1234567890abcdef1234567890abcdef",
                JobId = "job-1234567890abcdef1234567890abcdef",
                StepId = "step-1234567890abcdef1234567890abcdef",
                TaskId = "task-1234567890abcdef1234567890abcdef-1",
                TargetRunStatus = TargetRunStatus.Failed,
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchUpdateTaskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchUpdateTaskRequest](src/AmazonDeadlineCloud/Requests/Operations/BatchUpdateTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchUpdateTaskResponse](src/AmazonDeadlineCloud/Models/BatchUpdateTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[BatchUpdateTaskApiError](src/AmazonDeadlineCloud/Errors/BatchUpdateTaskApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchUpdateTaskResponse, BatchUpdateTaskApiError&gt;&gt; BatchUpdateTaskAsResult(BatchUpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CopyJobTemplateResponse&gt; CopyJobTemplate(CopyJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Copies a job template to an Amazon S3 bucket.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CopyJobTemplate(new CopyJobTemplateRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type CopyJobTemplateResponse
}
catch (ApiException<CopyJobTemplateError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopyJobTemplateAsResult(new CopyJobTemplateRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CopyJobTemplateResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyJobTemplateRequest](src/AmazonDeadlineCloud/Requests/Operations/CopyJobTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CopyJobTemplateResponse](src/AmazonDeadlineCloud/Models/CopyJobTemplateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CopyJobTemplateError](src/AmazonDeadlineCloud/Errors/CopyJobTemplateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CopyJobTemplateResponse, CopyJobTemplateError&gt;&gt; CopyJobTemplateAsResult(CopyJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMonitorSettingsResponse&gt; GetMonitorSettings(GetMonitorSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the settings for a Deadline Cloud monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetMonitorSettings(new GetMonitorSettingsRequest
    {
        MonitorId = "some example string",
    });
    // TODO: Handle 'response' of type GetMonitorSettingsResponse
}
catch (ApiException<GetMonitorSettingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetMonitorSettingsAsResult(new GetMonitorSettingsRequest
{
    MonitorId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMonitorSettingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMonitorSettingsRequest](src/AmazonDeadlineCloud/Requests/Operations/GetMonitorSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMonitorSettingsResponse](src/AmazonDeadlineCloud/Models/GetMonitorSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetMonitorSettingsError](src/AmazonDeadlineCloud/Errors/GetMonitorSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMonitorSettingsResponse, GetMonitorSettingsError&gt;&gt; GetMonitorSettingsAsResult(GetMonitorSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSessionActionResponse&gt; GetSessionAction(GetSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a session action for the job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSessionAction(new GetSessionActionRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        SessionActionId = "some example string",
    });
    // TODO: Handle 'response' of type GetSessionActionResponse
}
catch (ApiException<GetSessionActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSessionActionAsResult(new GetSessionActionRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    SessionActionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSessionActionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionActionRequest](src/AmazonDeadlineCloud/Requests/Operations/GetSessionActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSessionActionResponse](src/AmazonDeadlineCloud/Models/GetSessionActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetSessionActionError](src/AmazonDeadlineCloud/Errors/GetSessionActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSessionActionResponse, GetSessionActionError&gt;&gt; GetSessionActionAsResult(GetSessionActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSessionsStatisticsAggregationResponse&gt; GetSessionsStatisticsAggregation(GetSessionsStatisticsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a set of statistics for queues or farms. Before you can call the GetSessionStatisticsAggregation operation, you must first call the StartSessionsStatisticsAggregation operation. Statistics are available for 1 hour after you call the StartSessionsStatisticsAggregation operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSessionsStatisticsAggregation(new GetSessionsStatisticsAggregationRequest
    {
        FarmId = "some example string",
        AggregationId = "some example string",
    });
    // TODO: Handle 'response' of type GetSessionsStatisticsAggregationResponse
}
catch (ApiException<GetSessionsStatisticsAggregationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSessionsStatisticsAggregationAsResult(
    new GetSessionsStatisticsAggregationRequest
    {
        FarmId = "some example string",
        AggregationId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSessionsStatisticsAggregationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionsStatisticsAggregationRequest](src/AmazonDeadlineCloud/Requests/Operations/GetSessionsStatisticsAggregationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSessionsStatisticsAggregationResponse](src/AmazonDeadlineCloud/Models/GetSessionsStatisticsAggregationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetSessionsStatisticsAggregationError](src/AmazonDeadlineCloud/Errors/GetSessionsStatisticsAggregationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSessionsStatisticsAggregationResponse, GetSessionsStatisticsAggregationError&gt;&gt; GetSessionsStatisticsAggregationAsResult(GetSessionsStatisticsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobParameterDefinitionsResponse&gt; ListJobParameterDefinitions(ListJobParameterDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists parameter definitions of a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListJobParameterDefinitions(new ListJobParameterDefinitionsRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListJobParameterDefinitionsResponse
}
catch (ApiException<ListJobParameterDefinitionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListJobParameterDefinitionsAsResult(new ListJobParameterDefinitionsRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobParameterDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobParameterDefinitionsRequest](src/AmazonDeadlineCloud/Requests/Operations/ListJobParameterDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobParameterDefinitionsResponse](src/AmazonDeadlineCloud/Models/ListJobParameterDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListJobParameterDefinitionsError](src/AmazonDeadlineCloud/Errors/ListJobParameterDefinitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobParameterDefinitionsResponse, ListJobParameterDefinitionsError&gt;&gt; ListJobParameterDefinitionsAsResult(ListJobParameterDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMembershipsResponse&gt; ListMemberships(ListMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the Deadline Cloud resource memberships associated with a specified IAM Identity Center principal, optionally filtered by the requested resource types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListMemberships(new ListMembershipsRequest
    {
        PrincipalId = "some example string",
    });
    // TODO: Handle 'response' of type ListMembershipsResponse
}
catch (ApiException<ListMembershipsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListMembershipsAsResult(new ListMembershipsRequest
{
    PrincipalId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMembershipsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMembershipsRequest](src/AmazonDeadlineCloud/Requests/Operations/ListMembershipsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMembershipsResponse](src/AmazonDeadlineCloud/Models/ListMembershipsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListMembershipsError](src/AmazonDeadlineCloud/Errors/ListMembershipsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMembershipsResponse, ListMembershipsError&gt;&gt; ListMembershipsAsResult(ListMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSessionActionsResponse&gt; ListSessionActions(ListSessionActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists session actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListSessionActions(new ListSessionActionsRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListSessionActionsResponse
}
catch (ApiException<ListSessionActionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListSessionActionsAsResult(new ListSessionActionsRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSessionActionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionActionsRequest](src/AmazonDeadlineCloud/Requests/Operations/ListSessionActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSessionActionsResponse](src/AmazonDeadlineCloud/Models/ListSessionActionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListSessionActionsError](src/AmazonDeadlineCloud/Errors/ListSessionActionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSessionActionsResponse, ListSessionActionsError&gt;&gt; ListSessionActionsAsResult(ListSessionActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStepConsumersResponse&gt; ListStepConsumers(ListStepConsumersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists step consumers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListStepConsumers(new ListStepConsumersRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        StepId = "some example string",
    });
    // TODO: Handle 'response' of type ListStepConsumersResponse
}
catch (ApiException<ListStepConsumersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListStepConsumersAsResult(new ListStepConsumersRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    StepId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStepConsumersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStepConsumersRequest](src/AmazonDeadlineCloud/Requests/Operations/ListStepConsumersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStepConsumersResponse](src/AmazonDeadlineCloud/Models/ListStepConsumersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListStepConsumersError](src/AmazonDeadlineCloud/Errors/ListStepConsumersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStepConsumersResponse, ListStepConsumersError&gt;&gt; ListStepConsumersAsResult(ListStepConsumersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStepDependenciesResponse&gt; ListStepDependencies(ListStepDependenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the dependencies for a step.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListStepDependencies(new ListStepDependenciesRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        StepId = "some example string",
    });
    // TODO: Handle 'response' of type ListStepDependenciesResponse
}
catch (ApiException<ListStepDependenciesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListStepDependenciesAsResult(new ListStepDependenciesRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    StepId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStepDependenciesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStepDependenciesRequest](src/AmazonDeadlineCloud/Requests/Operations/ListStepDependenciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStepDependenciesResponse](src/AmazonDeadlineCloud/Models/ListStepDependenciesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListStepDependenciesError](src/AmazonDeadlineCloud/Errors/ListStepDependenciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStepDependenciesResponse, ListStepDependenciesError&gt;&gt; ListStepDependenciesAsResult(ListStepDependenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartSessionsStatisticsAggregationResponse&gt; StartSessionsStatisticsAggregation(StartSessionsStatisticsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an asynchronous request for getting aggregated statistics about queues and farms. Get the statistics using the GetSessionsStatisticsAggregation operation. You can only have one running aggregation for your Deadline Cloud farm. Call the GetSessionsStatisticsAggregation operation and check the status field to see if an aggregation is running. Statistics are available for 1 hour after you call the StartSessionsStatisticsAggregation operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartSessionsStatisticsAggregation(
        new StartSessionsStatisticsAggregationRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type StartSessionsStatisticsAggregationResponse
}
catch (ApiException<StartSessionsStatisticsAggregationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartSessionsStatisticsAggregationAsResult(
    new StartSessionsStatisticsAggregationRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartSessionsStatisticsAggregationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartSessionsStatisticsAggregationRequest](src/AmazonDeadlineCloud/Requests/Operations/StartSessionsStatisticsAggregationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartSessionsStatisticsAggregationResponse](src/AmazonDeadlineCloud/Models/StartSessionsStatisticsAggregationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[StartSessionsStatisticsAggregationError](src/AmazonDeadlineCloud/Errors/StartSessionsStatisticsAggregationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartSessionsStatisticsAggregationResponse, StartSessionsStatisticsAggregationError&gt;&gt; StartSessionsStatisticsAggregationAsResult(StartSessionsStatisticsAggregationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateMonitorSettings(UpdateMonitorSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the settings for a Deadline Cloud monitor. Keys present in the request are upserted; keys absent are left unchanged. Send an empty string value to delete a key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateMonitorSettings(new UpdateMonitorSettingsRequest
    {
        MonitorId = "some example string",
        Body = new MonitorsSettings20231012Request
        {
            Settings = new Dictionary<string, string>
            {
                ["idcApplicationArn"] = "arn:aws:sso::123456789012:application/ins-1234567890abcdef/apl-1234567890abcdef",
            },
        },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateMonitorSettingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateMonitorSettingsAsResult(new UpdateMonitorSettingsRequest
{
    MonitorId = "some example string",
    Body = new MonitorsSettings20231012Request
    {
        Settings = new Dictionary<string, string>
        {
            ["idcApplicationArn"] = "arn:aws:sso::123456789012:application/ins-1234567890abcdef/apl-1234567890abcdef",
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMonitorSettingsRequest](src/AmazonDeadlineCloud/Requests/Operations/UpdateMonitorSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateMonitorSettingsError](src/AmazonDeadlineCloud/Errors/UpdateMonitorSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateMonitorSettingsError&gt;&gt; UpdateMonitorSettingsAsResult(UpdateMonitorSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateWorkerScheduleResponse&gt; UpdateWorkerSchedule(UpdateWorkerScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the schedule for a worker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateWorkerSchedule(new UpdateWorkerScheduleRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        WorkerId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateWorkerScheduleResponse
}
catch (ApiException<UpdateWorkerScheduleError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateWorkerScheduleAsResult(new UpdateWorkerScheduleRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    WorkerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateWorkerScheduleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkerScheduleRequest](src/AmazonDeadlineCloud/Requests/Operations/UpdateWorkerScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateWorkerScheduleResponse](src/AmazonDeadlineCloud/Models/UpdateWorkerScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkerScheduleError](src/AmazonDeadlineCloud/Errors/UpdateWorkerScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateWorkerScheduleResponse, UpdateWorkerScheduleError&gt;&gt; UpdateWorkerScheduleAsResult(UpdateWorkerScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## QueueFleetAssociations

> Source: [QueueFleetAssociations](src/AmazonDeadlineCloud/Api/QueueFleetAssociations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateQueueFleetAssociation(CreateQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an association between a queue and a fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueFleetAssociations.CreateQueueFleetAssociation(
        new CreateQueueFleetAssociationRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateQueueFleetAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueFleetAssociations.CreateQueueFleetAssociationAsResult(
    new CreateQueueFleetAssociationRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateQueueFleetAssociationRequest](src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/CreateQueueFleetAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateQueueFleetAssociationError](src/AmazonDeadlineCloud/Errors/CreateQueueFleetAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateQueueFleetAssociationError&gt;&gt; CreateQueueFleetAssociationAsResult(CreateQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteQueueFleetAssociation(DeleteQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a queue-fleet association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueFleetAssociations.DeleteQueueFleetAssociation(
        new DeleteQueueFleetAssociationRequest
        {
            FarmId = "some example string",
            QueueId = "some example string",
            FleetId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteQueueFleetAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueFleetAssociations.DeleteQueueFleetAssociationAsResult(
    new DeleteQueueFleetAssociationRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        FleetId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQueueFleetAssociationRequest](src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/DeleteQueueFleetAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteQueueFleetAssociationError](src/AmazonDeadlineCloud/Errors/DeleteQueueFleetAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteQueueFleetAssociationError&gt;&gt; DeleteQueueFleetAssociationAsResult(DeleteQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueueFleetAssociationResponse&gt; GetQueueFleetAssociation(GetQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a queue-fleet association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueFleetAssociations.GetQueueFleetAssociation(new GetQueueFleetAssociationRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type GetQueueFleetAssociationResponse
}
catch (ApiException<GetQueueFleetAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueFleetAssociations.GetQueueFleetAssociationAsResult(new GetQueueFleetAssociationRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetQueueFleetAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueueFleetAssociationRequest](src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/GetQueueFleetAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueueFleetAssociationResponse](src/AmazonDeadlineCloud/Models/GetQueueFleetAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetQueueFleetAssociationError](src/AmazonDeadlineCloud/Errors/GetQueueFleetAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetQueueFleetAssociationResponse, GetQueueFleetAssociationError&gt;&gt; GetQueueFleetAssociationAsResult(GetQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQueueFleetAssociationsResponse&gt; ListQueueFleetAssociations(ListQueueFleetAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists queue-fleet associations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueFleetAssociations.ListQueueFleetAssociations(new ListQueueFleetAssociationsRequest
    {
        FarmId = "some example string",
    });
    // TODO: Handle 'response' of type ListQueueFleetAssociationsResponse
}
catch (ApiException<ListQueueFleetAssociationsError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueFleetAssociations.ListQueueFleetAssociationsAsResult(
    new ListQueueFleetAssociationsRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListQueueFleetAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueueFleetAssociationsRequest](src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/ListQueueFleetAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQueueFleetAssociationsResponse](src/AmazonDeadlineCloud/Models/ListQueueFleetAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListQueueFleetAssociationsError](src/AmazonDeadlineCloud/Errors/ListQueueFleetAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListQueueFleetAssociationsResponse, ListQueueFleetAssociationsError&gt;&gt; ListQueueFleetAssociationsAsResult(ListQueueFleetAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateQueueFleetAssociation(UpdateQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a queue-fleet association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueFleetAssociations.UpdateQueueFleetAssociation(
        new UpdateQueueFleetAssociationRequest
        {
            FarmId = "some example string",
            QueueId = "some example string",
            FleetId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateQueueFleetAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueFleetAssociations.UpdateQueueFleetAssociationAsResult(
    new UpdateQueueFleetAssociationRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        FleetId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQueueFleetAssociationRequest](src/AmazonDeadlineCloud/Requests/QueueFleetAssociations/UpdateQueueFleetAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateQueueFleetAssociationError](src/AmazonDeadlineCloud/Errors/UpdateQueueFleetAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateQueueFleetAssociationError&gt;&gt; UpdateQueueFleetAssociationAsResult(UpdateQueueFleetAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## QueueLimitAssociations

> Source: [QueueLimitAssociations](src/AmazonDeadlineCloud/Api/QueueLimitAssociations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateQueueLimitAssociation(CreateQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a limit with a particular queue. After the limit is associated, all workers for jobs that specify the limit associated with the queue are subject to the limit. You can't associate two limits with the same amountRequirementName to the same queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueLimitAssociations.CreateQueueLimitAssociation(
        new CreateQueueLimitAssociationRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateQueueLimitAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueLimitAssociations.CreateQueueLimitAssociationAsResult(
    new CreateQueueLimitAssociationRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateQueueLimitAssociationRequest](src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/CreateQueueLimitAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateQueueLimitAssociationError](src/AmazonDeadlineCloud/Errors/CreateQueueLimitAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CreateQueueLimitAssociationError&gt;&gt; CreateQueueLimitAssociationAsResult(CreateQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteQueueLimitAssociation(DeleteQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the association between a queue and a limit. You must use the UpdateQueueLimitAssociation operation to set the status to STOP_LIMIT_USAGE_AND_COMPLETE_TASKS or STOP_LIMIT_USAGE_AND_CANCEL_TASKS. The status does not change immediately. Use the GetQueueLimitAssociation operation to see if the status changed to STOPPED before deleting the association.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueLimitAssociations.DeleteQueueLimitAssociation(
        new DeleteQueueLimitAssociationRequest
        {
            FarmId = "some example string",
            QueueId = "some example string",
            LimitId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteQueueLimitAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueLimitAssociations.DeleteQueueLimitAssociationAsResult(
    new DeleteQueueLimitAssociationRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        LimitId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQueueLimitAssociationRequest](src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/DeleteQueueLimitAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteQueueLimitAssociationError](src/AmazonDeadlineCloud/Errors/DeleteQueueLimitAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteQueueLimitAssociationError&gt;&gt; DeleteQueueLimitAssociationAsResult(DeleteQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueueLimitAssociationResponse&gt; GetQueueLimitAssociation(GetQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a specific association between a queue and a limit.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueLimitAssociations.GetQueueLimitAssociation(new GetQueueLimitAssociationRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        LimitId = "some example string",
    });
    // TODO: Handle 'response' of type GetQueueLimitAssociationResponse
}
catch (ApiException<GetQueueLimitAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueLimitAssociations.GetQueueLimitAssociationAsResult(new GetQueueLimitAssociationRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    LimitId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetQueueLimitAssociationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueueLimitAssociationRequest](src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/GetQueueLimitAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueueLimitAssociationResponse](src/AmazonDeadlineCloud/Models/GetQueueLimitAssociationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetQueueLimitAssociationError](src/AmazonDeadlineCloud/Errors/GetQueueLimitAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetQueueLimitAssociationResponse, GetQueueLimitAssociationError&gt;&gt; GetQueueLimitAssociationAsResult(GetQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQueueLimitAssociationsResponse&gt; ListQueueLimitAssociations(ListQueueLimitAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of the associations between queues and limits defined in a farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueLimitAssociations.ListQueueLimitAssociations(new ListQueueLimitAssociationsRequest
    {
        FarmId = "some example string",
    });
    // TODO: Handle 'response' of type ListQueueLimitAssociationsResponse
}
catch (ApiException<ListQueueLimitAssociationsError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueLimitAssociations.ListQueueLimitAssociationsAsResult(
    new ListQueueLimitAssociationsRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListQueueLimitAssociationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueueLimitAssociationsRequest](src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/ListQueueLimitAssociationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQueueLimitAssociationsResponse](src/AmazonDeadlineCloud/Models/ListQueueLimitAssociationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListQueueLimitAssociationsError](src/AmazonDeadlineCloud/Errors/ListQueueLimitAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListQueueLimitAssociationsResponse, ListQueueLimitAssociationsError&gt;&gt; ListQueueLimitAssociationsAsResult(ListQueueLimitAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateQueueLimitAssociation(UpdateQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of the queue. If you set the status to one of the STOP_LIMIT_USAGE* values, there will be a delay before the status transitions to the STOPPED state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.QueueLimitAssociations.UpdateQueueLimitAssociation(
        new UpdateQueueLimitAssociationRequest
        {
            FarmId = "some example string",
            QueueId = "some example string",
            LimitId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateQueueLimitAssociationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueueLimitAssociations.UpdateQueueLimitAssociationAsResult(
    new UpdateQueueLimitAssociationRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        LimitId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQueueLimitAssociationRequest](src/AmazonDeadlineCloud/Requests/QueueLimitAssociations/UpdateQueueLimitAssociationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateQueueLimitAssociationError](src/AmazonDeadlineCloud/Errors/UpdateQueueLimitAssociationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateQueueLimitAssociationError&gt;&gt; UpdateQueueLimitAssociationAsResult(UpdateQueueLimitAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Queues

> Source: [Queues](src/AmazonDeadlineCloud/Api/Queues.cs)

<details>
<summary><code>Task&lt;CreateQueueResponse&gt; CreateQueue(CreateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a queue to coordinate the order in which jobs run on a farm. A queue can also specify where to pull resources and indicate where to output completed jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.CreateQueue(new CreateQueueRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type CreateQueueResponse
}
catch (ApiException<CreateQueueError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Queues.CreateQueueAsResult(new CreateQueueRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateQueueResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateQueueRequest](src/AmazonDeadlineCloud/Requests/Queues/CreateQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateQueueResponse](src/AmazonDeadlineCloud/Models/CreateQueueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateQueueError](src/AmazonDeadlineCloud/Errors/CreateQueueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateQueueResponse, CreateQueueError&gt;&gt; CreateQueueAsResult(CreateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteQueue(DeleteQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a queue. You can't recover the jobs in a queue if you delete the queue. Deleting the queue also deletes the jobs in that queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.DeleteQueue(new DeleteQueueRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteQueueError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Queues.DeleteQueueAsResult(new DeleteQueueRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQueueRequest](src/AmazonDeadlineCloud/Requests/Queues/DeleteQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteQueueError](src/AmazonDeadlineCloud/Errors/DeleteQueueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteQueueError&gt;&gt; DeleteQueueAsResult(DeleteQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueueResponse&gt; GetQueue(GetQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.GetQueue(new GetQueueRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type GetQueueResponse
}
catch (ApiException<GetQueueError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Queues.GetQueueAsResult(new GetQueueRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetQueueResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueueRequest](src/AmazonDeadlineCloud/Requests/Queues/GetQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueueResponse](src/AmazonDeadlineCloud/Models/GetQueueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetQueueError](src/AmazonDeadlineCloud/Errors/GetQueueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetQueueResponse, GetQueueError&gt;&gt; GetQueueAsResult(GetQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListQueuesResponse&gt; ListQueues(ListQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists queues.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.ListQueues(new ListQueuesRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type ListQueuesResponse
}
catch (ApiException<ListQueuesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Queues.ListQueuesAsResult(new ListQueuesRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListQueuesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueuesRequest](src/AmazonDeadlineCloud/Requests/Queues/ListQueuesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListQueuesResponse](src/AmazonDeadlineCloud/Models/ListQueuesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListQueuesError](src/AmazonDeadlineCloud/Errors/ListQueuesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListQueuesResponse, ListQueuesError&gt;&gt; ListQueuesAsResult(ListQueuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateQueue(UpdateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Queues.UpdateQueue(new UpdateQueueRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateQueueError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Queues.UpdateQueueAsResult(new UpdateQueueRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateQueueRequest](src/AmazonDeadlineCloud/Requests/Queues/UpdateQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateQueueError](src/AmazonDeadlineCloud/Errors/UpdateQueueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateQueueError&gt;&gt; UpdateQueueAsResult(UpdateQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Search

> Source: [Search](src/AmazonDeadlineCloud/Api/Search.cs)

<details>
<summary><code>Task&lt;SearchJobsResponse&gt; SearchJobs(SearchJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches for jobs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchJobs(new SearchJobsRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type SearchJobsResponse
}
catch (ApiException<SearchJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Search.SearchJobsAsResult(new SearchJobsRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SearchJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchJobsRequest](src/AmazonDeadlineCloud/Requests/Search/SearchJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchJobsResponse](src/AmazonDeadlineCloud/Models/SearchJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[SearchJobsError](src/AmazonDeadlineCloud/Errors/SearchJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SearchJobsResponse, SearchJobsError&gt;&gt; SearchJobsAsResult(SearchJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchStepsResponse&gt; SearchSteps(SearchStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches for steps.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchSteps(new SearchStepsRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type SearchStepsResponse
}
catch (ApiException<SearchStepsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Search.SearchStepsAsResult(new SearchStepsRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SearchStepsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchStepsRequest](src/AmazonDeadlineCloud/Requests/Search/SearchStepsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchStepsResponse](src/AmazonDeadlineCloud/Models/SearchStepsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[SearchStepsError](src/AmazonDeadlineCloud/Errors/SearchStepsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SearchStepsResponse, SearchStepsError&gt;&gt; SearchStepsAsResult(SearchStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchTasksResponse&gt; SearchTasks(SearchTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches for tasks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchTasks(new SearchTasksRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type SearchTasksResponse
}
catch (ApiException<SearchTasksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Search.SearchTasksAsResult(new SearchTasksRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SearchTasksResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchTasksRequest](src/AmazonDeadlineCloud/Requests/Search/SearchTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchTasksResponse](src/AmazonDeadlineCloud/Models/SearchTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[SearchTasksError](src/AmazonDeadlineCloud/Errors/SearchTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SearchTasksResponse, SearchTasksError&gt;&gt; SearchTasksAsResult(SearchTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchWorkersResponse&gt; SearchWorkers(SearchWorkersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Searches for workers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Search.SearchWorkers(new SearchWorkersRequest { FarmId = "some example string" });
    // TODO: Handle 'response' of type SearchWorkersResponse
}
catch (ApiException<SearchWorkersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Search.SearchWorkersAsResult(new SearchWorkersRequest { FarmId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SearchWorkersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchWorkersRequest](src/AmazonDeadlineCloud/Requests/Search/SearchWorkersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchWorkersResponse](src/AmazonDeadlineCloud/Models/SearchWorkersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[SearchWorkersError](src/AmazonDeadlineCloud/Errors/SearchWorkersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SearchWorkersResponse, SearchWorkersError&gt;&gt; SearchWorkersAsResult(SearchWorkersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sessions

> Source: [Sessions](src/AmazonDeadlineCloud/Api/Sessions.cs)

<details>
<summary><code>Task&lt;GetSessionResponse&gt; GetSession(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.GetSession(new GetSessionRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type GetSessionResponse
}
catch (ApiException<GetSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.GetSessionAsResult(new GetSessionRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionRequest](src/AmazonDeadlineCloud/Requests/Sessions/GetSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSessionResponse](src/AmazonDeadlineCloud/Models/GetSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetSessionError](src/AmazonDeadlineCloud/Errors/GetSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSessionResponse, GetSessionError&gt;&gt; GetSessionAsResult(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSessionsResponse&gt; ListSessions(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.ListSessions(new ListSessionsRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListSessionsResponse
}
catch (ApiException<ListSessionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.ListSessionsAsResult(new ListSessionsRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSessionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionsRequest](src/AmazonDeadlineCloud/Requests/Sessions/ListSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSessionsResponse](src/AmazonDeadlineCloud/Models/ListSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListSessionsError](src/AmazonDeadlineCloud/Errors/ListSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSessionsResponse, ListSessionsError&gt;&gt; ListSessionsAsResult(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSessionsForWorkerResponse&gt; ListSessionsForWorker(ListSessionsForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists sessions for a worker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.ListSessionsForWorker(new ListSessionsForWorkerRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        WorkerId = "some example string",
    });
    // TODO: Handle 'response' of type ListSessionsForWorkerResponse
}
catch (ApiException<ListSessionsForWorkerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.ListSessionsForWorkerAsResult(new ListSessionsForWorkerRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    WorkerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSessionsForWorkerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSessionsForWorkerRequest](src/AmazonDeadlineCloud/Requests/Sessions/ListSessionsForWorkerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSessionsForWorkerResponse](src/AmazonDeadlineCloud/Models/ListSessionsForWorkerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListSessionsForWorkerError](src/AmazonDeadlineCloud/Errors/ListSessionsForWorkerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSessionsForWorkerResponse, ListSessionsForWorkerError&gt;&gt; ListSessionsForWorkerAsResult(ListSessionsForWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateSession(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.UpdateSession(new UpdateSessionRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.UpdateSessionAsResult(new UpdateSessionRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSessionRequest](src/AmazonDeadlineCloud/Requests/Sessions/UpdateSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateSessionError](src/AmazonDeadlineCloud/Errors/UpdateSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateSessionError&gt;&gt; UpdateSessionAsResult(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Steps

> Source: [Steps](src/AmazonDeadlineCloud/Api/Steps.cs)

<details>
<summary><code>Task&lt;GetStepResponse&gt; GetStep(GetStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a step.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Steps.GetStep(new GetStepRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        StepId = "some example string",
    });
    // TODO: Handle 'response' of type GetStepResponse
}
catch (ApiException<GetStepError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Steps.GetStepAsResult(new GetStepRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    StepId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStepResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStepRequest](src/AmazonDeadlineCloud/Requests/Steps/GetStepRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStepResponse](src/AmazonDeadlineCloud/Models/GetStepResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetStepError](src/AmazonDeadlineCloud/Errors/GetStepError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStepResponse, GetStepError&gt;&gt; GetStepAsResult(GetStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStepsResponse&gt; ListSteps(ListStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists steps for a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Steps.ListSteps(new ListStepsRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type ListStepsResponse
}
catch (ApiException<ListStepsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Steps.ListStepsAsResult(new ListStepsRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStepsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStepsRequest](src/AmazonDeadlineCloud/Requests/Steps/ListStepsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStepsResponse](src/AmazonDeadlineCloud/Models/ListStepsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListStepsError](src/AmazonDeadlineCloud/Errors/ListStepsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStepsResponse, ListStepsError&gt;&gt; ListStepsAsResult(ListStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateStep(UpdateStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a step.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Steps.UpdateStep(new UpdateStepRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        StepId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateStepError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Steps.UpdateStepAsResult(new UpdateStepRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    StepId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStepRequest](src/AmazonDeadlineCloud/Requests/Steps/UpdateStepRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateStepError](src/AmazonDeadlineCloud/Errors/UpdateStepError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateStepError&gt;&gt; UpdateStepAsResult(UpdateStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StorageProfiles

> Source: [StorageProfiles](src/AmazonDeadlineCloud/Api/StorageProfiles.cs)

<details>
<summary><code>Task&lt;CreateStorageProfileResponse&gt; CreateStorageProfile(CreateStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a storage profile that specifies the operating system, file type, and file location of resources used on a farm.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StorageProfiles.CreateStorageProfile(new CreateStorageProfileRequest
    {
        FarmId = "some example string",
    });
    // TODO: Handle 'response' of type CreateStorageProfileResponse
}
catch (ApiException<CreateStorageProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StorageProfiles.CreateStorageProfileAsResult(new CreateStorageProfileRequest
{
    FarmId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateStorageProfileResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStorageProfileRequest](src/AmazonDeadlineCloud/Requests/StorageProfiles/CreateStorageProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStorageProfileResponse](src/AmazonDeadlineCloud/Models/CreateStorageProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateStorageProfileError](src/AmazonDeadlineCloud/Errors/CreateStorageProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateStorageProfileResponse, CreateStorageProfileError&gt;&gt; CreateStorageProfileAsResult(CreateStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteStorageProfile(DeleteStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a storage profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StorageProfiles.DeleteStorageProfile(new DeleteStorageProfileRequest
    {
        FarmId = "some example string",
        StorageProfileId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteStorageProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StorageProfiles.DeleteStorageProfileAsResult(new DeleteStorageProfileRequest
{
    FarmId = "some example string",
    StorageProfileId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStorageProfileRequest](src/AmazonDeadlineCloud/Requests/StorageProfiles/DeleteStorageProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteStorageProfileError](src/AmazonDeadlineCloud/Errors/DeleteStorageProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteStorageProfileError&gt;&gt; DeleteStorageProfileAsResult(DeleteStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStorageProfileResponse&gt; GetStorageProfile(GetStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a storage profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StorageProfiles.GetStorageProfile(new GetStorageProfileRequest
    {
        FarmId = "some example string",
        StorageProfileId = "some example string",
    });
    // TODO: Handle 'response' of type GetStorageProfileResponse
}
catch (ApiException<GetStorageProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StorageProfiles.GetStorageProfileAsResult(new GetStorageProfileRequest
{
    FarmId = "some example string",
    StorageProfileId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStorageProfileResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStorageProfileRequest](src/AmazonDeadlineCloud/Requests/StorageProfiles/GetStorageProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStorageProfileResponse](src/AmazonDeadlineCloud/Models/GetStorageProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetStorageProfileError](src/AmazonDeadlineCloud/Errors/GetStorageProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStorageProfileResponse, GetStorageProfileError&gt;&gt; GetStorageProfileAsResult(GetStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStorageProfileForQueueResponse&gt; GetStorageProfileForQueue(GetStorageProfileForQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a storage profile for a queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StorageProfiles.GetStorageProfileForQueue(new GetStorageProfileForQueueRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        StorageProfileId = "some example string",
    });
    // TODO: Handle 'response' of type GetStorageProfileForQueueResponse
}
catch (ApiException<GetStorageProfileForQueueError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StorageProfiles.GetStorageProfileForQueueAsResult(new GetStorageProfileForQueueRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    StorageProfileId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetStorageProfileForQueueResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStorageProfileForQueueRequest](src/AmazonDeadlineCloud/Requests/StorageProfiles/GetStorageProfileForQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStorageProfileForQueueResponse](src/AmazonDeadlineCloud/Models/GetStorageProfileForQueueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetStorageProfileForQueueError](src/AmazonDeadlineCloud/Errors/GetStorageProfileForQueueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetStorageProfileForQueueResponse, GetStorageProfileForQueueError&gt;&gt; GetStorageProfileForQueueAsResult(GetStorageProfileForQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStorageProfilesResponse&gt; ListStorageProfiles(ListStorageProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists storage profiles.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StorageProfiles.ListStorageProfiles(new ListStorageProfilesRequest
    {
        FarmId = "some example string",
    });
    // TODO: Handle 'response' of type ListStorageProfilesResponse
}
catch (ApiException<ListStorageProfilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StorageProfiles.ListStorageProfilesAsResult(new ListStorageProfilesRequest
{
    FarmId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStorageProfilesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStorageProfilesRequest](src/AmazonDeadlineCloud/Requests/StorageProfiles/ListStorageProfilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStorageProfilesResponse](src/AmazonDeadlineCloud/Models/ListStorageProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListStorageProfilesError](src/AmazonDeadlineCloud/Errors/ListStorageProfilesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStorageProfilesResponse, ListStorageProfilesError&gt;&gt; ListStorageProfilesAsResult(ListStorageProfilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStorageProfilesForQueueResponse&gt; ListStorageProfilesForQueue(ListStorageProfilesForQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists storage profiles for a queue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StorageProfiles.ListStorageProfilesForQueue(new ListStorageProfilesForQueueRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
    });
    // TODO: Handle 'response' of type ListStorageProfilesForQueueResponse
}
catch (ApiException<ListStorageProfilesForQueueError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StorageProfiles.ListStorageProfilesForQueueAsResult(new ListStorageProfilesForQueueRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListStorageProfilesForQueueResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStorageProfilesForQueueRequest](src/AmazonDeadlineCloud/Requests/StorageProfiles/ListStorageProfilesForQueueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStorageProfilesForQueueResponse](src/AmazonDeadlineCloud/Models/ListStorageProfilesForQueueResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListStorageProfilesForQueueError](src/AmazonDeadlineCloud/Errors/ListStorageProfilesForQueueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListStorageProfilesForQueueResponse, ListStorageProfilesForQueueError&gt;&gt; ListStorageProfilesForQueueAsResult(ListStorageProfilesForQueueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateStorageProfile(UpdateStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a storage profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.StorageProfiles.UpdateStorageProfile(new UpdateStorageProfileRequest
    {
        FarmId = "some example string",
        StorageProfileId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateStorageProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.StorageProfiles.UpdateStorageProfileAsResult(new UpdateStorageProfileRequest
{
    FarmId = "some example string",
    StorageProfileId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStorageProfileRequest](src/AmazonDeadlineCloud/Requests/StorageProfiles/UpdateStorageProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateStorageProfileError](src/AmazonDeadlineCloud/Errors/UpdateStorageProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateStorageProfileError&gt;&gt; UpdateStorageProfileAsResult(UpdateStorageProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonDeadlineCloud/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists tags for a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonDeadlineCloud/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonDeadlineCloud/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonDeadlineCloud/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags a resource using the resource's ARN and desired tags.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonDeadlineCloud/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonDeadlineCloud/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from a resource using the resource's ARN and tag to remove.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonDeadlineCloud/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonDeadlineCloud/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tasks

> Source: [Tasks](src/AmazonDeadlineCloud/Api/Tasks.cs)

<details>
<summary><code>Task&lt;GetTaskResponse&gt; GetTask(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.GetTask(new GetTaskRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        StepId = "some example string",
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type GetTaskResponse
}
catch (ApiException<GetTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.GetTaskAsResult(new GetTaskRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    StepId = "some example string",
    TaskId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetTaskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTaskRequest](src/AmazonDeadlineCloud/Requests/Tasks/GetTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetTaskResponse](src/AmazonDeadlineCloud/Models/GetTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetTaskError](src/AmazonDeadlineCloud/Errors/GetTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetTaskResponse, GetTaskError&gt;&gt; GetTaskAsResult(GetTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTasksResponse&gt; ListTasks(ListTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists tasks for a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.ListTasks(new ListTasksRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        StepId = "some example string",
    });
    // TODO: Handle 'response' of type ListTasksResponse
}
catch (ApiException<ListTasksError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.ListTasksAsResult(new ListTasksRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    StepId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTasksResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTasksRequest](src/AmazonDeadlineCloud/Requests/Tasks/ListTasksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTasksResponse](src/AmazonDeadlineCloud/Models/ListTasksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListTasksError](src/AmazonDeadlineCloud/Errors/ListTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTasksResponse, ListTasksError&gt;&gt; ListTasksAsResult(ListTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateTask(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.UpdateTask(new UpdateTaskRequest
    {
        FarmId = "some example string",
        QueueId = "some example string",
        JobId = "some example string",
        StepId = "some example string",
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.UpdateTaskAsResult(new UpdateTaskRequest
{
    FarmId = "some example string",
    QueueId = "some example string",
    JobId = "some example string",
    StepId = "some example string",
    TaskId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTaskRequest](src/AmazonDeadlineCloud/Requests/Tasks/UpdateTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateTaskError](src/AmazonDeadlineCloud/Errors/UpdateTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateTaskError&gt;&gt; UpdateTaskAsResult(UpdateTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Volumes

> Source: [Volumes](src/AmazonDeadlineCloud/Api/Volumes.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteVolume(DeleteVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a persistent volume.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Volumes.DeleteVolume(new DeleteVolumeRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        VolumeId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteVolumeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Volumes.DeleteVolumeAsResult(new DeleteVolumeRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    VolumeId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVolumeRequest](src/AmazonDeadlineCloud/Requests/Volumes/DeleteVolumeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteVolumeError](src/AmazonDeadlineCloud/Errors/DeleteVolumeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteVolumeError&gt;&gt; DeleteVolumeAsResult(DeleteVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetVolumeResponse&gt; GetVolume(GetVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a persistent volume.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Volumes.GetVolume(new GetVolumeRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        VolumeId = "some example string",
    });
    // TODO: Handle 'response' of type GetVolumeResponse
}
catch (ApiException<GetVolumeError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Volumes.GetVolumeAsResult(new GetVolumeRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    VolumeId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetVolumeResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVolumeRequest](src/AmazonDeadlineCloud/Requests/Volumes/GetVolumeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetVolumeResponse](src/AmazonDeadlineCloud/Models/GetVolumeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetVolumeError](src/AmazonDeadlineCloud/Errors/GetVolumeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetVolumeResponse, GetVolumeError&gt;&gt; GetVolumeAsResult(GetVolumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVolumesResponse&gt; ListVolumes(ListVolumesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the persistent volumes in a fleet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Volumes.ListVolumes(new ListVolumesRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type ListVolumesResponse
}
catch (ApiException<ListVolumesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Volumes.ListVolumesAsResult(new ListVolumesRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListVolumesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVolumesRequest](src/AmazonDeadlineCloud/Requests/Volumes/ListVolumesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVolumesResponse](src/AmazonDeadlineCloud/Models/ListVolumesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListVolumesError](src/AmazonDeadlineCloud/Errors/ListVolumesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListVolumesResponse, ListVolumesError&gt;&gt; ListVolumesAsResult(ListVolumesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workers

> Source: [Workers](src/AmazonDeadlineCloud/Api/Workers.cs)

<details>
<summary><code>Task&lt;CreateWorkerResponse&gt; CreateWorker(CreateWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a worker. A worker tells your instance how much processing power (vCPU), and memory (GiB) you’ll need to assemble the digital assets held within a particular instance. You can specify certain instance types to use, or let the worker know which instances types to exclude. Deadline Cloud limits the number of workers to less than or equal to the fleet's maximum worker count. The service maintains eventual consistency for the worker count. If you make multiple rapid calls to CreateWorker before the field updates, you might exceed your fleet's maximum worker count. For example, if your maxWorkerCount is 10 and you currently have 9 workers, making two quick CreateWorker calls might successfully create 2 workers instead of 1, resulting in 11 total workers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workers.CreateWorker(new CreateWorkerRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type CreateWorkerResponse
}
catch (ApiException<CreateWorkerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workers.CreateWorkerAsResult(new CreateWorkerRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateWorkerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWorkerRequest](src/AmazonDeadlineCloud/Requests/Workers/CreateWorkerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateWorkerResponse](src/AmazonDeadlineCloud/Models/CreateWorkerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[CreateWorkerError](src/AmazonDeadlineCloud/Errors/CreateWorkerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateWorkerResponse, CreateWorkerError&gt;&gt; CreateWorkerAsResult(CreateWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteWorker(DeleteWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a worker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workers.DeleteWorker(new DeleteWorkerRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        WorkerId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteWorkerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workers.DeleteWorkerAsResult(new DeleteWorkerRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    WorkerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWorkerRequest](src/AmazonDeadlineCloud/Requests/Workers/DeleteWorkerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[DeleteWorkerError](src/AmazonDeadlineCloud/Errors/DeleteWorkerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteWorkerError&gt;&gt; DeleteWorkerAsResult(DeleteWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetWorkerResponse&gt; GetWorker(GetWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a worker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workers.GetWorker(new GetWorkerRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        WorkerId = "some example string",
    });
    // TODO: Handle 'response' of type GetWorkerResponse
}
catch (ApiException<GetWorkerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workers.GetWorkerAsResult(new GetWorkerRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    WorkerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetWorkerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkerRequest](src/AmazonDeadlineCloud/Requests/Workers/GetWorkerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkerResponse](src/AmazonDeadlineCloud/Models/GetWorkerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[GetWorkerError](src/AmazonDeadlineCloud/Errors/GetWorkerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetWorkerResponse, GetWorkerError&gt;&gt; GetWorkerAsResult(GetWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkersResponse&gt; ListWorkers(ListWorkersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists workers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workers.ListWorkers(new ListWorkersRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
    });
    // TODO: Handle 'response' of type ListWorkersResponse
}
catch (ApiException<ListWorkersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workers.ListWorkersAsResult(new ListWorkersRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListWorkersResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkersRequest](src/AmazonDeadlineCloud/Requests/Workers/ListWorkersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkersResponse](src/AmazonDeadlineCloud/Models/ListWorkersResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[ListWorkersError](src/AmazonDeadlineCloud/Errors/ListWorkersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListWorkersResponse, ListWorkersError&gt;&gt; ListWorkersAsResult(ListWorkersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateWorkerResponse&gt; UpdateWorker(UpdateWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a worker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workers.UpdateWorker(new UpdateWorkerRequest
    {
        FarmId = "some example string",
        FleetId = "some example string",
        WorkerId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateWorkerResponse
}
catch (ApiException<UpdateWorkerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workers.UpdateWorkerAsResult(new UpdateWorkerRequest
{
    FarmId = "some example string",
    FleetId = "some example string",
    WorkerId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateWorkerResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkerRequest](src/AmazonDeadlineCloud/Requests/Workers/UpdateWorkerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateWorkerResponse](src/AmazonDeadlineCloud/Models/UpdateWorkerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDeadlineCloud/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkerError](src/AmazonDeadlineCloud/Errors/UpdateWorkerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateWorkerResponse, UpdateWorkerError&gt;&gt; UpdateWorkerAsResult(UpdateWorkerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>


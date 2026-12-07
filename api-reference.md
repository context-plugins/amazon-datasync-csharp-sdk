# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDatasyncClient](src/AmazonDatasync/AmazonDatasyncClient.cs)

## Agent

> Source: [Agent](src/AmazonDatasync/Api/Agent.cs)

<details>
<summary><code>Task CreateAgent(CreateAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates an DataSync agent that you deploy in your storage environment. The activation process associates the agent with your Amazon Web Services account. If you haven't deployed an agent yet, see Do I need a DataSync agent?

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Agent.CreateAgent(new CreateAgentOperationRequest { XAmzTarget = XAmzTarget.FmrsServiceCreateAgent });
}
catch (ApiException<CreateAgentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAgentOperationRequest](src/AmazonDatasync/Requests/Agent/CreateAgentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateAgentError](src/AmazonDatasync/Errors/CreateAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAgent(DeleteAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an DataSync agent resource from your Amazon Web Services account. Keep in mind that this operation (which can't be undone) doesn't remove the agent's virtual machine (VM) or Amazon EC2 instance from your storage environment. For next steps, you can delete the VM or instance from your storage environment or reuse it to activate a new agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Agent.DeleteAgent(new DeleteAgentOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteAgent.FmrsServiceDeleteAgent,
    });
}
catch (ApiException<DeleteAgentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAgentOperationRequest](src/AmazonDatasync/Requests/Agent/DeleteAgentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DeleteAgentError](src/AmazonDatasync/Errors/DeleteAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAgent(DescribeAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an DataSync agent, such as its name, service endpoint type, and status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Agent.DescribeAgent(new DescribeAgentOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAgent.FmrsServiceDescribeAgent,
    });
}
catch (ApiException<DescribeAgentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAgentOperationRequest](src/AmazonDatasync/Requests/Agent/DescribeAgentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeAgentError](src/AmazonDatasync/Errors/DescribeAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAgents(ListAgentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of DataSync agents that belong to an Amazon Web Services account in the Amazon Web Services Region specified in the request. With pagination, you can reduce the number of agents returned in a response. If you get a truncated list of agents in a response, the response contains a marker that you can specify in your next request to fetch the next page of agents.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Agent.ListAgents(new ListAgentsOperationRequest
    {
        XAmzTarget = XAmzTargetListAgents.FmrsServiceListAgents,
    });
}
catch (ApiException<ListAgentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAgentsOperationRequest](src/AmazonDatasync/Requests/Agent/ListAgentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[ListAgentsError](src/AmazonDatasync/Errors/ListAgentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAgent(UpdateAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name of an DataSync agent.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Agent.UpdateAgent(new UpdateAgentOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAgent.FmrsServiceUpdateAgent,
    });
}
catch (ApiException<UpdateAgentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAgentOperationRequest](src/AmazonDatasync/Requests/Agent/UpdateAgentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateAgentError](src/AmazonDatasync/Errors/UpdateAgentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AmazonDatasyncRestApi

> Source: [AmazonDatasyncRestApi](src/AmazonDatasync/Api/AmazonDatasyncRestApi.cs)

<details>
<summary><code>Task CreateAgent2(CreateAgent2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates an DataSync agent that you deploy in your storage environment. The activation process associates the agent with your Amazon Web Services account. If you haven't deployed an agent yet, see Do I need a DataSync agent?

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDatasyncRestApi.CreateAgent2(new CreateAgent2Request
    {
        XAmzTarget = XAmzTargetCreateAgent.FmrsServiceCreateAgent,
    });
}
catch (ApiException<CreateAgent2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAgent2Request](src/AmazonDatasync/Requests/AmazonDatasyncRestApi/CreateAgent2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateAgent2Error](src/AmazonDatasync/Errors/CreateAgent2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateLocationS3(CreateLocationS3OperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for an Amazon S3 bucket. DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you read the following topics: Storage class considerations with Amazon S3 locations Evaluating S3 request costs when using DataSync For more information, see Configuring transfers with Amazon S3.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDatasyncRestApi.CreateLocationS3(new CreateLocationS3OperationRequest
    {
        XAmzTarget = XAmzTargetCreateLocationS3.FmrsServiceCreateLocationS3,
    });
}
catch (ApiException<CreateLocationS3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationS3OperationRequest](src/AmazonDatasync/Requests/AmazonDatasyncRestApi/CreateLocationS3OperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationS3Error](src/AmazonDatasync/Errors/CreateLocationS3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateTask(CreateTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures a task, which defines where and how DataSync transfers your data. A task includes a source location, destination location, and transfer options (such as bandwidth limits, scheduling, and more). If you're planning to transfer data to or from an Amazon S3 location, review how DataSync can affect your S3 request charges and the DataSync pricing page before you begin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDatasyncRestApi.CreateTask(new CreateTaskOperationRequest
    {
        XAmzTarget = XAmzTargetCreateTask.FmrsServiceCreateTask,
    });
}
catch (ApiException<CreateTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTaskOperationRequest](src/AmazonDatasync/Requests/AmazonDatasyncRestApi/CreateTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateTaskError](src/AmazonDatasync/Errors/CreateTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTask(DescribeTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides information about a task, which defines where and how DataSync transfers your data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDatasyncRestApi.DescribeTask(new DescribeTaskOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTask.FmrsServiceDescribeTask,
    });
}
catch (ApiException<DescribeTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTaskOperationRequest](src/AmazonDatasync/Requests/AmazonDatasyncRestApi/DescribeTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeTaskError](src/AmazonDatasync/Errors/DescribeTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTasks(ListTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the DataSync tasks you created.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDatasyncRestApi.ListTasks(new ListTasksOperationRequest
    {
        XAmzTarget = XAmzTargetListTasks.FmrsServiceListTasks,
    });
}
catch (ApiException<ListTasksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTasksOperationRequest](src/AmazonDatasync/Requests/AmazonDatasyncRestApi/ListTasksOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[ListTasksError](src/AmazonDatasync/Errors/ListTasksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartTaskExecution(StartTaskExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an DataSync transfer task. For each task, you can only run one task execution at a time. There are several steps to a task execution. For more information, see Task execution statuses. If you're planning to transfer data to or from an Amazon S3 location, review how DataSync can affect your S3 request charges and the DataSync pricing page before you begin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonDatasyncRestApi.StartTaskExecution(new StartTaskExecutionOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi.FmrsServiceStartTaskExecution,
    });
}
catch (ApiException<StartTaskExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartTaskExecutionOperationRequest](src/AmazonDatasync/Requests/AmazonDatasyncRestApi/StartTaskExecutionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[StartTaskExecutionError](src/AmazonDatasync/Errors/StartTaskExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationAzureBlob

> Source: [LocationAzureBlob](src/AmazonDatasync/Api/LocationAzureBlob.cs)

<details>
<summary><code>Task CreateLocationAzureBlob(CreateLocationAzureBlobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for a Microsoft Azure Blob Storage container. DataSync can use this location as a transfer source or destination. You can make transfers with or without a DataSync agent that connects to your container. Before you begin, make sure you know how DataSync accesses Azure Blob Storage and works with access tiers and blob types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationAzureBlob.CreateLocationAzureBlob(new CreateLocationAzureBlobOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationAzureBlobApi.FmrsServiceCreateLocationAzureBlob,
    });
}
catch (ApiException<CreateLocationAzureBlobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationAzureBlobOperationRequest](src/AmazonDatasync/Requests/LocationAzureBlob/CreateLocationAzureBlobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationAzureBlobError](src/AmazonDatasync/Errors/CreateLocationAzureBlobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationAzureBlob(DescribeLocationAzureBlobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for Microsoft Azure Blob Storage is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationAzureBlob.DescribeLocationAzureBlob(new DescribeLocationAzureBlobOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationAzureBlob.FmrsServiceDescribeLocationAzureBlob,
    });
}
catch (ApiException<DescribeLocationAzureBlobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationAzureBlobOperationRequest](src/AmazonDatasync/Requests/LocationAzureBlob/DescribeLocationAzureBlobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationAzureBlobError](src/AmazonDatasync/Errors/DescribeLocationAzureBlobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationAzureBlob(UpdateLocationAzureBlobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configurations of the Microsoft Azure Blob Storage transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with Azure Blob Storage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationAzureBlob.UpdateLocationAzureBlob(new UpdateLocationAzureBlobOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationAzureBlob.FmrsServiceUpdateLocationAzureBlob,
    });
}
catch (ApiException<UpdateLocationAzureBlobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationAzureBlobOperationRequest](src/AmazonDatasync/Requests/LocationAzureBlob/UpdateLocationAzureBlobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationAzureBlobError](src/AmazonDatasync/Errors/UpdateLocationAzureBlobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationEf

> Source: [LocationEf](src/AmazonDatasync/Api/LocationEf.cs)

<details>
<summary><code>Task CreateLocationEfs(CreateLocationEfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for an Amazon EFS file system. DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you understand how DataSync accesses Amazon EFS file systems.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationEf.CreateLocationEfs(new CreateLocationEfsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationEfApi.FmrsServiceCreateLocationEfs,
    });
}
catch (ApiException<CreateLocationEfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationEfsOperationRequest](src/AmazonDatasync/Requests/LocationEf/CreateLocationEfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationEfsError](src/AmazonDatasync/Errors/CreateLocationEfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationEfs(DescribeLocationEfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for an Amazon EFS file system is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationEf.DescribeLocationEfs(new DescribeLocationEfsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationEfs.FmrsServiceDescribeLocationEfs,
    });
}
catch (ApiException<DescribeLocationEfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationEfsOperationRequest](src/AmazonDatasync/Requests/LocationEf/DescribeLocationEfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationEfsError](src/AmazonDatasync/Errors/DescribeLocationEfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationEfs(UpdateLocationEfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Amazon EFS transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with Amazon EFS.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationEf.UpdateLocationEfs(new UpdateLocationEfsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationEfs.FmrsServiceUpdateLocationEfs,
    });
}
catch (ApiException<UpdateLocationEfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationEfsOperationRequest](src/AmazonDatasync/Requests/LocationEf/UpdateLocationEfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationEfsError](src/AmazonDatasync/Errors/UpdateLocationEfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationFsxLustre

> Source: [LocationFsxLustre](src/AmazonDatasync/Api/LocationFsxLustre.cs)

<details>
<summary><code>Task CreateLocationFsxLustre(CreateLocationFsxLustreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for an Amazon FSx for Lustre file system. DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you understand how DataSync accesses FSx for Lustre file systems.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxLustre.CreateLocationFsxLustre(new CreateLocationFsxLustreOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationFsxLustreApi.FmrsServiceCreateLocationFsxLustre,
    });
}
catch (ApiException<CreateLocationFsxLustreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationFsxLustreOperationRequest](src/AmazonDatasync/Requests/LocationFsxLustre/CreateLocationFsxLustreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationFsxLustreError](src/AmazonDatasync/Errors/CreateLocationFsxLustreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationFsxLustre(DescribeLocationFsxLustreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for an Amazon FSx for Lustre file system is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxLustre.DescribeLocationFsxLustre(new DescribeLocationFsxLustreOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationFsxLustre.FmrsServiceDescribeLocationFsxLustre,
    });
}
catch (ApiException<DescribeLocationFsxLustreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationFsxLustreOperationRequest](src/AmazonDatasync/Requests/LocationFsxLustre/DescribeLocationFsxLustreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationFsxLustreError](src/AmazonDatasync/Errors/DescribeLocationFsxLustreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationFsxLustre(UpdateLocationFsxLustreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Amazon FSx for Lustre transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with FSx for Lustre.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxLustre.UpdateLocationFsxLustre(new UpdateLocationFsxLustreOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationFsxLustre.FmrsServiceUpdateLocationFsxLustre,
    });
}
catch (ApiException<UpdateLocationFsxLustreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationFsxLustreOperationRequest](src/AmazonDatasync/Requests/LocationFsxLustre/UpdateLocationFsxLustreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationFsxLustreError](src/AmazonDatasync/Errors/UpdateLocationFsxLustreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationFsxOntap

> Source: [LocationFsxOntap](src/AmazonDatasync/Api/LocationFsxOntap.cs)

<details>
<summary><code>Task CreateLocationFsxOntap(CreateLocationFsxOntapOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for an Amazon FSx for NetApp ONTAP file system. DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you understand how DataSync accesses FSx for ONTAP file systems.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxOntap.CreateLocationFsxOntap(new CreateLocationFsxOntapOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationFsxOntapApi.FmrsServiceCreateLocationFsxOntap,
    });
}
catch (ApiException<CreateLocationFsxOntapError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationFsxOntapOperationRequest](src/AmazonDatasync/Requests/LocationFsxOntap/CreateLocationFsxOntapOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationFsxOntapError](src/AmazonDatasync/Errors/CreateLocationFsxOntapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationFsxOntap(DescribeLocationFsxOntapOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for an Amazon FSx for NetApp ONTAP file system is configured. If your location uses SMB, the DescribeLocationFsxOntap operation doesn't actually return a Password.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxOntap.DescribeLocationFsxOntap(new DescribeLocationFsxOntapOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationFsxOntap.FmrsServiceDescribeLocationFsxOntap,
    });
}
catch (ApiException<DescribeLocationFsxOntapError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationFsxOntapOperationRequest](src/AmazonDatasync/Requests/LocationFsxOntap/DescribeLocationFsxOntapOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationFsxOntapError](src/AmazonDatasync/Errors/DescribeLocationFsxOntapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationFsxOntap(UpdateLocationFsxOntapOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Amazon FSx for NetApp ONTAP transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with FSx for ONTAP.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxOntap.UpdateLocationFsxOntap(new UpdateLocationFsxOntapOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationFsxOntap.FmrsServiceUpdateLocationFsxOntap,
    });
}
catch (ApiException<UpdateLocationFsxOntapError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationFsxOntapOperationRequest](src/AmazonDatasync/Requests/LocationFsxOntap/UpdateLocationFsxOntapOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationFsxOntapError](src/AmazonDatasync/Errors/UpdateLocationFsxOntapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationFsxOpenZf

> Source: [LocationFsxOpenZf](src/AmazonDatasync/Api/LocationFsxOpenZf.cs)

<details>
<summary><code>Task CreateLocationFsxOpenZfs(CreateLocationFsxOpenZfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for an Amazon FSx for OpenZFS file system. DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you understand how DataSync accesses FSx for OpenZFS file systems. Request parameters related to SMB aren't supported with the CreateLocationFsxOpenZfs operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxOpenZf.CreateLocationFsxOpenZfs(new CreateLocationFsxOpenZfsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationFsxOpenZfApi.FmrsServiceCreateLocationFsxOpenZfs,
    });
}
catch (ApiException<CreateLocationFsxOpenZfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationFsxOpenZfsOperationRequest](src/AmazonDatasync/Requests/LocationFsxOpenZf/CreateLocationFsxOpenZfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationFsxOpenZfsError](src/AmazonDatasync/Errors/CreateLocationFsxOpenZfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationFsxOpenZfs(DescribeLocationFsxOpenZfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for an Amazon FSx for OpenZFS file system is configured. Response elements related to SMB aren't supported with the DescribeLocationFsxOpenZfs operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxOpenZf.DescribeLocationFsxOpenZfs(new DescribeLocationFsxOpenZfsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationFsxOpenZfs.FmrsServiceDescribeLocationFsxOpenZfs,
    });
}
catch (ApiException<DescribeLocationFsxOpenZfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationFsxOpenZfsOperationRequest](src/AmazonDatasync/Requests/LocationFsxOpenZf/DescribeLocationFsxOpenZfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationFsxOpenZfsError](src/AmazonDatasync/Errors/DescribeLocationFsxOpenZfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationFsxOpenZfs(UpdateLocationFsxOpenZfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Amazon FSx for OpenZFS transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with FSx for OpenZFS. Request parameters related to SMB aren't supported with the UpdateLocationFsxOpenZfs operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxOpenZf.UpdateLocationFsxOpenZfs(new UpdateLocationFsxOpenZfsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationFsxOpenZfs.FmrsServiceUpdateLocationFsxOpenZfs,
    });
}
catch (ApiException<UpdateLocationFsxOpenZfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationFsxOpenZfsOperationRequest](src/AmazonDatasync/Requests/LocationFsxOpenZf/UpdateLocationFsxOpenZfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationFsxOpenZfsError](src/AmazonDatasync/Errors/UpdateLocationFsxOpenZfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationFsxWindow

> Source: [LocationFsxWindow](src/AmazonDatasync/Api/LocationFsxWindow.cs)

<details>
<summary><code>Task CreateLocationFsxWindows(CreateLocationFsxWindowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for an Amazon FSx for Windows File Server file system. DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you understand how DataSync accesses FSx for Windows File Server file systems.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxWindow.CreateLocationFsxWindows(new CreateLocationFsxWindowsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationFsxWindowApi.FmrsServiceCreateLocationFsxWindows,
    });
}
catch (ApiException<CreateLocationFsxWindowsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationFsxWindowsOperationRequest](src/AmazonDatasync/Requests/LocationFsxWindow/CreateLocationFsxWindowsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationFsxWindowsError](src/AmazonDatasync/Errors/CreateLocationFsxWindowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationFsxWindows(DescribeLocationFsxWindowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for an Amazon FSx for Windows File Server file system is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxWindow.DescribeLocationFsxWindows(new DescribeLocationFsxWindowsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationFsxWindows.FmrsServiceDescribeLocationFsxWindows,
    });
}
catch (ApiException<DescribeLocationFsxWindowsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationFsxWindowsOperationRequest](src/AmazonDatasync/Requests/LocationFsxWindow/DescribeLocationFsxWindowsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationFsxWindowsError](src/AmazonDatasync/Errors/DescribeLocationFsxWindowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationFsxWindows(UpdateLocationFsxWindowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Amazon FSx for Windows File Server transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with FSx for Windows File Server.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationFsxWindow.UpdateLocationFsxWindows(new UpdateLocationFsxWindowsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationFsxWindows.FmrsServiceUpdateLocationFsxWindows,
    });
}
catch (ApiException<UpdateLocationFsxWindowsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationFsxWindowsOperationRequest](src/AmazonDatasync/Requests/LocationFsxWindow/UpdateLocationFsxWindowsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationFsxWindowsError](src/AmazonDatasync/Errors/UpdateLocationFsxWindowsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationHdf

> Source: [LocationHdf](src/AmazonDatasync/Api/LocationHdf.cs)

<details>
<summary><code>Task CreateLocationHdfs(CreateLocationHdfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for a Hadoop Distributed File System (HDFS). DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you understand how DataSync accesses HDFS clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationHdf.CreateLocationHdfs(new CreateLocationHdfsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationHdfApi.FmrsServiceCreateLocationHdfs,
    });
}
catch (ApiException<CreateLocationHdfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationHdfsOperationRequest](src/AmazonDatasync/Requests/LocationHdf/CreateLocationHdfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationHdfsError](src/AmazonDatasync/Errors/CreateLocationHdfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationHdfs(DescribeLocationHdfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for a Hadoop Distributed File System (HDFS) is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationHdf.DescribeLocationHdfs(new DescribeLocationHdfsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationHdfs.FmrsServiceDescribeLocationHdfs,
    });
}
catch (ApiException<DescribeLocationHdfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationHdfsOperationRequest](src/AmazonDatasync/Requests/LocationHdf/DescribeLocationHdfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationHdfsError](src/AmazonDatasync/Errors/DescribeLocationHdfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationHdfs(UpdateLocationHdfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Hadoop Distributed File System (HDFS) transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with an HDFS cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationHdf.UpdateLocationHdfs(new UpdateLocationHdfsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationHdfs.FmrsServiceUpdateLocationHdfs,
    });
}
catch (ApiException<UpdateLocationHdfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationHdfsOperationRequest](src/AmazonDatasync/Requests/LocationHdf/UpdateLocationHdfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationHdfsError](src/AmazonDatasync/Errors/UpdateLocationHdfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationNf

> Source: [LocationNf](src/AmazonDatasync/Api/LocationNf.cs)

<details>
<summary><code>Task CreateLocationNfs(CreateLocationNfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for a Network File System (NFS) file server. DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you understand how DataSync accesses NFS file servers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationNf.CreateLocationNfs(new CreateLocationNfsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationNfApi.FmrsServiceCreateLocationNfs,
    });
}
catch (ApiException<CreateLocationNfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationNfsOperationRequest](src/AmazonDatasync/Requests/LocationNf/CreateLocationNfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationNfsError](src/AmazonDatasync/Errors/CreateLocationNfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationNfs(DescribeLocationNfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for a Network File System (NFS) file server is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationNf.DescribeLocationNfs(new DescribeLocationNfsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationNfs.FmrsServiceDescribeLocationNfs,
    });
}
catch (ApiException<DescribeLocationNfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationNfsOperationRequest](src/AmazonDatasync/Requests/LocationNf/DescribeLocationNfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationNfsError](src/AmazonDatasync/Errors/DescribeLocationNfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationNfs(UpdateLocationNfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Network File System (NFS) transfer location that you're using with DataSync. For more information, see Configuring transfers with an NFS file server.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationNf.UpdateLocationNfs(new UpdateLocationNfsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationNfs.FmrsServiceUpdateLocationNfs,
    });
}
catch (ApiException<UpdateLocationNfsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationNfsOperationRequest](src/AmazonDatasync/Requests/LocationNf/UpdateLocationNfsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationNfsError](src/AmazonDatasync/Errors/UpdateLocationNfsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationObjectStorage

> Source: [LocationObjectStorage](src/AmazonDatasync/Api/LocationObjectStorage.cs)

<details>
<summary><code>Task CreateLocationObjectStorage(CreateLocationObjectStorageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for an object storage system. DataSync can use this location as a source or destination for transferring data. You can make transfers with or without a DataSync agent. Before you begin, make sure that you understand the prerequisites for DataSync to work with object storage systems.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationObjectStorage.CreateLocationObjectStorage(new CreateLocationObjectStorageOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationObjectStorageApi.FmrsServiceCreateLocationObjectStorage,
    });
}
catch (ApiException<CreateLocationObjectStorageError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationObjectStorageOperationRequest](src/AmazonDatasync/Requests/LocationObjectStorage/CreateLocationObjectStorageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationObjectStorageError](src/AmazonDatasync/Errors/CreateLocationObjectStorageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationObjectStorage(DescribeLocationObjectStorageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for an object storage system is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationObjectStorage.DescribeLocationObjectStorage(new DescribeLocationObjectStorageOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationObjectStorage.FmrsServiceDescribeLocationObjectStorage,
    });
}
catch (ApiException<DescribeLocationObjectStorageError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationObjectStorageOperationRequest](src/AmazonDatasync/Requests/LocationObjectStorage/DescribeLocationObjectStorageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationObjectStorageError](src/AmazonDatasync/Errors/DescribeLocationObjectStorageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationObjectStorage(UpdateLocationObjectStorageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the object storage transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with an object storage system.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationObjectStorage.UpdateLocationObjectStorage(new UpdateLocationObjectStorageOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationObjectStorage.FmrsServiceUpdateLocationObjectStorage,
    });
}
catch (ApiException<UpdateLocationObjectStorageError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationObjectStorageOperationRequest](src/AmazonDatasync/Requests/LocationObjectStorage/UpdateLocationObjectStorageOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationObjectStorageError](src/AmazonDatasync/Errors/UpdateLocationObjectStorageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LocationSmb

> Source: [LocationSmb](src/AmazonDatasync/Api/LocationSmb.cs)

<details>
<summary><code>Task CreateLocationSmb(CreateLocationSmbOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a transfer location for a Server Message Block (SMB) file server. DataSync can use this location as a source or destination for transferring data. Before you begin, make sure that you understand how DataSync accesses SMB file servers. For more information, see Providing DataSync access to SMB file servers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationSmb.CreateLocationSmb(new CreateLocationSmbOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncLocationSmbApi.FmrsServiceCreateLocationSmb,
    });
}
catch (ApiException<CreateLocationSmbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLocationSmbOperationRequest](src/AmazonDatasync/Requests/LocationSmb/CreateLocationSmbOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CreateLocationSmbError](src/AmazonDatasync/Errors/CreateLocationSmbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationSmb(DescribeLocationSmbOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for a Server Message Block (SMB) file server is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationSmb.DescribeLocationSmb(new DescribeLocationSmbOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLocationSmb.FmrsServiceDescribeLocationSmb,
    });
}
catch (ApiException<DescribeLocationSmbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationSmbOperationRequest](src/AmazonDatasync/Requests/LocationSmb/DescribeLocationSmbOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationSmbError](src/AmazonDatasync/Errors/DescribeLocationSmbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationSmb(UpdateLocationSmbOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Server Message Block (SMB) transfer location that you're using with DataSync. For more information, see Configuring DataSync transfers with an SMB file server.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LocationSmb.UpdateLocationSmb(new UpdateLocationSmbOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationSmb.FmrsServiceUpdateLocationSmb,
    });
}
catch (ApiException<UpdateLocationSmbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationSmbOperationRequest](src/AmazonDatasync/Requests/LocationSmb/UpdateLocationSmbOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationSmbError](src/AmazonDatasync/Errors/UpdateLocationSmbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDatasync/Api/Operations.cs)

<details>
<summary><code>Task DeleteLocation(DeleteLocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a transfer location resource from DataSync.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteLocation(new DeleteLocationOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLocation.FmrsServiceDeleteLocation,
    });
}
catch (ApiException<DeleteLocationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLocationOperationRequest](src/AmazonDatasync/Requests/Operations/DeleteLocationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DeleteLocationError](src/AmazonDatasync/Errors/DeleteLocationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTask(DeleteTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a transfer task resource from DataSync.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteTask(new DeleteTaskOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteTask.FmrsServiceDeleteTask,
    });
}
catch (ApiException<DeleteTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTaskOperationRequest](src/AmazonDatasync/Requests/Operations/DeleteTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DeleteTaskError](src/AmazonDatasync/Errors/DeleteTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLocationS3(DescribeLocationS3OperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details about how an DataSync transfer location for an S3 bucket is configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeLocationS3(new DescribeLocationS3OperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncOperationsApi.FmrsServiceDescribeLocationS3,
    });
}
catch (ApiException<DescribeLocationS3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLocationS3OperationRequest](src/AmazonDatasync/Requests/Operations/DescribeLocationS3OperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeLocationS3Error](src/AmazonDatasync/Errors/DescribeLocationS3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLocations(ListLocationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of source and destination locations. If you have more locations than are returned in a response (that is, the response returns only a truncated list of your agents), the response contains a token that you can specify in your next request to fetch the next page of locations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListLocations(new ListLocationsOperationRequest
    {
        XAmzTarget = XAmzTargetListLocations.FmrsServiceListLocations,
    });
}
catch (ApiException<ListLocationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLocationsOperationRequest](src/AmazonDatasync/Requests/Operations/ListLocationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[ListLocationsError](src/AmazonDatasync/Errors/ListLocationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all the tags associated with an Amazon Web Services resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.FmrsServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonDatasync/Requests/Operations/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonDatasync/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies a tag to an Amazon Web Services resource. Tags are key-value pairs that can help you manage, filter, and search for your resources. These include DataSync resources, such as locations, tasks, and task executions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.FmrsServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonDatasync/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonDatasync/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from an Amazon Web Services resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.FmrsServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonDatasync/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonDatasync/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLocationS3(UpdateLocationS3OperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the following configuration parameters of the Amazon S3 transfer location that you're using with DataSync. Before you begin, make sure that you read the following topics: Storage class considerations with Amazon S3 locations Evaluating S3 request costs when using DataSync

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateLocationS3(new UpdateLocationS3OperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLocationS3.FmrsServiceUpdateLocationS3,
    });
}
catch (ApiException<UpdateLocationS3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLocationS3OperationRequest](src/AmazonDatasync/Requests/Operations/UpdateLocationS3OperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateLocationS3Error](src/AmazonDatasync/Errors/UpdateLocationS3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTask(UpdateTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of a task, which defines where and how DataSync transfers your data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateTask(new UpdateTaskOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTask.FmrsServiceUpdateTask,
    });
}
catch (ApiException<UpdateTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTaskOperationRequest](src/AmazonDatasync/Requests/Operations/UpdateTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateTaskError](src/AmazonDatasync/Errors/UpdateTaskError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TaskExecution

> Source: [TaskExecution](src/AmazonDatasync/Api/TaskExecution.cs)

<details>
<summary><code>Task CancelTaskExecution(CancelTaskExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an DataSync task execution that's in progress. The transfer of some files are abruptly interrupted. File contents that're transferred to the destination might be incomplete or inconsistent with the source files. However, if you start a new task execution using the same task and allow it to finish, file content on the destination will be complete and consistent. This applies to other unexpected failures that interrupt a task execution. In all of these cases, DataSync successfully completes the transfer when you start the next task execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskExecution.CancelTaskExecution(new CancelTaskExecutionOperationRequest
    {
        XAmzTarget = XAmzTargetAwsDataSyncTaskExecutionApi.FmrsServiceCancelTaskExecution,
    });
}
catch (ApiException<CancelTaskExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelTaskExecutionOperationRequest](src/AmazonDatasync/Requests/TaskExecution/CancelTaskExecutionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[CancelTaskExecutionError](src/AmazonDatasync/Errors/CancelTaskExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTaskExecution(DescribeTaskExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides information about an execution of your DataSync task. You can use this operation to help monitor the progress of an ongoing data transfer or check the results of the transfer. Some DescribeTaskExecution response elements are only relevant to a specific task mode. For information, see Understanding task mode differences and Understanding data transfer performance counters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskExecution.DescribeTaskExecution(new DescribeTaskExecutionOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTaskExecution.FmrsServiceDescribeTaskExecution,
    });
}
catch (ApiException<DescribeTaskExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTaskExecutionOperationRequest](src/AmazonDatasync/Requests/TaskExecution/DescribeTaskExecutionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[DescribeTaskExecutionError](src/AmazonDatasync/Errors/DescribeTaskExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTaskExecutions(ListTaskExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of executions for an DataSync transfer task.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskExecution.ListTaskExecutions(new ListTaskExecutionsOperationRequest
    {
        XAmzTarget = XAmzTargetListTaskExecutions.FmrsServiceListTaskExecutions,
    });
}
catch (ApiException<ListTaskExecutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTaskExecutionsOperationRequest](src/AmazonDatasync/Requests/TaskExecution/ListTaskExecutionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[ListTaskExecutionsError](src/AmazonDatasync/Errors/ListTaskExecutionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartTaskExecution2(StartTaskExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an DataSync transfer task. For each task, you can only run one task execution at a time. There are several steps to a task execution. For more information, see Task execution statuses. If you're planning to transfer data to or from an Amazon S3 location, review how DataSync can affect your S3 request charges and the DataSync pricing page before you begin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskExecution.StartTaskExecution2(new StartTaskExecution2Request
    {
        XAmzTarget = XAmzTargetStartTaskExecution.FmrsServiceStartTaskExecution,
    });
}
catch (ApiException<StartTaskExecution2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartTaskExecution2Request](src/AmazonDatasync/Requests/TaskExecution/StartTaskExecution2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[StartTaskExecution2Error](src/AmazonDatasync/Errors/StartTaskExecution2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTaskExecution(UpdateTaskExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of a running DataSync task execution. Currently, the only Option that you can modify with UpdateTaskExecution is BytesPerSecond , which throttles bandwidth for a running or queued task execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskExecution.UpdateTaskExecution(new UpdateTaskExecutionOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTaskExecution.FmrsServiceUpdateTaskExecution,
    });
}
catch (ApiException<UpdateTaskExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTaskExecutionOperationRequest](src/AmazonDatasync/Requests/TaskExecution/UpdateTaskExecutionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonDatasync/Core/Exceptions/ApiException.cs)&lt;[UpdateTaskExecutionError](src/AmazonDatasync/Errors/UpdateTaskExecutionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>


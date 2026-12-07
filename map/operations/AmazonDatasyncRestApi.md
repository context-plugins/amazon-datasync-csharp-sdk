<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonDatasyncRestApi — operations

Accessor: `client.AmazonDatasyncRestApi` · Source: `src/AmazonDatasync/Api/AmazonDatasyncRestApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAgent2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAgent2(CreateAgent2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAgent2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAgent2Request` | `src/AmazonDatasync/Requests/AmazonDatasyncRestApi/CreateAgent2Request.cs` |
| `XAmzTargetCreateAgent` | `src/AmazonDatasync/Models/Enums/XAmzTargetCreateAgent.cs` |
| `CreateAgent2Error` | `src/AmazonDatasync/Errors/CreateAgent2Error.cs` |

### CreateLocationS3

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationS3(CreateLocationS3OperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationS3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationS3OperationRequest` | `src/AmazonDatasync/Requests/AmazonDatasyncRestApi/CreateLocationS3OperationRequest.cs` |
| `XAmzTargetCreateLocationS3` | `src/AmazonDatasync/Models/Enums/XAmzTargetCreateLocationS3.cs` |
| `CreateLocationS3Error` | `src/AmazonDatasync/Errors/CreateLocationS3Error.cs` |

### CreateTask

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTask(CreateTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTaskOperationRequest` | `src/AmazonDatasync/Requests/AmazonDatasyncRestApi/CreateTaskOperationRequest.cs` |
| `XAmzTargetCreateTask` | `src/AmazonDatasync/Models/Enums/XAmzTargetCreateTask.cs` |
| `CreateTaskError` | `src/AmazonDatasync/Errors/CreateTaskError.cs` |

### DescribeTask

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTask(DescribeTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTaskOperationRequest` | `src/AmazonDatasync/Requests/AmazonDatasyncRestApi/DescribeTaskOperationRequest.cs` |
| `XAmzTargetDescribeTask` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeTask.cs` |
| `DescribeTaskError` | `src/AmazonDatasync/Errors/DescribeTaskError.cs` |

### ListTasks

- **Auth**: `options.Sigv4`
- **Signature**: `ListTasks(ListTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTasksOperationRequest` | `src/AmazonDatasync/Requests/AmazonDatasyncRestApi/ListTasksOperationRequest.cs` |
| `XAmzTargetListTasks` | `src/AmazonDatasync/Models/Enums/XAmzTargetListTasks.cs` |
| `ListTasksError` | `src/AmazonDatasync/Errors/ListTasksError.cs` |

### StartTaskExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StartTaskExecution(StartTaskExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartTaskExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartTaskExecutionOperationRequest` | `src/AmazonDatasync/Requests/AmazonDatasyncRestApi/StartTaskExecutionOperationRequest.cs` |
| `XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi.cs` |
| `StartTaskExecutionError` | `src/AmazonDatasync/Errors/StartTaskExecutionError.cs` |


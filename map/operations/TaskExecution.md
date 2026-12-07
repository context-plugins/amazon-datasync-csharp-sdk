<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskExecution — operations

Accessor: `client.TaskExecution` · Source: `src/AmazonDatasync/Api/TaskExecution.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelTaskExecution

- **Auth**: `options.Sigv4`
- **Signature**: `CancelTaskExecution(CancelTaskExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelTaskExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelTaskExecutionOperationRequest` | `src/AmazonDatasync/Requests/TaskExecution/CancelTaskExecutionOperationRequest.cs` |
| `XAmzTargetAwsDataSyncTaskExecutionApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncTaskExecutionApi.cs` |
| `CancelTaskExecutionError` | `src/AmazonDatasync/Errors/CancelTaskExecutionError.cs` |

### DescribeTaskExecution

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTaskExecution(DescribeTaskExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTaskExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTaskExecutionOperationRequest` | `src/AmazonDatasync/Requests/TaskExecution/DescribeTaskExecutionOperationRequest.cs` |
| `XAmzTargetDescribeTaskExecution` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeTaskExecution.cs` |
| `DescribeTaskExecutionError` | `src/AmazonDatasync/Errors/DescribeTaskExecutionError.cs` |

### ListTaskExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListTaskExecutions(ListTaskExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTaskExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTaskExecutionsOperationRequest` | `src/AmazonDatasync/Requests/TaskExecution/ListTaskExecutionsOperationRequest.cs` |
| `XAmzTargetListTaskExecutions` | `src/AmazonDatasync/Models/Enums/XAmzTargetListTaskExecutions.cs` |
| `ListTaskExecutionsError` | `src/AmazonDatasync/Errors/ListTaskExecutionsError.cs` |

### StartTaskExecution2

- **Auth**: `options.Sigv4`
- **Signature**: `StartTaskExecution2(StartTaskExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartTaskExecution2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartTaskExecution2Request` | `src/AmazonDatasync/Requests/TaskExecution/StartTaskExecution2Request.cs` |
| `XAmzTargetStartTaskExecution` | `src/AmazonDatasync/Models/Enums/XAmzTargetStartTaskExecution.cs` |
| `StartTaskExecution2Error` | `src/AmazonDatasync/Errors/StartTaskExecution2Error.cs` |

### UpdateTaskExecution

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTaskExecution(UpdateTaskExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTaskExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskExecutionOperationRequest` | `src/AmazonDatasync/Requests/TaskExecution/UpdateTaskExecutionOperationRequest.cs` |
| `XAmzTargetUpdateTaskExecution` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateTaskExecution.cs` |
| `UpdateTaskExecutionError` | `src/AmazonDatasync/Errors/UpdateTaskExecutionError.cs` |


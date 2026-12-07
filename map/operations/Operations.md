<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDatasync/Api/Operations.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteLocation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLocation(DeleteLocationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLocationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLocationOperationRequest` | `src/AmazonDatasync/Requests/Operations/DeleteLocationOperationRequest.cs` |
| `XAmzTargetDeleteLocation` | `src/AmazonDatasync/Models/Enums/XAmzTargetDeleteLocation.cs` |
| `DeleteLocationError` | `src/AmazonDatasync/Errors/DeleteLocationError.cs` |

### DeleteTask

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTask(DeleteTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTaskOperationRequest` | `src/AmazonDatasync/Requests/Operations/DeleteTaskOperationRequest.cs` |
| `XAmzTargetDeleteTask` | `src/AmazonDatasync/Models/Enums/XAmzTargetDeleteTask.cs` |
| `DeleteTaskError` | `src/AmazonDatasync/Errors/DeleteTaskError.cs` |

### DescribeLocationS3

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationS3(DescribeLocationS3OperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationS3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationS3OperationRequest` | `src/AmazonDatasync/Requests/Operations/DescribeLocationS3OperationRequest.cs` |
| `XAmzTargetAwsDataSyncOperationsApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncOperationsApi.cs` |
| `DescribeLocationS3Error` | `src/AmazonDatasync/Errors/DescribeLocationS3Error.cs` |

### ListLocations

- **Auth**: `options.Sigv4`
- **Signature**: `ListLocations(ListLocationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListLocationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLocationsOperationRequest` | `src/AmazonDatasync/Requests/Operations/ListLocationsOperationRequest.cs` |
| `XAmzTargetListLocations` | `src/AmazonDatasync/Models/Enums/XAmzTargetListLocations.cs` |
| `ListLocationsError` | `src/AmazonDatasync/Errors/ListLocationsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonDatasync/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonDatasync/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonDatasync/Errors/ListTagsForResourceError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonDatasync/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonDatasync/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonDatasync/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonDatasync/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonDatasync/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonDatasync/Errors/UntagResourceError.cs` |

### UpdateLocationS3

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationS3(UpdateLocationS3OperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationS3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationS3OperationRequest` | `src/AmazonDatasync/Requests/Operations/UpdateLocationS3OperationRequest.cs` |
| `XAmzTargetUpdateLocationS3` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationS3.cs` |
| `UpdateLocationS3Error` | `src/AmazonDatasync/Errors/UpdateLocationS3Error.cs` |

### UpdateTask

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTask(UpdateTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskOperationRequest` | `src/AmazonDatasync/Requests/Operations/UpdateTaskOperationRequest.cs` |
| `XAmzTargetUpdateTask` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateTask.cs` |
| `UpdateTaskError` | `src/AmazonDatasync/Errors/UpdateTaskError.cs` |


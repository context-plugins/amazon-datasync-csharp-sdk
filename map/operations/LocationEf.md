<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationEf — operations

Accessor: `client.LocationEf` · Source: `src/AmazonDatasync/Api/LocationEf.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationEfs

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationEfs(CreateLocationEfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationEfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationEfsOperationRequest` | `src/AmazonDatasync/Requests/LocationEf/CreateLocationEfsOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationEfApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationEfApi.cs` |
| `CreateLocationEfsError` | `src/AmazonDatasync/Errors/CreateLocationEfsError.cs` |

### DescribeLocationEfs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationEfs(DescribeLocationEfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationEfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationEfsOperationRequest` | `src/AmazonDatasync/Requests/LocationEf/DescribeLocationEfsOperationRequest.cs` |
| `XAmzTargetDescribeLocationEfs` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationEfs.cs` |
| `DescribeLocationEfsError` | `src/AmazonDatasync/Errors/DescribeLocationEfsError.cs` |

### UpdateLocationEfs

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationEfs(UpdateLocationEfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationEfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationEfsOperationRequest` | `src/AmazonDatasync/Requests/LocationEf/UpdateLocationEfsOperationRequest.cs` |
| `XAmzTargetUpdateLocationEfs` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationEfs.cs` |
| `UpdateLocationEfsError` | `src/AmazonDatasync/Errors/UpdateLocationEfsError.cs` |


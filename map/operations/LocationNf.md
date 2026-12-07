<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationNf — operations

Accessor: `client.LocationNf` · Source: `src/AmazonDatasync/Api/LocationNf.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationNfs

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationNfs(CreateLocationNfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationNfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationNfsOperationRequest` | `src/AmazonDatasync/Requests/LocationNf/CreateLocationNfsOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationNfApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationNfApi.cs` |
| `CreateLocationNfsError` | `src/AmazonDatasync/Errors/CreateLocationNfsError.cs` |

### DescribeLocationNfs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationNfs(DescribeLocationNfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationNfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationNfsOperationRequest` | `src/AmazonDatasync/Requests/LocationNf/DescribeLocationNfsOperationRequest.cs` |
| `XAmzTargetDescribeLocationNfs` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationNfs.cs` |
| `DescribeLocationNfsError` | `src/AmazonDatasync/Errors/DescribeLocationNfsError.cs` |

### UpdateLocationNfs

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationNfs(UpdateLocationNfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationNfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationNfsOperationRequest` | `src/AmazonDatasync/Requests/LocationNf/UpdateLocationNfsOperationRequest.cs` |
| `XAmzTargetUpdateLocationNfs` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationNfs.cs` |
| `UpdateLocationNfsError` | `src/AmazonDatasync/Errors/UpdateLocationNfsError.cs` |


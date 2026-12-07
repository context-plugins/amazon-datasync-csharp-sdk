<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationFsxOpenZf — operations

Accessor: `client.LocationFsxOpenZf` · Source: `src/AmazonDatasync/Api/LocationFsxOpenZf.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationFsxOpenZfs

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationFsxOpenZfs(CreateLocationFsxOpenZfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationFsxOpenZfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationFsxOpenZfsOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxOpenZf/CreateLocationFsxOpenZfsOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationFsxOpenZfApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationFsxOpenZfApi.cs` |
| `CreateLocationFsxOpenZfsError` | `src/AmazonDatasync/Errors/CreateLocationFsxOpenZfsError.cs` |

### DescribeLocationFsxOpenZfs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationFsxOpenZfs(DescribeLocationFsxOpenZfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationFsxOpenZfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationFsxOpenZfsOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxOpenZf/DescribeLocationFsxOpenZfsOperationRequest.cs` |
| `XAmzTargetDescribeLocationFsxOpenZfs` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationFsxOpenZfs.cs` |
| `DescribeLocationFsxOpenZfsError` | `src/AmazonDatasync/Errors/DescribeLocationFsxOpenZfsError.cs` |

### UpdateLocationFsxOpenZfs

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationFsxOpenZfs(UpdateLocationFsxOpenZfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationFsxOpenZfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationFsxOpenZfsOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxOpenZf/UpdateLocationFsxOpenZfsOperationRequest.cs` |
| `XAmzTargetUpdateLocationFsxOpenZfs` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationFsxOpenZfs.cs` |
| `UpdateLocationFsxOpenZfsError` | `src/AmazonDatasync/Errors/UpdateLocationFsxOpenZfsError.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationFsxLustre — operations

Accessor: `client.LocationFsxLustre` · Source: `src/AmazonDatasync/Api/LocationFsxLustre.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationFsxLustre

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationFsxLustre(CreateLocationFsxLustreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationFsxLustreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationFsxLustreOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxLustre/CreateLocationFsxLustreOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationFsxLustreApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationFsxLustreApi.cs` |
| `CreateLocationFsxLustreError` | `src/AmazonDatasync/Errors/CreateLocationFsxLustreError.cs` |

### DescribeLocationFsxLustre

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationFsxLustre(DescribeLocationFsxLustreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationFsxLustreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationFsxLustreOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxLustre/DescribeLocationFsxLustreOperationRequest.cs` |
| `XAmzTargetDescribeLocationFsxLustre` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationFsxLustre.cs` |
| `DescribeLocationFsxLustreError` | `src/AmazonDatasync/Errors/DescribeLocationFsxLustreError.cs` |

### UpdateLocationFsxLustre

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationFsxLustre(UpdateLocationFsxLustreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationFsxLustreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationFsxLustreOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxLustre/UpdateLocationFsxLustreOperationRequest.cs` |
| `XAmzTargetUpdateLocationFsxLustre` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationFsxLustre.cs` |
| `UpdateLocationFsxLustreError` | `src/AmazonDatasync/Errors/UpdateLocationFsxLustreError.cs` |


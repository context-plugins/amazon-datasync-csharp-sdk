<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationFsxOntap — operations

Accessor: `client.LocationFsxOntap` · Source: `src/AmazonDatasync/Api/LocationFsxOntap.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationFsxOntap

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationFsxOntap(CreateLocationFsxOntapOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationFsxOntapError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationFsxOntapOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxOntap/CreateLocationFsxOntapOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationFsxOntapApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationFsxOntapApi.cs` |
| `CreateLocationFsxOntapError` | `src/AmazonDatasync/Errors/CreateLocationFsxOntapError.cs` |

### DescribeLocationFsxOntap

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationFsxOntap(DescribeLocationFsxOntapOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationFsxOntapError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationFsxOntapOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxOntap/DescribeLocationFsxOntapOperationRequest.cs` |
| `XAmzTargetDescribeLocationFsxOntap` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationFsxOntap.cs` |
| `DescribeLocationFsxOntapError` | `src/AmazonDatasync/Errors/DescribeLocationFsxOntapError.cs` |

### UpdateLocationFsxOntap

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationFsxOntap(UpdateLocationFsxOntapOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationFsxOntapError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationFsxOntapOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxOntap/UpdateLocationFsxOntapOperationRequest.cs` |
| `XAmzTargetUpdateLocationFsxOntap` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationFsxOntap.cs` |
| `UpdateLocationFsxOntapError` | `src/AmazonDatasync/Errors/UpdateLocationFsxOntapError.cs` |


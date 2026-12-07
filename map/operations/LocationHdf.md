<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationHdf — operations

Accessor: `client.LocationHdf` · Source: `src/AmazonDatasync/Api/LocationHdf.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationHdfs

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationHdfs(CreateLocationHdfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationHdfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationHdfsOperationRequest` | `src/AmazonDatasync/Requests/LocationHdf/CreateLocationHdfsOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationHdfApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationHdfApi.cs` |
| `CreateLocationHdfsError` | `src/AmazonDatasync/Errors/CreateLocationHdfsError.cs` |

### DescribeLocationHdfs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationHdfs(DescribeLocationHdfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationHdfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationHdfsOperationRequest` | `src/AmazonDatasync/Requests/LocationHdf/DescribeLocationHdfsOperationRequest.cs` |
| `XAmzTargetDescribeLocationHdfs` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationHdfs.cs` |
| `DescribeLocationHdfsError` | `src/AmazonDatasync/Errors/DescribeLocationHdfsError.cs` |

### UpdateLocationHdfs

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationHdfs(UpdateLocationHdfsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationHdfsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationHdfsOperationRequest` | `src/AmazonDatasync/Requests/LocationHdf/UpdateLocationHdfsOperationRequest.cs` |
| `XAmzTargetUpdateLocationHdfs` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationHdfs.cs` |
| `UpdateLocationHdfsError` | `src/AmazonDatasync/Errors/UpdateLocationHdfsError.cs` |


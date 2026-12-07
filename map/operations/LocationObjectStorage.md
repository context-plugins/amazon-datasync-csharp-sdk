<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationObjectStorage — operations

Accessor: `client.LocationObjectStorage` · Source: `src/AmazonDatasync/Api/LocationObjectStorage.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationObjectStorage

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationObjectStorage(CreateLocationObjectStorageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationObjectStorageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationObjectStorageOperationRequest` | `src/AmazonDatasync/Requests/LocationObjectStorage/CreateLocationObjectStorageOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationObjectStorageApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationObjectStorageApi.cs` |
| `CreateLocationObjectStorageError` | `src/AmazonDatasync/Errors/CreateLocationObjectStorageError.cs` |

### DescribeLocationObjectStorage

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationObjectStorage(DescribeLocationObjectStorageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationObjectStorageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationObjectStorageOperationRequest` | `src/AmazonDatasync/Requests/LocationObjectStorage/DescribeLocationObjectStorageOperationRequest.cs` |
| `XAmzTargetDescribeLocationObjectStorage` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationObjectStorage.cs` |
| `DescribeLocationObjectStorageError` | `src/AmazonDatasync/Errors/DescribeLocationObjectStorageError.cs` |

### UpdateLocationObjectStorage

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationObjectStorage(UpdateLocationObjectStorageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationObjectStorageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationObjectStorageOperationRequest` | `src/AmazonDatasync/Requests/LocationObjectStorage/UpdateLocationObjectStorageOperationRequest.cs` |
| `XAmzTargetUpdateLocationObjectStorage` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationObjectStorage.cs` |
| `UpdateLocationObjectStorageError` | `src/AmazonDatasync/Errors/UpdateLocationObjectStorageError.cs` |


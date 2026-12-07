<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationAzureBlob — operations

Accessor: `client.LocationAzureBlob` · Source: `src/AmazonDatasync/Api/LocationAzureBlob.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationAzureBlob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationAzureBlob(CreateLocationAzureBlobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationAzureBlobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationAzureBlobOperationRequest` | `src/AmazonDatasync/Requests/LocationAzureBlob/CreateLocationAzureBlobOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationAzureBlobApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationAzureBlobApi.cs` |
| `CreateLocationAzureBlobError` | `src/AmazonDatasync/Errors/CreateLocationAzureBlobError.cs` |

### DescribeLocationAzureBlob

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationAzureBlob(DescribeLocationAzureBlobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationAzureBlobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationAzureBlobOperationRequest` | `src/AmazonDatasync/Requests/LocationAzureBlob/DescribeLocationAzureBlobOperationRequest.cs` |
| `XAmzTargetDescribeLocationAzureBlob` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationAzureBlob.cs` |
| `DescribeLocationAzureBlobError` | `src/AmazonDatasync/Errors/DescribeLocationAzureBlobError.cs` |

### UpdateLocationAzureBlob

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationAzureBlob(UpdateLocationAzureBlobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationAzureBlobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationAzureBlobOperationRequest` | `src/AmazonDatasync/Requests/LocationAzureBlob/UpdateLocationAzureBlobOperationRequest.cs` |
| `XAmzTargetUpdateLocationAzureBlob` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationAzureBlob.cs` |
| `UpdateLocationAzureBlobError` | `src/AmazonDatasync/Errors/UpdateLocationAzureBlobError.cs` |


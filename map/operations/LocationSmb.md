<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationSmb — operations

Accessor: `client.LocationSmb` · Source: `src/AmazonDatasync/Api/LocationSmb.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationSmb

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationSmb(CreateLocationSmbOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationSmbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationSmbOperationRequest` | `src/AmazonDatasync/Requests/LocationSmb/CreateLocationSmbOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationSmbApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationSmbApi.cs` |
| `CreateLocationSmbError` | `src/AmazonDatasync/Errors/CreateLocationSmbError.cs` |

### DescribeLocationSmb

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationSmb(DescribeLocationSmbOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationSmbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationSmbOperationRequest` | `src/AmazonDatasync/Requests/LocationSmb/DescribeLocationSmbOperationRequest.cs` |
| `XAmzTargetDescribeLocationSmb` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationSmb.cs` |
| `DescribeLocationSmbError` | `src/AmazonDatasync/Errors/DescribeLocationSmbError.cs` |

### UpdateLocationSmb

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationSmb(UpdateLocationSmbOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationSmbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationSmbOperationRequest` | `src/AmazonDatasync/Requests/LocationSmb/UpdateLocationSmbOperationRequest.cs` |
| `XAmzTargetUpdateLocationSmb` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationSmb.cs` |
| `UpdateLocationSmbError` | `src/AmazonDatasync/Errors/UpdateLocationSmbError.cs` |


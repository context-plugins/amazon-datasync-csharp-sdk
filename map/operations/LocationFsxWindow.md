<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocationFsxWindow — operations

Accessor: `client.LocationFsxWindow` · Source: `src/AmazonDatasync/Api/LocationFsxWindow.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocationFsxWindows

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocationFsxWindows(CreateLocationFsxWindowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateLocationFsxWindowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLocationFsxWindowsOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxWindow/CreateLocationFsxWindowsOperationRequest.cs` |
| `XAmzTargetAwsDataSyncLocationFsxWindowApi` | `src/AmazonDatasync/Models/Enums/XAmzTargetAwsDataSyncLocationFsxWindowApi.cs` |
| `CreateLocationFsxWindowsError` | `src/AmazonDatasync/Errors/CreateLocationFsxWindowsError.cs` |

### DescribeLocationFsxWindows

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocationFsxWindows(DescribeLocationFsxWindowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeLocationFsxWindowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLocationFsxWindowsOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxWindow/DescribeLocationFsxWindowsOperationRequest.cs` |
| `XAmzTargetDescribeLocationFsxWindows` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeLocationFsxWindows.cs` |
| `DescribeLocationFsxWindowsError` | `src/AmazonDatasync/Errors/DescribeLocationFsxWindowsError.cs` |

### UpdateLocationFsxWindows

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLocationFsxWindows(UpdateLocationFsxWindowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateLocationFsxWindowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLocationFsxWindowsOperationRequest` | `src/AmazonDatasync/Requests/LocationFsxWindow/UpdateLocationFsxWindowsOperationRequest.cs` |
| `XAmzTargetUpdateLocationFsxWindows` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateLocationFsxWindows.cs` |
| `UpdateLocationFsxWindowsError` | `src/AmazonDatasync/Errors/UpdateLocationFsxWindowsError.cs` |


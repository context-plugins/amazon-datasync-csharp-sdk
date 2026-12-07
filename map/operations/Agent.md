<!-- Generated file — do not edit; regenerated with the SDK. -->

# Agent — operations

Accessor: `client.Agent` · Source: `src/AmazonDatasync/Api/Agent.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAgent

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAgent(CreateAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAgentOperationRequest` | `src/AmazonDatasync/Requests/Agent/CreateAgentOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonDatasync/Models/Enums/XAmzTarget.cs` |
| `CreateAgentError` | `src/AmazonDatasync/Errors/CreateAgentError.cs` |

### DeleteAgent

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAgent(DeleteAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAgentOperationRequest` | `src/AmazonDatasync/Requests/Agent/DeleteAgentOperationRequest.cs` |
| `XAmzTargetDeleteAgent` | `src/AmazonDatasync/Models/Enums/XAmzTargetDeleteAgent.cs` |
| `DeleteAgentError` | `src/AmazonDatasync/Errors/DeleteAgentError.cs` |

### DescribeAgent

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAgent(DescribeAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAgentOperationRequest` | `src/AmazonDatasync/Requests/Agent/DescribeAgentOperationRequest.cs` |
| `XAmzTargetDescribeAgent` | `src/AmazonDatasync/Models/Enums/XAmzTargetDescribeAgent.cs` |
| `DescribeAgentError` | `src/AmazonDatasync/Errors/DescribeAgentError.cs` |

### ListAgents

- **Auth**: `options.Sigv4`
- **Signature**: `ListAgents(ListAgentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAgentsOperationRequest` | `src/AmazonDatasync/Requests/Agent/ListAgentsOperationRequest.cs` |
| `XAmzTargetListAgents` | `src/AmazonDatasync/Models/Enums/XAmzTargetListAgents.cs` |
| `ListAgentsError` | `src/AmazonDatasync/Errors/ListAgentsError.cs` |

### UpdateAgent

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAgent(UpdateAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAgentOperationRequest` | `src/AmazonDatasync/Requests/Agent/UpdateAgentOperationRequest.cs` |
| `XAmzTargetUpdateAgent` | `src/AmazonDatasync/Models/Enums/XAmzTargetUpdateAgent.cs` |
| `UpdateAgentError` | `src/AmazonDatasync/Errors/UpdateAgentError.cs` |


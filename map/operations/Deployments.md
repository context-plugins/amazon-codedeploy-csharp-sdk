<!-- Generated file — do not edit; regenerated with the SDK. -->

# Deployments — operations

Accessor: `client.Deployments` · Source: `src/AmazonCodedeploy/Api/Deployments.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetDeployments2

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetDeployments2(BatchGetDeployments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetDeployments2Error>> BatchGetDeployments2AsResult(BatchGetDeployments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetDeployments2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetDeployments2Request` | `src/AmazonCodedeploy/Requests/Deployments/BatchGetDeployments2Request.cs` |
| `XAmzTargetBatchGetDeployments` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetBatchGetDeployments.cs` |
| `BatchGetDeployments2Error` | `src/AmazonCodedeploy/Errors/BatchGetDeployments2Error.cs` |

### CreateDeployment2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeployment2(CreateDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDeployment2Error>> CreateDeployment2AsResult(CreateDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeployment2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeployment2Request` | `src/AmazonCodedeploy/Requests/Deployments/CreateDeployment2Request.cs` |
| `XAmzTargetCreateDeployment` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetCreateDeployment.cs` |
| `CreateDeployment2Error` | `src/AmazonCodedeploy/Errors/CreateDeployment2Error.cs` |

### GetDeployment2

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeployment2(GetDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeployment2Error>> GetDeployment2AsResult(GetDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeployment2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeployment2Request` | `src/AmazonCodedeploy/Requests/Deployments/GetDeployment2Request.cs` |
| `XAmzTargetGetDeployment` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetDeployment.cs` |
| `GetDeployment2Error` | `src/AmazonCodedeploy/Errors/GetDeployment2Error.cs` |

### ListDeployments2

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeployments2(ListDeployments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDeployments2Error>> ListDeployments2AsResult(ListDeployments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeployments2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeployments2Request` | `src/AmazonCodedeploy/Requests/Deployments/ListDeployments2Request.cs` |
| `XAmzTargetListDeployments` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListDeployments.cs` |
| `ListDeployments2Error` | `src/AmazonCodedeploy/Errors/ListDeployments2Error.cs` |

### StopDeployment2

- **Auth**: `options.Sigv4`
- **Signature**: `StopDeployment2(StopDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopDeployment2Error>> StopDeployment2AsResult(StopDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopDeployment2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDeployment2Request` | `src/AmazonCodedeploy/Requests/Deployments/StopDeployment2Request.cs` |
| `XAmzTargetStopDeployment` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetStopDeployment.cs` |
| `StopDeployment2Error` | `src/AmazonCodedeploy/Errors/StopDeployment2Error.cs` |


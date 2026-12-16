<!-- Generated file — do not edit; regenerated with the SDK. -->

# Applications — operations

Accessor: `client.Applications` · Source: `src/AmazonCodedeploy/Api/Applications.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetApplications

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetApplications(BatchGetApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetApplicationsError>> BatchGetApplicationsAsResult(BatchGetApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetApplicationsRequest` | `src/AmazonCodedeploy/Requests/Applications/BatchGetApplicationsRequest.cs` |
| `XAmzTarget` | `src/AmazonCodedeploy/Models/Enums/XAmzTarget.cs` |
| `BatchGetApplicationsError` | `src/AmazonCodedeploy/Errors/BatchGetApplicationsError.cs` |

### CreateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationRequest` | `src/AmazonCodedeploy/Requests/Applications/CreateApplicationRequest.cs` |
| `XAmzTargetCreateApplication` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetCreateApplication.cs` |
| `CreateApplicationError` | `src/AmazonCodedeploy/Errors/CreateApplicationError.cs` |

### DeleteApplication

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationRequest` | `src/AmazonCodedeploy/Requests/Applications/DeleteApplicationRequest.cs` |
| `XAmzTargetDeleteApplication` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetDeleteApplication.cs` |
| `DeleteApplicationError` | `src/AmazonCodedeploy/Errors/DeleteApplicationError.cs` |

### GetApplication

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetApplicationError>> GetApplicationAsResult(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationRequest` | `src/AmazonCodedeploy/Requests/Applications/GetApplicationRequest.cs` |
| `XAmzTargetGetApplication` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetApplication.cs` |
| `GetApplicationError` | `src/AmazonCodedeploy/Errors/GetApplicationError.cs` |

### ListApplications

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsRequest` | `src/AmazonCodedeploy/Requests/Applications/ListApplicationsRequest.cs` |
| `XAmzTargetListApplications` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListApplications.cs` |
| `ListApplicationsError` | `src/AmazonCodedeploy/Errors/ListApplicationsError.cs` |

### UpdateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationRequest` | `src/AmazonCodedeploy/Requests/Applications/UpdateApplicationRequest.cs` |
| `XAmzTargetUpdateApplication` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetUpdateApplication.cs` |
| `UpdateApplicationError` | `src/AmazonCodedeploy/Errors/UpdateApplicationError.cs` |


<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsCodedeploy — operations

Accessor: `client.AwsCodedeploy` · Source: `src/AmazonCodedeploy/Api/AwsCodedeploy.cs` · 47 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTagsToOnPremisesInstances

- **Auth**: `options.Sigv4`
- **Signature**: `AddTagsToOnPremisesInstances(AddTagsToOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTagsToOnPremisesInstancesError>> AddTagsToOnPremisesInstancesAsResult(AddTagsToOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsToOnPremisesInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsToOnPremisesInstancesRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/AddTagsToOnPremisesInstancesRequest.cs` |
| `XAmzTargetAwsCodeDeployAwsCodedeployApi` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetAwsCodeDeployAwsCodedeployApi.cs` |
| `AddTagsToOnPremisesInstancesError` | `src/AmazonCodedeploy/Errors/AddTagsToOnPremisesInstancesError.cs` |

### BatchGetApplicationRevisions

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetApplicationRevisions(BatchGetApplicationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetApplicationRevisionsError>> BatchGetApplicationRevisionsAsResult(BatchGetApplicationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetApplicationRevisionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetApplicationRevisionsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetApplicationRevisionsRequest.cs` |
| `XAmzTargetBatchGetApplicationRevisions` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetBatchGetApplicationRevisions.cs` |
| `BatchGetApplicationRevisionsError` | `src/AmazonCodedeploy/Errors/BatchGetApplicationRevisionsError.cs` |

### BatchGetApplications2

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetApplications2(BatchGetApplications2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetApplications2Error>> BatchGetApplications2AsResult(BatchGetApplications2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetApplications2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetApplications2Request` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetApplications2Request.cs` |
| `XAmzTargetBatchGetApplications` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetBatchGetApplications.cs` |
| `BatchGetApplications2Error` | `src/AmazonCodedeploy/Errors/BatchGetApplications2Error.cs` |

### BatchGetDeploymentGroups

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetDeploymentGroups(BatchGetDeploymentGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetDeploymentGroupsError>> BatchGetDeploymentGroupsAsResult(BatchGetDeploymentGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetDeploymentGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetDeploymentGroupsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetDeploymentGroupsRequest.cs` |
| `XAmzTargetBatchGetDeploymentGroups` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetBatchGetDeploymentGroups.cs` |
| `BatchGetDeploymentGroupsError` | `src/AmazonCodedeploy/Errors/BatchGetDeploymentGroupsError.cs` |

### BatchGetDeploymentInstances

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetDeploymentInstances(BatchGetDeploymentInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetDeploymentInstancesError>> BatchGetDeploymentInstancesAsResult(BatchGetDeploymentInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetDeploymentInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetDeploymentInstancesRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetDeploymentInstancesRequest.cs` |
| `XAmzTargetBatchGetDeploymentInstances` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetBatchGetDeploymentInstances.cs` |
| `BatchGetDeploymentInstancesError` | `src/AmazonCodedeploy/Errors/BatchGetDeploymentInstancesError.cs` |

### BatchGetDeploymentTargets

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetDeploymentTargets(BatchGetDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetDeploymentTargetsError>> BatchGetDeploymentTargetsAsResult(BatchGetDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetDeploymentTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetDeploymentTargetsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetDeploymentTargetsRequest.cs` |
| `XAmzTargetBatchGetDeploymentTargets` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetBatchGetDeploymentTargets.cs` |
| `BatchGetDeploymentTargetsError` | `src/AmazonCodedeploy/Errors/BatchGetDeploymentTargetsError.cs` |

### BatchGetDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetDeployments(BatchGetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetDeploymentsError>> BatchGetDeploymentsAsResult(BatchGetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetDeploymentsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetDeploymentsRequest.cs` |
| `XAmzTargetBatchGetDeployments` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetBatchGetDeployments.cs` |
| `BatchGetDeploymentsError` | `src/AmazonCodedeploy/Errors/BatchGetDeploymentsError.cs` |

### BatchGetOnPremisesInstances

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetOnPremisesInstances(BatchGetOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetOnPremisesInstancesError>> BatchGetOnPremisesInstancesAsResult(BatchGetOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetOnPremisesInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetOnPremisesInstancesRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetOnPremisesInstancesRequest.cs` |
| `XAmzTargetBatchGetOnPremisesInstances` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetBatchGetOnPremisesInstances.cs` |
| `BatchGetOnPremisesInstancesError` | `src/AmazonCodedeploy/Errors/BatchGetOnPremisesInstancesError.cs` |

### ContinueDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `ContinueDeployment(ContinueDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ContinueDeploymentError>> ContinueDeploymentAsResult(ContinueDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ContinueDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContinueDeploymentRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ContinueDeploymentRequest.cs` |
| `XAmzTargetContinueDeployment` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetContinueDeployment.cs` |
| `ContinueDeploymentError` | `src/AmazonCodedeploy/Errors/ContinueDeploymentError.cs` |

### CreateApplication2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication2(CreateApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateApplication2Error>> CreateApplication2AsResult(CreateApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplication2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplication2Request` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/CreateApplication2Request.cs` |
| `XAmzTargetCreateApplication` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetCreateApplication.cs` |
| `CreateApplication2Error` | `src/AmazonCodedeploy/Errors/CreateApplication2Error.cs` |

### CreateDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeployment(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDeploymentError>> CreateDeploymentAsResult(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeploymentRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/CreateDeploymentRequest.cs` |
| `XAmzTargetCreateDeployment` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetCreateDeployment.cs` |
| `CreateDeploymentError` | `src/AmazonCodedeploy/Errors/CreateDeploymentError.cs` |

### CreateDeploymentConfig

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeploymentConfig(CreateDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDeploymentConfigError>> CreateDeploymentConfigAsResult(CreateDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeploymentConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeploymentConfigRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/CreateDeploymentConfigRequest.cs` |
| `XAmzTargetCreateDeploymentConfig` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetCreateDeploymentConfig.cs` |
| `CreateDeploymentConfigError` | `src/AmazonCodedeploy/Errors/CreateDeploymentConfigError.cs` |

### CreateDeploymentGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeploymentGroup(CreateDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDeploymentGroupError>> CreateDeploymentGroupAsResult(CreateDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeploymentGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeploymentGroupRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/CreateDeploymentGroupRequest.cs` |
| `XAmzTargetCreateDeploymentGroup` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetCreateDeploymentGroup.cs` |
| `CreateDeploymentGroupError` | `src/AmazonCodedeploy/Errors/CreateDeploymentGroupError.cs` |

### DeleteApplication2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication2(DeleteApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteApplication2Error>> DeleteApplication2AsResult(DeleteApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplication2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplication2Request` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteApplication2Request.cs` |
| `XAmzTargetDeleteApplication` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetDeleteApplication.cs` |
| `DeleteApplication2Error` | `src/AmazonCodedeploy/Errors/DeleteApplication2Error.cs` |

### DeleteDeploymentConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeploymentConfig(DeleteDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDeploymentConfigError>> DeleteDeploymentConfigAsResult(DeleteDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeploymentConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeploymentConfigRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteDeploymentConfigRequest.cs` |
| `XAmzTargetDeleteDeploymentConfig` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetDeleteDeploymentConfig.cs` |
| `DeleteDeploymentConfigError` | `src/AmazonCodedeploy/Errors/DeleteDeploymentConfigError.cs` |

### DeleteDeploymentGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeploymentGroup(DeleteDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDeploymentGroupError>> DeleteDeploymentGroupAsResult(DeleteDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeploymentGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeploymentGroupRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteDeploymentGroupRequest.cs` |
| `XAmzTargetDeleteDeploymentGroup` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetDeleteDeploymentGroup.cs` |
| `DeleteDeploymentGroupError` | `src/AmazonCodedeploy/Errors/DeleteDeploymentGroupError.cs` |

### DeleteGitHubAccountToken

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGitHubAccountToken(DeleteGitHubAccountTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteGitHubAccountTokenError>> DeleteGitHubAccountTokenAsResult(DeleteGitHubAccountTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGitHubAccountTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGitHubAccountTokenRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteGitHubAccountTokenRequest.cs` |
| `XAmzTargetDeleteGitHubAccountToken` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetDeleteGitHubAccountToken.cs` |
| `DeleteGitHubAccountTokenError` | `src/AmazonCodedeploy/Errors/DeleteGitHubAccountTokenError.cs` |

### DeleteResourcesByExternalId

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcesByExternalId(DeleteResourcesByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DeleteResourcesByExternalIdAsResult(DeleteResourcesByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteResourcesByExternalIdRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteResourcesByExternalIdRequest.cs` |
| `XAmzTargetDeleteResourcesByExternalId` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetDeleteResourcesByExternalId.cs` |

### DeregisterOnPremisesInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterOnPremisesInstance(DeregisterOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeregisterOnPremisesInstanceError>> DeregisterOnPremisesInstanceAsResult(DeregisterOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterOnPremisesInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterOnPremisesInstanceRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/DeregisterOnPremisesInstanceRequest.cs` |
| `XAmzTargetDeregisterOnPremisesInstance` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetDeregisterOnPremisesInstance.cs` |
| `DeregisterOnPremisesInstanceError` | `src/AmazonCodedeploy/Errors/DeregisterOnPremisesInstanceError.cs` |

### GetApplication2

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplication2(GetApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetApplication2Error>> GetApplication2AsResult(GetApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplication2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplication2Request` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/GetApplication2Request.cs` |
| `XAmzTargetGetApplication` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetApplication.cs` |
| `GetApplication2Error` | `src/AmazonCodedeploy/Errors/GetApplication2Error.cs` |

### GetApplicationRevision

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplicationRevision(GetApplicationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetApplicationRevisionError>> GetApplicationRevisionAsResult(GetApplicationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplicationRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationRevisionRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/GetApplicationRevisionRequest.cs` |
| `XAmzTargetGetApplicationRevision` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetApplicationRevision.cs` |
| `GetApplicationRevisionError` | `src/AmazonCodedeploy/Errors/GetApplicationRevisionError.cs` |

### GetDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeployment(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeploymentError>> GetDeploymentAsResult(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeploymentRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentRequest.cs` |
| `XAmzTargetGetDeployment` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetDeployment.cs` |
| `GetDeploymentError` | `src/AmazonCodedeploy/Errors/GetDeploymentError.cs` |

### GetDeploymentConfig

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeploymentConfig(GetDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeploymentConfigError>> GetDeploymentConfigAsResult(GetDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeploymentConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeploymentConfigRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentConfigRequest.cs` |
| `XAmzTargetGetDeploymentConfig` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetDeploymentConfig.cs` |
| `GetDeploymentConfigError` | `src/AmazonCodedeploy/Errors/GetDeploymentConfigError.cs` |

### GetDeploymentGroup

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeploymentGroup(GetDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeploymentGroupError>> GetDeploymentGroupAsResult(GetDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeploymentGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeploymentGroupRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentGroupRequest.cs` |
| `XAmzTargetGetDeploymentGroup` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetDeploymentGroup.cs` |
| `GetDeploymentGroupError` | `src/AmazonCodedeploy/Errors/GetDeploymentGroupError.cs` |

### GetDeploymentInstance

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeploymentInstance(GetDeploymentInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeploymentInstanceError>> GetDeploymentInstanceAsResult(GetDeploymentInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeploymentInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeploymentInstanceRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentInstanceRequest.cs` |
| `XAmzTargetGetDeploymentInstance` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetDeploymentInstance.cs` |
| `GetDeploymentInstanceError` | `src/AmazonCodedeploy/Errors/GetDeploymentInstanceError.cs` |

### GetDeploymentTarget

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeploymentTarget(GetDeploymentTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeploymentTargetError>> GetDeploymentTargetAsResult(GetDeploymentTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeploymentTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeploymentTargetRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentTargetRequest.cs` |
| `XAmzTargetGetDeploymentTarget` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetDeploymentTarget.cs` |
| `GetDeploymentTargetError` | `src/AmazonCodedeploy/Errors/GetDeploymentTargetError.cs` |

### GetOnPremisesInstance

- **Auth**: `options.Sigv4`
- **Signature**: `GetOnPremisesInstance(GetOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetOnPremisesInstanceError>> GetOnPremisesInstanceAsResult(GetOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOnPremisesInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOnPremisesInstanceRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/GetOnPremisesInstanceRequest.cs` |
| `XAmzTargetGetOnPremisesInstance` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetGetOnPremisesInstance.cs` |
| `GetOnPremisesInstanceError` | `src/AmazonCodedeploy/Errors/GetOnPremisesInstanceError.cs` |

### ListApplicationRevisions

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationRevisions(ListApplicationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListApplicationRevisionsError>> ListApplicationRevisionsAsResult(ListApplicationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationRevisionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationRevisionsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListApplicationRevisionsRequest.cs` |
| `XAmzTargetListApplicationRevisions` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListApplicationRevisions.cs` |
| `ListApplicationRevisionsError` | `src/AmazonCodedeploy/Errors/ListApplicationRevisionsError.cs` |

### ListApplications2

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications2(ListApplications2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListApplications2Error>> ListApplications2AsResult(ListApplications2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplications2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplications2Request` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListApplications2Request.cs` |
| `XAmzTargetListApplications` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListApplications.cs` |
| `ListApplications2Error` | `src/AmazonCodedeploy/Errors/ListApplications2Error.cs` |

### ListDeploymentConfigs

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeploymentConfigs(ListDeploymentConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDeploymentConfigsError>> ListDeploymentConfigsAsResult(ListDeploymentConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeploymentConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeploymentConfigsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentConfigsRequest.cs` |
| `XAmzTargetListDeploymentConfigs` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListDeploymentConfigs.cs` |
| `ListDeploymentConfigsError` | `src/AmazonCodedeploy/Errors/ListDeploymentConfigsError.cs` |

### ListDeploymentGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeploymentGroups(ListDeploymentGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDeploymentGroupsError>> ListDeploymentGroupsAsResult(ListDeploymentGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeploymentGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeploymentGroupsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentGroupsRequest.cs` |
| `XAmzTargetListDeploymentGroups` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListDeploymentGroups.cs` |
| `ListDeploymentGroupsError` | `src/AmazonCodedeploy/Errors/ListDeploymentGroupsError.cs` |

### ListDeploymentInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeploymentInstances(ListDeploymentInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDeploymentInstancesError>> ListDeploymentInstancesAsResult(ListDeploymentInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeploymentInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeploymentInstancesRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentInstancesRequest.cs` |
| `XAmzTargetListDeploymentInstances` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListDeploymentInstances.cs` |
| `ListDeploymentInstancesError` | `src/AmazonCodedeploy/Errors/ListDeploymentInstancesError.cs` |

### ListDeploymentTargets

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeploymentTargets(ListDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDeploymentTargetsError>> ListDeploymentTargetsAsResult(ListDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeploymentTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeploymentTargetsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentTargetsRequest.cs` |
| `XAmzTargetListDeploymentTargets` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListDeploymentTargets.cs` |
| `ListDeploymentTargetsError` | `src/AmazonCodedeploy/Errors/ListDeploymentTargetsError.cs` |

### ListDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeployments(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDeploymentsError>> ListDeploymentsAsResult(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeploymentsRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentsRequest.cs` |
| `XAmzTargetListDeployments` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListDeployments.cs` |
| `ListDeploymentsError` | `src/AmazonCodedeploy/Errors/ListDeploymentsError.cs` |

### ListGitHubAccountTokenNames

- **Auth**: `options.Sigv4`
- **Signature**: `ListGitHubAccountTokenNames(ListGitHubAccountTokenNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListGitHubAccountTokenNamesError>> ListGitHubAccountTokenNamesAsResult(ListGitHubAccountTokenNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGitHubAccountTokenNamesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGitHubAccountTokenNamesRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListGitHubAccountTokenNamesRequest.cs` |
| `XAmzTargetListGitHubAccountTokenNames` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListGitHubAccountTokenNames.cs` |
| `ListGitHubAccountTokenNamesError` | `src/AmazonCodedeploy/Errors/ListGitHubAccountTokenNamesError.cs` |

### ListOnPremisesInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListOnPremisesInstances(ListOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListOnPremisesInstancesError>> ListOnPremisesInstancesAsResult(ListOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOnPremisesInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOnPremisesInstancesRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListOnPremisesInstancesRequest.cs` |
| `XAmzTargetListOnPremisesInstances` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListOnPremisesInstances.cs` |
| `ListOnPremisesInstancesError` | `src/AmazonCodedeploy/Errors/ListOnPremisesInstancesError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/ListTagsForResourceRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonCodedeploy/Errors/ListTagsForResourceError.cs` |

### PutLifecycleEventHookExecutionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `PutLifecycleEventHookExecutionStatus(PutLifecycleEventHookExecutionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutLifecycleEventHookExecutionStatusError>> PutLifecycleEventHookExecutionStatusAsResult(PutLifecycleEventHookExecutionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutLifecycleEventHookExecutionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLifecycleEventHookExecutionStatusRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/PutLifecycleEventHookExecutionStatusRequest.cs` |
| `XAmzTargetPutLifecycleEventHookExecutionStatus` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetPutLifecycleEventHookExecutionStatus.cs` |
| `PutLifecycleEventHookExecutionStatusError` | `src/AmazonCodedeploy/Errors/PutLifecycleEventHookExecutionStatusError.cs` |

### RegisterApplicationRevision

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterApplicationRevision(RegisterApplicationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RegisterApplicationRevisionError>> RegisterApplicationRevisionAsResult(RegisterApplicationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterApplicationRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterApplicationRevisionRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/RegisterApplicationRevisionRequest.cs` |
| `XAmzTargetRegisterApplicationRevision` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetRegisterApplicationRevision.cs` |
| `RegisterApplicationRevisionError` | `src/AmazonCodedeploy/Errors/RegisterApplicationRevisionError.cs` |

### RegisterOnPremisesInstance

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterOnPremisesInstance(RegisterOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RegisterOnPremisesInstanceError>> RegisterOnPremisesInstanceAsResult(RegisterOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterOnPremisesInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterOnPremisesInstanceRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/RegisterOnPremisesInstanceRequest.cs` |
| `XAmzTargetRegisterOnPremisesInstance` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetRegisterOnPremisesInstance.cs` |
| `RegisterOnPremisesInstanceError` | `src/AmazonCodedeploy/Errors/RegisterOnPremisesInstanceError.cs` |

### RemoveTagsFromOnPremisesInstances

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTagsFromOnPremisesInstances(RemoveTagsFromOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTagsFromOnPremisesInstancesError>> RemoveTagsFromOnPremisesInstancesAsResult(RemoveTagsFromOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsFromOnPremisesInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsFromOnPremisesInstancesRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/RemoveTagsFromOnPremisesInstancesRequest.cs` |
| `XAmzTargetRemoveTagsFromOnPremisesInstances` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetRemoveTagsFromOnPremisesInstances.cs` |
| `RemoveTagsFromOnPremisesInstancesError` | `src/AmazonCodedeploy/Errors/RemoveTagsFromOnPremisesInstancesError.cs` |

### SkipWaitTimeForInstanceTermination

- **Auth**: `options.Sigv4`
- **Signature**: `SkipWaitTimeForInstanceTermination(SkipWaitTimeForInstanceTerminationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SkipWaitTimeForInstanceTerminationError>> SkipWaitTimeForInstanceTerminationAsResult(SkipWaitTimeForInstanceTerminationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SkipWaitTimeForInstanceTerminationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SkipWaitTimeForInstanceTerminationRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/SkipWaitTimeForInstanceTerminationRequest.cs` |
| `XAmzTargetSkipWaitTimeForInstanceTermination` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetSkipWaitTimeForInstanceTermination.cs` |
| `SkipWaitTimeForInstanceTerminationError` | `src/AmazonCodedeploy/Errors/SkipWaitTimeForInstanceTerminationError.cs` |

### StopDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `StopDeployment(StopDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopDeploymentError>> StopDeploymentAsResult(StopDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDeploymentRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/StopDeploymentRequest.cs` |
| `XAmzTargetStopDeployment` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetStopDeployment.cs` |
| `StopDeploymentError` | `src/AmazonCodedeploy/Errors/StopDeploymentError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/TagResourceRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonCodedeploy/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/UntagResourceRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonCodedeploy/Errors/UntagResourceError.cs` |

### UpdateApplication2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication2(UpdateApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateApplication2Error>> UpdateApplication2AsResult(UpdateApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplication2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplication2Request` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/UpdateApplication2Request.cs` |
| `XAmzTargetUpdateApplication` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetUpdateApplication.cs` |
| `UpdateApplication2Error` | `src/AmazonCodedeploy/Errors/UpdateApplication2Error.cs` |

### UpdateDeploymentGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDeploymentGroup(UpdateDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDeploymentGroupError>> UpdateDeploymentGroupAsResult(UpdateDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDeploymentGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDeploymentGroupRequest` | `src/AmazonCodedeploy/Requests/AwsCodedeploy/UpdateDeploymentGroupRequest.cs` |
| `XAmzTargetUpdateDeploymentGroup` | `src/AmazonCodedeploy/Models/Enums/XAmzTargetUpdateDeploymentGroup.cs` |
| `UpdateDeploymentGroupError` | `src/AmazonCodedeploy/Errors/UpdateDeploymentGroupError.cs` |


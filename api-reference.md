# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCodedeployClient](src/AmazonCodedeploy/AmazonCodedeployClient.cs)

## Applications

> Source: [Applications](src/AmazonCodedeploy/Api/Applications.cs)

<details>
<summary><code>Task BatchGetApplications(BatchGetApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more applications. The maximum number of applications that can be returned is 100.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Applications.BatchGetApplications(new BatchGetApplicationsRequest
    {
        XAmzTarget = XAmzTarget.CodeDeploy20141006BatchGetApplications,
    });
}
catch (ApiException<BatchGetApplicationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.BatchGetApplicationsAsResult(new BatchGetApplicationsRequest
{
    XAmzTarget = XAmzTarget.CodeDeploy20141006BatchGetApplications,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetApplicationsRequest](src/AmazonCodedeploy/Requests/Applications/BatchGetApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetApplicationsError](src/AmazonCodedeploy/Errors/BatchGetApplicationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetApplicationsError&gt;&gt; BatchGetApplicationsAsResult(BatchGetApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Applications.CreateApplication(new CreateApplicationRequest
    {
        XAmzTarget = XAmzTargetCreateApplication.CodeDeploy20141006CreateApplication,
    });
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.CreateApplicationAsResult(new CreateApplicationRequest
{
    XAmzTarget = XAmzTargetCreateApplication.CodeDeploy20141006CreateApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationRequest](src/AmazonCodedeploy/Requests/Applications/CreateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonCodedeploy/Errors/CreateApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateApplicationError&gt;&gt; CreateApplicationAsResult(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Applications.DeleteApplication(new DeleteApplicationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplication.CodeDeploy20141006DeleteApplication,
    });
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.DeleteApplicationAsResult(new DeleteApplicationRequest
{
    XAmzTarget = XAmzTargetDeleteApplication.CodeDeploy20141006DeleteApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationRequest](src/AmazonCodedeploy/Requests/Applications/DeleteApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonCodedeploy/Errors/DeleteApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteApplicationError&gt;&gt; DeleteApplicationAsResult(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Applications.GetApplication(new GetApplicationRequest
    {
        XAmzTarget = XAmzTargetGetApplication.CodeDeploy20141006GetApplication,
    });
}
catch (ApiException<GetApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetApplicationAsResult(new GetApplicationRequest
{
    XAmzTarget = XAmzTargetGetApplication.CodeDeploy20141006GetApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationRequest](src/AmazonCodedeploy/Requests/Applications/GetApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetApplicationError](src/AmazonCodedeploy/Errors/GetApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetApplicationError&gt;&gt; GetApplicationAsResult(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the applications registered with the user or Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Applications.ListApplications(new ListApplicationsRequest
    {
        XAmzTarget = XAmzTargetListApplications.CodeDeploy20141006ListApplications,
    });
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListApplicationsAsResult(new ListApplicationsRequest
{
    XAmzTarget = XAmzTargetListApplications.CodeDeploy20141006ListApplications,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsRequest](src/AmazonCodedeploy/Requests/Applications/ListApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonCodedeploy/Errors/ListApplicationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListApplicationsError&gt;&gt; ListApplicationsAsResult(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the name of an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Applications.UpdateApplication(new UpdateApplicationRequest
    {
        XAmzTarget = XAmzTargetUpdateApplication.CodeDeploy20141006UpdateApplication,
    });
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.UpdateApplicationAsResult(new UpdateApplicationRequest
{
    XAmzTarget = XAmzTargetUpdateApplication.CodeDeploy20141006UpdateApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationRequest](src/AmazonCodedeploy/Requests/Applications/UpdateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonCodedeploy/Errors/UpdateApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateApplicationError&gt;&gt; UpdateApplicationAsResult(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AwsCodedeploy

> Source: [AwsCodedeploy](src/AmazonCodedeploy/Api/AwsCodedeploy.cs)

<details>
<summary><code>Task AddTagsToOnPremisesInstances(AddTagsToOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds tags to on-premises instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.AddTagsToOnPremisesInstances(new AddTagsToOnPremisesInstancesRequest
    {
        XAmzTarget = XAmzTargetAwsCodeDeployAwsCodedeployApi.CodeDeploy20141006AddTagsToOnPremisesInstances,
    });
}
catch (ApiException<AddTagsToOnPremisesInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.AddTagsToOnPremisesInstancesAsResult(new AddTagsToOnPremisesInstancesRequest
{
    XAmzTarget = XAmzTargetAwsCodeDeployAwsCodedeployApi.CodeDeploy20141006AddTagsToOnPremisesInstances,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsToOnPremisesInstancesRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/AddTagsToOnPremisesInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[AddTagsToOnPremisesInstancesError](src/AmazonCodedeploy/Errors/AddTagsToOnPremisesInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTagsToOnPremisesInstancesError&gt;&gt; AddTagsToOnPremisesInstancesAsResult(AddTagsToOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetApplicationRevisions(BatchGetApplicationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more application revisions. The maximum number of application revisions that can be returned is 25.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.BatchGetApplicationRevisions(new BatchGetApplicationRevisionsRequest
    {
        XAmzTarget = XAmzTargetBatchGetApplicationRevisions.CodeDeploy20141006BatchGetApplicationRevisions,
    });
}
catch (ApiException<BatchGetApplicationRevisionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.BatchGetApplicationRevisionsAsResult(new BatchGetApplicationRevisionsRequest
{
    XAmzTarget = XAmzTargetBatchGetApplicationRevisions.CodeDeploy20141006BatchGetApplicationRevisions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetApplicationRevisionsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetApplicationRevisionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetApplicationRevisionsError](src/AmazonCodedeploy/Errors/BatchGetApplicationRevisionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetApplicationRevisionsError&gt;&gt; BatchGetApplicationRevisionsAsResult(BatchGetApplicationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetApplications2(BatchGetApplications2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more applications. The maximum number of applications that can be returned is 100.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.BatchGetApplications2(new BatchGetApplications2Request
    {
        XAmzTarget = XAmzTargetBatchGetApplications.CodeDeploy20141006BatchGetApplications,
    });
}
catch (ApiException<BatchGetApplications2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.BatchGetApplications2AsResult(new BatchGetApplications2Request
{
    XAmzTarget = XAmzTargetBatchGetApplications.CodeDeploy20141006BatchGetApplications,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetApplications2Request](src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetApplications2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetApplications2Error](src/AmazonCodedeploy/Errors/BatchGetApplications2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetApplications2Error&gt;&gt; BatchGetApplications2AsResult(BatchGetApplications2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetDeploymentGroups(BatchGetDeploymentGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more deployment groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.BatchGetDeploymentGroups(new BatchGetDeploymentGroupsRequest
    {
        XAmzTarget = XAmzTargetBatchGetDeploymentGroups.CodeDeploy20141006BatchGetDeploymentGroups,
    });
}
catch (ApiException<BatchGetDeploymentGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.BatchGetDeploymentGroupsAsResult(new BatchGetDeploymentGroupsRequest
{
    XAmzTarget = XAmzTargetBatchGetDeploymentGroups.CodeDeploy20141006BatchGetDeploymentGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetDeploymentGroupsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetDeploymentGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetDeploymentGroupsError](src/AmazonCodedeploy/Errors/BatchGetDeploymentGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetDeploymentGroupsError&gt;&gt; BatchGetDeploymentGroupsAsResult(BatchGetDeploymentGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetDeploymentInstances(BatchGetDeploymentInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This method works, but is deprecated. Use BatchGetDeploymentTargets instead. Returns an array of one or more instances associated with a deployment. This method works with EC2/On-premises and Lambda compute platforms. The newer BatchGetDeploymentTargets works with all compute platforms. The maximum number of instances that can be returned is 25.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.BatchGetDeploymentInstances(new BatchGetDeploymentInstancesRequest
    {
        XAmzTarget = XAmzTargetBatchGetDeploymentInstances.CodeDeploy20141006BatchGetDeploymentInstances,
    });
}
catch (ApiException<BatchGetDeploymentInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.BatchGetDeploymentInstancesAsResult(new BatchGetDeploymentInstancesRequest
{
    XAmzTarget = XAmzTargetBatchGetDeploymentInstances.CodeDeploy20141006BatchGetDeploymentInstances,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetDeploymentInstancesRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetDeploymentInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetDeploymentInstancesError](src/AmazonCodedeploy/Errors/BatchGetDeploymentInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetDeploymentInstancesError&gt;&gt; BatchGetDeploymentInstancesAsResult(BatchGetDeploymentInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetDeploymentTargets(BatchGetDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of one or more targets associated with a deployment. This method works with all compute types and should be used instead of the deprecated BatchGetDeploymentInstances. The maximum number of targets that can be returned is 25. The type of targets returned depends on the deployment's compute platform or deployment method: EC2/On-premises: Information about Amazon EC2 instance targets. Lambda: Information about Lambda functions targets. Amazon ECS: Information about Amazon ECS service targets. CloudFormation: Information about targets of blue/green deployments initiated by a CloudFormation stack update.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.BatchGetDeploymentTargets(new BatchGetDeploymentTargetsRequest
    {
        XAmzTarget = XAmzTargetBatchGetDeploymentTargets.CodeDeploy20141006BatchGetDeploymentTargets,
    });
}
catch (ApiException<BatchGetDeploymentTargetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.BatchGetDeploymentTargetsAsResult(new BatchGetDeploymentTargetsRequest
{
    XAmzTarget = XAmzTargetBatchGetDeploymentTargets.CodeDeploy20141006BatchGetDeploymentTargets,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetDeploymentTargetsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetDeploymentTargetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetDeploymentTargetsError](src/AmazonCodedeploy/Errors/BatchGetDeploymentTargetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetDeploymentTargetsError&gt;&gt; BatchGetDeploymentTargetsAsResult(BatchGetDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetDeployments(BatchGetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more deployments. The maximum number of deployments that can be returned is 25.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.BatchGetDeployments(new BatchGetDeploymentsRequest
    {
        XAmzTarget = XAmzTargetBatchGetDeployments.CodeDeploy20141006BatchGetDeployments,
    });
}
catch (ApiException<BatchGetDeploymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.BatchGetDeploymentsAsResult(new BatchGetDeploymentsRequest
{
    XAmzTarget = XAmzTargetBatchGetDeployments.CodeDeploy20141006BatchGetDeployments,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetDeploymentsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetDeploymentsError](src/AmazonCodedeploy/Errors/BatchGetDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetDeploymentsError&gt;&gt; BatchGetDeploymentsAsResult(BatchGetDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetOnPremisesInstances(BatchGetOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more on-premises instances. The maximum number of on-premises instances that can be returned is 25.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.BatchGetOnPremisesInstances(new BatchGetOnPremisesInstancesRequest
    {
        XAmzTarget = XAmzTargetBatchGetOnPremisesInstances.CodeDeploy20141006BatchGetOnPremisesInstances,
    });
}
catch (ApiException<BatchGetOnPremisesInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.BatchGetOnPremisesInstancesAsResult(new BatchGetOnPremisesInstancesRequest
{
    XAmzTarget = XAmzTargetBatchGetOnPremisesInstances.CodeDeploy20141006BatchGetOnPremisesInstances,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetOnPremisesInstancesRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/BatchGetOnPremisesInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetOnPremisesInstancesError](src/AmazonCodedeploy/Errors/BatchGetOnPremisesInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetOnPremisesInstancesError&gt;&gt; BatchGetOnPremisesInstancesAsResult(BatchGetOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ContinueDeployment(ContinueDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For a blue/green deployment, starts the process of rerouting traffic from instances in the original environment to instances in the replacement environment without waiting for a specified wait time to elapse. (Traffic rerouting, which is achieved by registering instances in the replacement environment with the load balancer, can start as soon as all instances have a status of Ready.)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ContinueDeployment(new ContinueDeploymentRequest
    {
        XAmzTarget = XAmzTargetContinueDeployment.CodeDeploy20141006ContinueDeployment,
    });
}
catch (ApiException<ContinueDeploymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ContinueDeploymentAsResult(new ContinueDeploymentRequest
{
    XAmzTarget = XAmzTargetContinueDeployment.CodeDeploy20141006ContinueDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContinueDeploymentRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ContinueDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ContinueDeploymentError](src/AmazonCodedeploy/Errors/ContinueDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ContinueDeploymentError&gt;&gt; ContinueDeploymentAsResult(ContinueDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateApplication2(CreateApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.CreateApplication2(new CreateApplication2Request
    {
        XAmzTarget = XAmzTargetCreateApplication.CodeDeploy20141006CreateApplication,
    });
}
catch (ApiException<CreateApplication2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.CreateApplication2AsResult(new CreateApplication2Request
{
    XAmzTarget = XAmzTargetCreateApplication.CodeDeploy20141006CreateApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplication2Request](src/AmazonCodedeploy/Requests/AwsCodedeploy/CreateApplication2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[CreateApplication2Error](src/AmazonCodedeploy/Errors/CreateApplication2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateApplication2Error&gt;&gt; CreateApplication2AsResult(CreateApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDeployment(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deploys an application revision through the specified deployment group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.CreateDeployment(new CreateDeploymentRequest
    {
        XAmzTarget = XAmzTargetCreateDeployment.CodeDeploy20141006CreateDeployment,
    });
}
catch (ApiException<CreateDeploymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.CreateDeploymentAsResult(new CreateDeploymentRequest
{
    XAmzTarget = XAmzTargetCreateDeployment.CodeDeploy20141006CreateDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeploymentRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/CreateDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[CreateDeploymentError](src/AmazonCodedeploy/Errors/CreateDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDeploymentError&gt;&gt; CreateDeploymentAsResult(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDeploymentConfig(CreateDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a deployment configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.CreateDeploymentConfig(new CreateDeploymentConfigRequest
    {
        XAmzTarget = XAmzTargetCreateDeploymentConfig.CodeDeploy20141006CreateDeploymentConfig,
    });
}
catch (ApiException<CreateDeploymentConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.CreateDeploymentConfigAsResult(new CreateDeploymentConfigRequest
{
    XAmzTarget = XAmzTargetCreateDeploymentConfig.CodeDeploy20141006CreateDeploymentConfig,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeploymentConfigRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/CreateDeploymentConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[CreateDeploymentConfigError](src/AmazonCodedeploy/Errors/CreateDeploymentConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDeploymentConfigError&gt;&gt; CreateDeploymentConfigAsResult(CreateDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDeploymentGroup(CreateDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a deployment group to which application revisions are deployed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.CreateDeploymentGroup(new CreateDeploymentGroupRequest
    {
        XAmzTarget = XAmzTargetCreateDeploymentGroup.CodeDeploy20141006CreateDeploymentGroup,
    });
}
catch (ApiException<CreateDeploymentGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.CreateDeploymentGroupAsResult(new CreateDeploymentGroupRequest
{
    XAmzTarget = XAmzTargetCreateDeploymentGroup.CodeDeploy20141006CreateDeploymentGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeploymentGroupRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/CreateDeploymentGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[CreateDeploymentGroupError](src/AmazonCodedeploy/Errors/CreateDeploymentGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDeploymentGroupError&gt;&gt; CreateDeploymentGroupAsResult(CreateDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplication2(DeleteApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.DeleteApplication2(new DeleteApplication2Request
    {
        XAmzTarget = XAmzTargetDeleteApplication.CodeDeploy20141006DeleteApplication,
    });
}
catch (ApiException<DeleteApplication2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.DeleteApplication2AsResult(new DeleteApplication2Request
{
    XAmzTarget = XAmzTargetDeleteApplication.CodeDeploy20141006DeleteApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplication2Request](src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteApplication2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[DeleteApplication2Error](src/AmazonCodedeploy/Errors/DeleteApplication2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteApplication2Error&gt;&gt; DeleteApplication2AsResult(DeleteApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDeploymentConfig(DeleteDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a deployment configuration. A deployment configuration cannot be deleted if it is currently in use. Predefined configurations cannot be deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.DeleteDeploymentConfig(new DeleteDeploymentConfigRequest
    {
        XAmzTarget = XAmzTargetDeleteDeploymentConfig.CodeDeploy20141006DeleteDeploymentConfig,
    });
}
catch (ApiException<DeleteDeploymentConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.DeleteDeploymentConfigAsResult(new DeleteDeploymentConfigRequest
{
    XAmzTarget = XAmzTargetDeleteDeploymentConfig.CodeDeploy20141006DeleteDeploymentConfig,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeploymentConfigRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteDeploymentConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[DeleteDeploymentConfigError](src/AmazonCodedeploy/Errors/DeleteDeploymentConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDeploymentConfigError&gt;&gt; DeleteDeploymentConfigAsResult(DeleteDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDeploymentGroup(DeleteDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a deployment group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.DeleteDeploymentGroup(new DeleteDeploymentGroupRequest
    {
        XAmzTarget = XAmzTargetDeleteDeploymentGroup.CodeDeploy20141006DeleteDeploymentGroup,
    });
}
catch (ApiException<DeleteDeploymentGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.DeleteDeploymentGroupAsResult(new DeleteDeploymentGroupRequest
{
    XAmzTarget = XAmzTargetDeleteDeploymentGroup.CodeDeploy20141006DeleteDeploymentGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeploymentGroupRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteDeploymentGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[DeleteDeploymentGroupError](src/AmazonCodedeploy/Errors/DeleteDeploymentGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDeploymentGroupError&gt;&gt; DeleteDeploymentGroupAsResult(DeleteDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGitHubAccountToken(DeleteGitHubAccountTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a GitHub account connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.DeleteGitHubAccountToken(new DeleteGitHubAccountTokenRequest
    {
        XAmzTarget = XAmzTargetDeleteGitHubAccountToken.CodeDeploy20141006DeleteGitHubAccountToken,
    });
}
catch (ApiException<DeleteGitHubAccountTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.DeleteGitHubAccountTokenAsResult(new DeleteGitHubAccountTokenRequest
{
    XAmzTarget = XAmzTargetDeleteGitHubAccountToken.CodeDeploy20141006DeleteGitHubAccountToken,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGitHubAccountTokenRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteGitHubAccountTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[DeleteGitHubAccountTokenError](src/AmazonCodedeploy/Errors/DeleteGitHubAccountTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteGitHubAccountTokenError&gt;&gt; DeleteGitHubAccountTokenAsResult(DeleteGitHubAccountTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteResourcesByExternalId(DeleteResourcesByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes resources linked to an external ID. This action only applies if you have configured blue/green deployments through CloudFormation. It is not necessary to call this action directly. CloudFormation calls it on your behalf when it needs to delete stack resources. This action is offered publicly in case you need to delete resources to comply with General Data Protection Regulation (GDPR) requirements.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.DeleteResourcesByExternalId(new DeleteResourcesByExternalIdRequest
    {
        XAmzTarget = XAmzTargetDeleteResourcesByExternalId.CodeDeploy20141006DeleteResourcesByExternalId,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.DeleteResourcesByExternalIdAsResult(new DeleteResourcesByExternalIdRequest
{
    XAmzTarget = XAmzTargetDeleteResourcesByExternalId.CodeDeploy20141006DeleteResourcesByExternalId,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcesByExternalIdRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/DeleteResourcesByExternalIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCodedeploy/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DeleteResourcesByExternalIdAsResult(DeleteResourcesByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeregisterOnPremisesInstance(DeregisterOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters an on-premises instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.DeregisterOnPremisesInstance(new DeregisterOnPremisesInstanceRequest
    {
        XAmzTarget = XAmzTargetDeregisterOnPremisesInstance.CodeDeploy20141006DeregisterOnPremisesInstance,
    });
}
catch (ApiException<DeregisterOnPremisesInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.DeregisterOnPremisesInstanceAsResult(new DeregisterOnPremisesInstanceRequest
{
    XAmzTarget = XAmzTargetDeregisterOnPremisesInstance.CodeDeploy20141006DeregisterOnPremisesInstance,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterOnPremisesInstanceRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/DeregisterOnPremisesInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[DeregisterOnPremisesInstanceError](src/AmazonCodedeploy/Errors/DeregisterOnPremisesInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeregisterOnPremisesInstanceError&gt;&gt; DeregisterOnPremisesInstanceAsResult(DeregisterOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApplication2(GetApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.GetApplication2(new GetApplication2Request
    {
        XAmzTarget = XAmzTargetGetApplication.CodeDeploy20141006GetApplication,
    });
}
catch (ApiException<GetApplication2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.GetApplication2AsResult(new GetApplication2Request
{
    XAmzTarget = XAmzTargetGetApplication.CodeDeploy20141006GetApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplication2Request](src/AmazonCodedeploy/Requests/AwsCodedeploy/GetApplication2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetApplication2Error](src/AmazonCodedeploy/Errors/GetApplication2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetApplication2Error&gt;&gt; GetApplication2AsResult(GetApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetApplicationRevision(GetApplicationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an application revision.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.GetApplicationRevision(new GetApplicationRevisionRequest
    {
        XAmzTarget = XAmzTargetGetApplicationRevision.CodeDeploy20141006GetApplicationRevision,
    });
}
catch (ApiException<GetApplicationRevisionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.GetApplicationRevisionAsResult(new GetApplicationRevisionRequest
{
    XAmzTarget = XAmzTargetGetApplicationRevision.CodeDeploy20141006GetApplicationRevision,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationRevisionRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/GetApplicationRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetApplicationRevisionError](src/AmazonCodedeploy/Errors/GetApplicationRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetApplicationRevisionError&gt;&gt; GetApplicationRevisionAsResult(GetApplicationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeployment(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a deployment. The content property of the appSpecContent object in the returned revision is always null. Use GetApplicationRevision and the sha256 property of the returned appSpecContent object to get the content of the deployment’s AppSpec file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.GetDeployment(new GetDeploymentRequest
    {
        XAmzTarget = XAmzTargetGetDeployment.CodeDeploy20141006GetDeployment,
    });
}
catch (ApiException<GetDeploymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.GetDeploymentAsResult(new GetDeploymentRequest
{
    XAmzTarget = XAmzTargetGetDeployment.CodeDeploy20141006GetDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeploymentRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetDeploymentError](src/AmazonCodedeploy/Errors/GetDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeploymentError&gt;&gt; GetDeploymentAsResult(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeploymentConfig(GetDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a deployment configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.GetDeploymentConfig(new GetDeploymentConfigRequest
    {
        XAmzTarget = XAmzTargetGetDeploymentConfig.CodeDeploy20141006GetDeploymentConfig,
    });
}
catch (ApiException<GetDeploymentConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.GetDeploymentConfigAsResult(new GetDeploymentConfigRequest
{
    XAmzTarget = XAmzTargetGetDeploymentConfig.CodeDeploy20141006GetDeploymentConfig,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeploymentConfigRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetDeploymentConfigError](src/AmazonCodedeploy/Errors/GetDeploymentConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeploymentConfigError&gt;&gt; GetDeploymentConfigAsResult(GetDeploymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeploymentGroup(GetDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a deployment group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.GetDeploymentGroup(new GetDeploymentGroupRequest
    {
        XAmzTarget = XAmzTargetGetDeploymentGroup.CodeDeploy20141006GetDeploymentGroup,
    });
}
catch (ApiException<GetDeploymentGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.GetDeploymentGroupAsResult(new GetDeploymentGroupRequest
{
    XAmzTarget = XAmzTargetGetDeploymentGroup.CodeDeploy20141006GetDeploymentGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeploymentGroupRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetDeploymentGroupError](src/AmazonCodedeploy/Errors/GetDeploymentGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeploymentGroupError&gt;&gt; GetDeploymentGroupAsResult(GetDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeploymentInstance(GetDeploymentInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an instance as part of a deployment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.GetDeploymentInstance(new GetDeploymentInstanceRequest
    {
        XAmzTarget = XAmzTargetGetDeploymentInstance.CodeDeploy20141006GetDeploymentInstance,
    });
}
catch (ApiException<GetDeploymentInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.GetDeploymentInstanceAsResult(new GetDeploymentInstanceRequest
{
    XAmzTarget = XAmzTargetGetDeploymentInstance.CodeDeploy20141006GetDeploymentInstance,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeploymentInstanceRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetDeploymentInstanceError](src/AmazonCodedeploy/Errors/GetDeploymentInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeploymentInstanceError&gt;&gt; GetDeploymentInstanceAsResult(GetDeploymentInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeploymentTarget(GetDeploymentTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a deployment target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.GetDeploymentTarget(new GetDeploymentTargetRequest
    {
        XAmzTarget = XAmzTargetGetDeploymentTarget.CodeDeploy20141006GetDeploymentTarget,
    });
}
catch (ApiException<GetDeploymentTargetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.GetDeploymentTargetAsResult(new GetDeploymentTargetRequest
{
    XAmzTarget = XAmzTargetGetDeploymentTarget.CodeDeploy20141006GetDeploymentTarget,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeploymentTargetRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/GetDeploymentTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetDeploymentTargetError](src/AmazonCodedeploy/Errors/GetDeploymentTargetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeploymentTargetError&gt;&gt; GetDeploymentTargetAsResult(GetDeploymentTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOnPremisesInstance(GetOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about an on-premises instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.GetOnPremisesInstance(new GetOnPremisesInstanceRequest
    {
        XAmzTarget = XAmzTargetGetOnPremisesInstance.CodeDeploy20141006GetOnPremisesInstance,
    });
}
catch (ApiException<GetOnPremisesInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.GetOnPremisesInstanceAsResult(new GetOnPremisesInstanceRequest
{
    XAmzTarget = XAmzTargetGetOnPremisesInstance.CodeDeploy20141006GetOnPremisesInstance,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOnPremisesInstanceRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/GetOnPremisesInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetOnPremisesInstanceError](src/AmazonCodedeploy/Errors/GetOnPremisesInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetOnPremisesInstanceError&gt;&gt; GetOnPremisesInstanceAsResult(GetOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplicationRevisions(ListApplicationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists information about revisions for an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListApplicationRevisions(new ListApplicationRevisionsRequest
    {
        XAmzTarget = XAmzTargetListApplicationRevisions.CodeDeploy20141006ListApplicationRevisions,
    });
}
catch (ApiException<ListApplicationRevisionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListApplicationRevisionsAsResult(new ListApplicationRevisionsRequest
{
    XAmzTarget = XAmzTargetListApplicationRevisions.CodeDeploy20141006ListApplicationRevisions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationRevisionsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListApplicationRevisionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListApplicationRevisionsError](src/AmazonCodedeploy/Errors/ListApplicationRevisionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListApplicationRevisionsError&gt;&gt; ListApplicationRevisionsAsResult(ListApplicationRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplications2(ListApplications2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the applications registered with the user or Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListApplications2(new ListApplications2Request
    {
        XAmzTarget = XAmzTargetListApplications.CodeDeploy20141006ListApplications,
    });
}
catch (ApiException<ListApplications2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListApplications2AsResult(new ListApplications2Request
{
    XAmzTarget = XAmzTargetListApplications.CodeDeploy20141006ListApplications,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplications2Request](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListApplications2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListApplications2Error](src/AmazonCodedeploy/Errors/ListApplications2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListApplications2Error&gt;&gt; ListApplications2AsResult(ListApplications2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDeploymentConfigs(ListDeploymentConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the deployment configurations with the user or Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListDeploymentConfigs(new ListDeploymentConfigsRequest
    {
        XAmzTarget = XAmzTargetListDeploymentConfigs.CodeDeploy20141006ListDeploymentConfigs,
    });
}
catch (ApiException<ListDeploymentConfigsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListDeploymentConfigsAsResult(new ListDeploymentConfigsRequest
{
    XAmzTarget = XAmzTargetListDeploymentConfigs.CodeDeploy20141006ListDeploymentConfigs,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeploymentConfigsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentConfigsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListDeploymentConfigsError](src/AmazonCodedeploy/Errors/ListDeploymentConfigsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDeploymentConfigsError&gt;&gt; ListDeploymentConfigsAsResult(ListDeploymentConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDeploymentGroups(ListDeploymentGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the deployment groups for an application registered with the Amazon Web Services user or Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListDeploymentGroups(new ListDeploymentGroupsRequest
    {
        XAmzTarget = XAmzTargetListDeploymentGroups.CodeDeploy20141006ListDeploymentGroups,
    });
}
catch (ApiException<ListDeploymentGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListDeploymentGroupsAsResult(new ListDeploymentGroupsRequest
{
    XAmzTarget = XAmzTargetListDeploymentGroups.CodeDeploy20141006ListDeploymentGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeploymentGroupsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListDeploymentGroupsError](src/AmazonCodedeploy/Errors/ListDeploymentGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDeploymentGroupsError&gt;&gt; ListDeploymentGroupsAsResult(ListDeploymentGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDeploymentInstances(ListDeploymentInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The newer BatchGetDeploymentTargets should be used instead because it works with all compute types. ListDeploymentInstances throws an exception if it is used with a compute platform other than EC2/On-premises or Lambda. Lists the instance for a deployment associated with the user or Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListDeploymentInstances(new ListDeploymentInstancesRequest
    {
        XAmzTarget = XAmzTargetListDeploymentInstances.CodeDeploy20141006ListDeploymentInstances,
    });
}
catch (ApiException<ListDeploymentInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListDeploymentInstancesAsResult(new ListDeploymentInstancesRequest
{
    XAmzTarget = XAmzTargetListDeploymentInstances.CodeDeploy20141006ListDeploymentInstances,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeploymentInstancesRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListDeploymentInstancesError](src/AmazonCodedeploy/Errors/ListDeploymentInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDeploymentInstancesError&gt;&gt; ListDeploymentInstancesAsResult(ListDeploymentInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDeploymentTargets(ListDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of target IDs that are associated a deployment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListDeploymentTargets(new ListDeploymentTargetsRequest
    {
        XAmzTarget = XAmzTargetListDeploymentTargets.CodeDeploy20141006ListDeploymentTargets,
    });
}
catch (ApiException<ListDeploymentTargetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListDeploymentTargetsAsResult(new ListDeploymentTargetsRequest
{
    XAmzTarget = XAmzTargetListDeploymentTargets.CodeDeploy20141006ListDeploymentTargets,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeploymentTargetsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentTargetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListDeploymentTargetsError](src/AmazonCodedeploy/Errors/ListDeploymentTargetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDeploymentTargetsError&gt;&gt; ListDeploymentTargetsAsResult(ListDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDeployments(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the deployments in a deployment group for an application registered with the user or Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListDeployments(new ListDeploymentsRequest
    {
        XAmzTarget = XAmzTargetListDeployments.CodeDeploy20141006ListDeployments,
    });
}
catch (ApiException<ListDeploymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListDeploymentsAsResult(new ListDeploymentsRequest
{
    XAmzTarget = XAmzTargetListDeployments.CodeDeploy20141006ListDeployments,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeploymentsRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListDeploymentsError](src/AmazonCodedeploy/Errors/ListDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDeploymentsError&gt;&gt; ListDeploymentsAsResult(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGitHubAccountTokenNames(ListGitHubAccountTokenNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the names of stored connections to GitHub accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListGitHubAccountTokenNames(new ListGitHubAccountTokenNamesRequest
    {
        XAmzTarget = XAmzTargetListGitHubAccountTokenNames.CodeDeploy20141006ListGitHubAccountTokenNames,
    });
}
catch (ApiException<ListGitHubAccountTokenNamesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListGitHubAccountTokenNamesAsResult(new ListGitHubAccountTokenNamesRequest
{
    XAmzTarget = XAmzTargetListGitHubAccountTokenNames.CodeDeploy20141006ListGitHubAccountTokenNames,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGitHubAccountTokenNamesRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListGitHubAccountTokenNamesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListGitHubAccountTokenNamesError](src/AmazonCodedeploy/Errors/ListGitHubAccountTokenNamesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListGitHubAccountTokenNamesError&gt;&gt; ListGitHubAccountTokenNamesAsResult(ListGitHubAccountTokenNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListOnPremisesInstances(ListOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of names for one or more on-premises instances. Unless otherwise specified, both registered and deregistered on-premises instance names are listed. To list only registered or deregistered on-premises instance names, use the registration status parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListOnPremisesInstances(new ListOnPremisesInstancesRequest
    {
        XAmzTarget = XAmzTargetListOnPremisesInstances.CodeDeploy20141006ListOnPremisesInstances,
    });
}
catch (ApiException<ListOnPremisesInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListOnPremisesInstancesAsResult(new ListOnPremisesInstancesRequest
{
    XAmzTarget = XAmzTargetListOnPremisesInstances.CodeDeploy20141006ListOnPremisesInstances,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOnPremisesInstancesRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListOnPremisesInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListOnPremisesInstancesError](src/AmazonCodedeploy/Errors/ListOnPremisesInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListOnPremisesInstancesError&gt;&gt; ListOnPremisesInstancesAsResult(ListOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of tags for the resource identified by a specified Amazon Resource Name (ARN). Tags are used to organize and categorize your CodeDeploy resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.ListTagsForResource(new ListTagsForResourceRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.CodeDeploy20141006ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    XAmzTarget = XAmzTargetListTagsForResource.CodeDeploy20141006ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCodedeploy/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutLifecycleEventHookExecutionStatus(PutLifecycleEventHookExecutionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the result of a Lambda validation function. The function validates lifecycle hooks during a deployment that uses the Lambda or Amazon ECS compute platform. For Lambda deployments, the available lifecycle hooks are BeforeAllowTraffic and AfterAllowTraffic. For Amazon ECS deployments, the available lifecycle hooks are BeforeInstall, AfterInstall, AfterAllowTestTraffic, BeforeAllowTraffic, and AfterAllowTraffic. Lambda validation functions return Succeeded or Failed. For more information, see AppSpec 'hooks' Section for an Lambda Deployment and AppSpec 'hooks' Section for an Amazon ECS Deployment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.PutLifecycleEventHookExecutionStatus(new PutLifecycleEventHookExecutionStatusRequest
    {
        XAmzTarget = XAmzTargetPutLifecycleEventHookExecutionStatus.CodeDeploy20141006PutLifecycleEventHookExecutionStatus,
    });
}
catch (ApiException<PutLifecycleEventHookExecutionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.PutLifecycleEventHookExecutionStatusAsResult(
    new PutLifecycleEventHookExecutionStatusRequest
    {
        XAmzTarget = XAmzTargetPutLifecycleEventHookExecutionStatus.CodeDeploy20141006PutLifecycleEventHookExecutionStatus,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLifecycleEventHookExecutionStatusRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/PutLifecycleEventHookExecutionStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[PutLifecycleEventHookExecutionStatusError](src/AmazonCodedeploy/Errors/PutLifecycleEventHookExecutionStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutLifecycleEventHookExecutionStatusError&gt;&gt; PutLifecycleEventHookExecutionStatusAsResult(PutLifecycleEventHookExecutionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterApplicationRevision(RegisterApplicationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers with CodeDeploy a revision for the specified application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.RegisterApplicationRevision(new RegisterApplicationRevisionRequest
    {
        XAmzTarget = XAmzTargetRegisterApplicationRevision.CodeDeploy20141006RegisterApplicationRevision,
    });
}
catch (ApiException<RegisterApplicationRevisionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.RegisterApplicationRevisionAsResult(new RegisterApplicationRevisionRequest
{
    XAmzTarget = XAmzTargetRegisterApplicationRevision.CodeDeploy20141006RegisterApplicationRevision,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterApplicationRevisionRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/RegisterApplicationRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[RegisterApplicationRevisionError](src/AmazonCodedeploy/Errors/RegisterApplicationRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RegisterApplicationRevisionError&gt;&gt; RegisterApplicationRevisionAsResult(RegisterApplicationRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterOnPremisesInstance(RegisterOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers an on-premises instance. Only one IAM ARN (an IAM session ARN or IAM user ARN) is supported in the request. You cannot use both.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.RegisterOnPremisesInstance(new RegisterOnPremisesInstanceRequest
    {
        XAmzTarget = XAmzTargetRegisterOnPremisesInstance.CodeDeploy20141006RegisterOnPremisesInstance,
    });
}
catch (ApiException<RegisterOnPremisesInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.RegisterOnPremisesInstanceAsResult(new RegisterOnPremisesInstanceRequest
{
    XAmzTarget = XAmzTargetRegisterOnPremisesInstance.CodeDeploy20141006RegisterOnPremisesInstance,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterOnPremisesInstanceRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/RegisterOnPremisesInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[RegisterOnPremisesInstanceError](src/AmazonCodedeploy/Errors/RegisterOnPremisesInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RegisterOnPremisesInstanceError&gt;&gt; RegisterOnPremisesInstanceAsResult(RegisterOnPremisesInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTagsFromOnPremisesInstances(RemoveTagsFromOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from one or more on-premises instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.RemoveTagsFromOnPremisesInstances(new RemoveTagsFromOnPremisesInstancesRequest
    {
        XAmzTarget = XAmzTargetRemoveTagsFromOnPremisesInstances.CodeDeploy20141006RemoveTagsFromOnPremisesInstances,
    });
}
catch (ApiException<RemoveTagsFromOnPremisesInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.RemoveTagsFromOnPremisesInstancesAsResult(
    new RemoveTagsFromOnPremisesInstancesRequest
    {
        XAmzTarget = XAmzTargetRemoveTagsFromOnPremisesInstances.CodeDeploy20141006RemoveTagsFromOnPremisesInstances,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsFromOnPremisesInstancesRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/RemoveTagsFromOnPremisesInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsFromOnPremisesInstancesError](src/AmazonCodedeploy/Errors/RemoveTagsFromOnPremisesInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTagsFromOnPremisesInstancesError&gt;&gt; RemoveTagsFromOnPremisesInstancesAsResult(RemoveTagsFromOnPremisesInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SkipWaitTimeForInstanceTermination(SkipWaitTimeForInstanceTerminationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

In a blue/green deployment, overrides any specified wait time and starts terminating instances immediately after the traffic routing is complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.SkipWaitTimeForInstanceTermination(new SkipWaitTimeForInstanceTerminationRequest
    {
        XAmzTarget = XAmzTargetSkipWaitTimeForInstanceTermination.CodeDeploy20141006SkipWaitTimeForInstanceTermination,
    });
}
catch (ApiException<SkipWaitTimeForInstanceTerminationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.SkipWaitTimeForInstanceTerminationAsResult(
    new SkipWaitTimeForInstanceTerminationRequest
    {
        XAmzTarget = XAmzTargetSkipWaitTimeForInstanceTermination.CodeDeploy20141006SkipWaitTimeForInstanceTermination,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SkipWaitTimeForInstanceTerminationRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/SkipWaitTimeForInstanceTerminationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[SkipWaitTimeForInstanceTerminationError](src/AmazonCodedeploy/Errors/SkipWaitTimeForInstanceTerminationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SkipWaitTimeForInstanceTerminationError&gt;&gt; SkipWaitTimeForInstanceTerminationAsResult(SkipWaitTimeForInstanceTerminationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopDeployment(StopDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attempts to stop an ongoing deployment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.StopDeployment(new StopDeploymentRequest
    {
        XAmzTarget = XAmzTargetStopDeployment.CodeDeploy20141006StopDeployment,
    });
}
catch (ApiException<StopDeploymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.StopDeploymentAsResult(new StopDeploymentRequest
{
    XAmzTarget = XAmzTargetStopDeployment.CodeDeploy20141006StopDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDeploymentRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/StopDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[StopDeploymentError](src/AmazonCodedeploy/Errors/StopDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopDeploymentError&gt;&gt; StopDeploymentAsResult(StopDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the list of tags in the input Tags parameter with the resource identified by the ResourceArn input parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.TagResource(new TagResourceRequest
    {
        XAmzTarget = XAmzTargetTagResource.CodeDeploy20141006TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.TagResourceAsResult(new TagResourceRequest
{
    XAmzTarget = XAmzTargetTagResource.CodeDeploy20141006TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCodedeploy/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a resource from a list of tags. The resource is identified by the ResourceArn input parameter. The tags are identified by the list of keys in the TagKeys input parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.UntagResource(new UntagResourceRequest
    {
        XAmzTarget = XAmzTargetUntagResource.CodeDeploy20141006UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.UntagResourceAsResult(new UntagResourceRequest
{
    XAmzTarget = XAmzTargetUntagResource.CodeDeploy20141006UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCodedeploy/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApplication2(UpdateApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the name of an application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.UpdateApplication2(new UpdateApplication2Request
    {
        XAmzTarget = XAmzTargetUpdateApplication.CodeDeploy20141006UpdateApplication,
    });
}
catch (ApiException<UpdateApplication2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.UpdateApplication2AsResult(new UpdateApplication2Request
{
    XAmzTarget = XAmzTargetUpdateApplication.CodeDeploy20141006UpdateApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplication2Request](src/AmazonCodedeploy/Requests/AwsCodedeploy/UpdateApplication2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[UpdateApplication2Error](src/AmazonCodedeploy/Errors/UpdateApplication2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateApplication2Error&gt;&gt; UpdateApplication2AsResult(UpdateApplication2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDeploymentGroup(UpdateDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes information about a deployment group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodedeploy.UpdateDeploymentGroup(new UpdateDeploymentGroupRequest
    {
        XAmzTarget = XAmzTargetUpdateDeploymentGroup.CodeDeploy20141006UpdateDeploymentGroup,
    });
}
catch (ApiException<UpdateDeploymentGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodedeploy.UpdateDeploymentGroupAsResult(new UpdateDeploymentGroupRequest
{
    XAmzTarget = XAmzTargetUpdateDeploymentGroup.CodeDeploy20141006UpdateDeploymentGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDeploymentGroupRequest](src/AmazonCodedeploy/Requests/AwsCodedeploy/UpdateDeploymentGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[UpdateDeploymentGroupError](src/AmazonCodedeploy/Errors/UpdateDeploymentGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDeploymentGroupError&gt;&gt; UpdateDeploymentGroupAsResult(UpdateDeploymentGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Deployments

> Source: [Deployments](src/AmazonCodedeploy/Api/Deployments.cs)

<details>
<summary><code>Task BatchGetDeployments2(BatchGetDeployments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about one or more deployments. The maximum number of deployments that can be returned is 25.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Deployments.BatchGetDeployments2(new BatchGetDeployments2Request
    {
        XAmzTarget = XAmzTargetBatchGetDeployments.CodeDeploy20141006BatchGetDeployments,
    });
}
catch (ApiException<BatchGetDeployments2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deployments.BatchGetDeployments2AsResult(new BatchGetDeployments2Request
{
    XAmzTarget = XAmzTargetBatchGetDeployments.CodeDeploy20141006BatchGetDeployments,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetDeployments2Request](src/AmazonCodedeploy/Requests/Deployments/BatchGetDeployments2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[BatchGetDeployments2Error](src/AmazonCodedeploy/Errors/BatchGetDeployments2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchGetDeployments2Error&gt;&gt; BatchGetDeployments2AsResult(BatchGetDeployments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateDeployment2(CreateDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deploys an application revision through the specified deployment group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Deployments.CreateDeployment2(new CreateDeployment2Request
    {
        XAmzTarget = XAmzTargetCreateDeployment.CodeDeploy20141006CreateDeployment,
    });
}
catch (ApiException<CreateDeployment2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deployments.CreateDeployment2AsResult(new CreateDeployment2Request
{
    XAmzTarget = XAmzTargetCreateDeployment.CodeDeploy20141006CreateDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeployment2Request](src/AmazonCodedeploy/Requests/Deployments/CreateDeployment2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[CreateDeployment2Error](src/AmazonCodedeploy/Errors/CreateDeployment2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDeployment2Error&gt;&gt; CreateDeployment2AsResult(CreateDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeployment2(GetDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a deployment. The content property of the appSpecContent object in the returned revision is always null. Use GetApplicationRevision and the sha256 property of the returned appSpecContent object to get the content of the deployment’s AppSpec file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Deployments.GetDeployment2(new GetDeployment2Request
    {
        XAmzTarget = XAmzTargetGetDeployment.CodeDeploy20141006GetDeployment,
    });
}
catch (ApiException<GetDeployment2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deployments.GetDeployment2AsResult(new GetDeployment2Request
{
    XAmzTarget = XAmzTargetGetDeployment.CodeDeploy20141006GetDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeployment2Request](src/AmazonCodedeploy/Requests/Deployments/GetDeployment2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[GetDeployment2Error](src/AmazonCodedeploy/Errors/GetDeployment2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeployment2Error&gt;&gt; GetDeployment2AsResult(GetDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDeployments2(ListDeployments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the deployments in a deployment group for an application registered with the user or Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Deployments.ListDeployments2(new ListDeployments2Request
    {
        XAmzTarget = XAmzTargetListDeployments.CodeDeploy20141006ListDeployments,
    });
}
catch (ApiException<ListDeployments2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deployments.ListDeployments2AsResult(new ListDeployments2Request
{
    XAmzTarget = XAmzTargetListDeployments.CodeDeploy20141006ListDeployments,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeployments2Request](src/AmazonCodedeploy/Requests/Deployments/ListDeployments2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[ListDeployments2Error](src/AmazonCodedeploy/Errors/ListDeployments2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDeployments2Error&gt;&gt; ListDeployments2AsResult(ListDeployments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopDeployment2(StopDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attempts to stop an ongoing deployment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Deployments.StopDeployment2(new StopDeployment2Request
    {
        XAmzTarget = XAmzTargetStopDeployment.CodeDeploy20141006StopDeployment,
    });
}
catch (ApiException<StopDeployment2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Deployments.StopDeployment2AsResult(new StopDeployment2Request
{
    XAmzTarget = XAmzTargetStopDeployment.CodeDeploy20141006StopDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDeployment2Request](src/AmazonCodedeploy/Requests/Deployments/StopDeployment2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodedeploy/Core/Exceptions/ApiException.cs)&lt;[StopDeployment2Error](src/AmazonCodedeploy/Errors/StopDeployment2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopDeployment2Error&gt;&gt; StopDeployment2AsResult(StopDeployment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>


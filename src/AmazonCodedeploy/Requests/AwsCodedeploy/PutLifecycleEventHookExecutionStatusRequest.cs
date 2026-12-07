using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the PutLifecycleEventHookExecutionStatus operation.
/// </summary>
public sealed record PutLifecycleEventHookExecutionStatusRequest
{
    public required XAmzTargetPutLifecycleEventHookExecutionStatus XAmzTarget { get; init; }
}

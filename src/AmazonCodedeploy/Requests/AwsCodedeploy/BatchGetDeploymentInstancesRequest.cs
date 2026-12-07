using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the BatchGetDeploymentInstances operation.
/// </summary>
public sealed record BatchGetDeploymentInstancesRequest
{
    public required XAmzTargetBatchGetDeploymentInstances XAmzTarget { get; init; }
}

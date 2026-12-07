using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the BatchGetDeploymentTargets operation.
/// </summary>
public sealed record BatchGetDeploymentTargetsRequest
{
    public required XAmzTargetBatchGetDeploymentTargets XAmzTarget { get; init; }
}

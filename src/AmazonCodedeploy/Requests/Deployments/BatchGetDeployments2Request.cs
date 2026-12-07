using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Deployments;

/// <summary>
/// The inputs of the BatchGetDeployments2 operation.
/// </summary>
public sealed record BatchGetDeployments2Request
{
    public required XAmzTargetBatchGetDeployments XAmzTarget { get; init; }
}

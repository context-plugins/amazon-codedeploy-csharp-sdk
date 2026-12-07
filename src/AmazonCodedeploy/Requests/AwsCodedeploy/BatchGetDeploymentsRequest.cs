using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the BatchGetDeployments operation.
/// </summary>
public sealed record BatchGetDeploymentsRequest
{
    public required XAmzTargetBatchGetDeployments XAmzTarget { get; init; }
}

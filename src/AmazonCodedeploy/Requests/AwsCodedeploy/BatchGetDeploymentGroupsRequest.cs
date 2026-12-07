using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the BatchGetDeploymentGroups operation.
/// </summary>
public sealed record BatchGetDeploymentGroupsRequest
{
    public required XAmzTargetBatchGetDeploymentGroups XAmzTarget { get; init; }
}

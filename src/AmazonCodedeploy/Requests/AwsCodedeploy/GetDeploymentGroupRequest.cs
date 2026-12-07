using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the GetDeploymentGroup operation.
/// </summary>
public sealed record GetDeploymentGroupRequest
{
    public required XAmzTargetGetDeploymentGroup XAmzTarget { get; init; }
}

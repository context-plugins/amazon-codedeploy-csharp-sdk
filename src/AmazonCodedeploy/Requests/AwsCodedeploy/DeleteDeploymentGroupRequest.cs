using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the DeleteDeploymentGroup operation.
/// </summary>
public sealed record DeleteDeploymentGroupRequest
{
    public required XAmzTargetDeleteDeploymentGroup XAmzTarget { get; init; }
}

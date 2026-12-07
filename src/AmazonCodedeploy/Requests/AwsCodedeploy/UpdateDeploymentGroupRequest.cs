using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the UpdateDeploymentGroup operation.
/// </summary>
public sealed record UpdateDeploymentGroupRequest
{
    public required XAmzTargetUpdateDeploymentGroup XAmzTarget { get; init; }
}

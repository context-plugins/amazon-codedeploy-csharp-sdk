using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the CreateDeploymentGroup operation.
/// </summary>
public sealed record CreateDeploymentGroupRequest
{
    public required XAmzTargetCreateDeploymentGroup XAmzTarget { get; init; }
}

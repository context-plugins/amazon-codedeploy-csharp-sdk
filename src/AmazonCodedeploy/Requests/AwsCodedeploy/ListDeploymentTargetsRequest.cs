using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListDeploymentTargets operation.
/// </summary>
public sealed record ListDeploymentTargetsRequest
{
    public required XAmzTargetListDeploymentTargets XAmzTarget { get; init; }
}

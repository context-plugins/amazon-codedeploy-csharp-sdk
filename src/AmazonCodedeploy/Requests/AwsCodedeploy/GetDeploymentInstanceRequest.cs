using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the GetDeploymentInstance operation.
/// </summary>
public sealed record GetDeploymentInstanceRequest
{
    public required XAmzTargetGetDeploymentInstance XAmzTarget { get; init; }
}

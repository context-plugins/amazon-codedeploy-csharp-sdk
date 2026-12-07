using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the GetDeploymentConfig operation.
/// </summary>
public sealed record GetDeploymentConfigRequest
{
    public required XAmzTargetGetDeploymentConfig XAmzTarget { get; init; }
}

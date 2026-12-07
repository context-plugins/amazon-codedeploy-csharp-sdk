using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the DeleteDeploymentConfig operation.
/// </summary>
public sealed record DeleteDeploymentConfigRequest
{
    public required XAmzTargetDeleteDeploymentConfig XAmzTarget { get; init; }
}

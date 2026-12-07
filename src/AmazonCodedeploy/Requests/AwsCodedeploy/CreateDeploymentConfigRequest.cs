using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the CreateDeploymentConfig operation.
/// </summary>
public sealed record CreateDeploymentConfigRequest
{
    public required XAmzTargetCreateDeploymentConfig XAmzTarget { get; init; }
}

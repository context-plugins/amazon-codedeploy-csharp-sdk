using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the GetDeployment operation.
/// </summary>
public sealed record GetDeploymentRequest
{
    public required XAmzTargetGetDeployment XAmzTarget { get; init; }
}

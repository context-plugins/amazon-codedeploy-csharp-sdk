using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ContinueDeployment operation.
/// </summary>
public sealed record ContinueDeploymentRequest
{
    public required XAmzTargetContinueDeployment XAmzTarget { get; init; }
}

using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the StopDeployment operation.
/// </summary>
public sealed record StopDeploymentRequest
{
    public required XAmzTargetStopDeployment XAmzTarget { get; init; }
}

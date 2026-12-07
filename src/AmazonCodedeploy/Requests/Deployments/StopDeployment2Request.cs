using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Deployments;

/// <summary>
/// The inputs of the StopDeployment2 operation.
/// </summary>
public sealed record StopDeployment2Request
{
    public required XAmzTargetStopDeployment XAmzTarget { get; init; }
}

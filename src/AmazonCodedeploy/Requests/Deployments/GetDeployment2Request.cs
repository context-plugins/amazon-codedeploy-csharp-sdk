using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Deployments;

/// <summary>
/// The inputs of the GetDeployment2 operation.
/// </summary>
public sealed record GetDeployment2Request
{
    public required XAmzTargetGetDeployment XAmzTarget { get; init; }
}

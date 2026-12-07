using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Deployments;

/// <summary>
/// The inputs of the CreateDeployment2 operation.
/// </summary>
public sealed record CreateDeployment2Request
{
    public required XAmzTargetCreateDeployment XAmzTarget { get; init; }
}

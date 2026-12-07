using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the CreateDeployment operation.
/// </summary>
public sealed record CreateDeploymentRequest
{
    public required XAmzTargetCreateDeployment XAmzTarget { get; init; }
}

using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the GetDeploymentTarget operation.
/// </summary>
public sealed record GetDeploymentTargetRequest
{
    public required XAmzTargetGetDeploymentTarget XAmzTarget { get; init; }
}

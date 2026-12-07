using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListDeploymentConfigs operation.
/// </summary>
public sealed record ListDeploymentConfigsRequest
{
    public required XAmzTargetListDeploymentConfigs XAmzTarget { get; init; }
}

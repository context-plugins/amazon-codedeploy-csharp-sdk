using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListDeploymentInstances operation.
/// </summary>
public sealed record ListDeploymentInstancesRequest
{
    public required XAmzTargetListDeploymentInstances XAmzTarget { get; init; }
}

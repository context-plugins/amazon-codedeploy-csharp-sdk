using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListOnPremisesInstances operation.
/// </summary>
public sealed record ListOnPremisesInstancesRequest
{
    public required XAmzTargetListOnPremisesInstances XAmzTarget { get; init; }
}

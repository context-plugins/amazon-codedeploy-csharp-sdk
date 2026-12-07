using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the BatchGetOnPremisesInstances operation.
/// </summary>
public sealed record BatchGetOnPremisesInstancesRequest
{
    public required XAmzTargetBatchGetOnPremisesInstances XAmzTarget { get; init; }
}

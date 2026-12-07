using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the SkipWaitTimeForInstanceTermination operation.
/// </summary>
public sealed record SkipWaitTimeForInstanceTerminationRequest
{
    public required XAmzTargetSkipWaitTimeForInstanceTermination XAmzTarget { get; init; }
}

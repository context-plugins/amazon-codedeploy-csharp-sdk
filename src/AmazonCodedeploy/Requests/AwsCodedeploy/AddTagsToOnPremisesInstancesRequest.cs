using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the AddTagsToOnPremisesInstances operation.
/// </summary>
public sealed record AddTagsToOnPremisesInstancesRequest
{
    public required XAmzTargetAwsCodeDeployAwsCodedeployApi XAmzTarget { get; init; }
}

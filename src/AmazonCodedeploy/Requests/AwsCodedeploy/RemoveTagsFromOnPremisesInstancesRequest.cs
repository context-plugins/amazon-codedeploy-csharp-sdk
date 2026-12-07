using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the RemoveTagsFromOnPremisesInstances operation.
/// </summary>
public sealed record RemoveTagsFromOnPremisesInstancesRequest
{
    public required XAmzTargetRemoveTagsFromOnPremisesInstances XAmzTarget { get; init; }
}

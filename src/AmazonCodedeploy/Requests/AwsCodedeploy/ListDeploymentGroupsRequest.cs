using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListDeploymentGroups operation.
/// </summary>
public sealed record ListDeploymentGroupsRequest
{
    public required XAmzTargetListDeploymentGroups XAmzTarget { get; init; }
}

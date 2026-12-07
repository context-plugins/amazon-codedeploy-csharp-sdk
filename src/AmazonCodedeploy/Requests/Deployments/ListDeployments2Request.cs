using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Deployments;

/// <summary>
/// The inputs of the ListDeployments2 operation.
/// </summary>
public sealed record ListDeployments2Request
{
    public required XAmzTargetListDeployments XAmzTarget { get; init; }
}

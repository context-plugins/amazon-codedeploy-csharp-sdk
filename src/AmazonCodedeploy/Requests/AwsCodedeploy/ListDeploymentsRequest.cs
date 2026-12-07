using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListDeployments operation.
/// </summary>
public sealed record ListDeploymentsRequest
{
    public required XAmzTargetListDeployments XAmzTarget { get; init; }
}

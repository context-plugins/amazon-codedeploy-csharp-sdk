using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListGitHubAccountTokenNames operation.
/// </summary>
public sealed record ListGitHubAccountTokenNamesRequest
{
    public required XAmzTargetListGitHubAccountTokenNames XAmzTarget { get; init; }
}

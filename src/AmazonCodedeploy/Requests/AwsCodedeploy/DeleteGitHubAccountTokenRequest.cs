using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the DeleteGitHubAccountToken operation.
/// </summary>
public sealed record DeleteGitHubAccountTokenRequest
{
    public required XAmzTargetDeleteGitHubAccountToken XAmzTarget { get; init; }
}

using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListApplications2 operation.
/// </summary>
public sealed record ListApplications2Request
{
    public required XAmzTargetListApplications XAmzTarget { get; init; }
}

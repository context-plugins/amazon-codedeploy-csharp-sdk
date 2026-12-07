using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the ListApplicationRevisions operation.
/// </summary>
public sealed record ListApplicationRevisionsRequest
{
    public required XAmzTargetListApplicationRevisions XAmzTarget { get; init; }
}

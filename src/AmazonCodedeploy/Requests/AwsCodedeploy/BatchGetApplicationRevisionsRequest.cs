using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the BatchGetApplicationRevisions operation.
/// </summary>
public sealed record BatchGetApplicationRevisionsRequest
{
    public required XAmzTargetBatchGetApplicationRevisions XAmzTarget { get; init; }
}

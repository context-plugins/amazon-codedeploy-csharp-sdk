using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the BatchGetApplications2 operation.
/// </summary>
public sealed record BatchGetApplications2Request
{
    public required XAmzTargetBatchGetApplications XAmzTarget { get; init; }
}

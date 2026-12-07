using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the GetApplicationRevision operation.
/// </summary>
public sealed record GetApplicationRevisionRequest
{
    public required XAmzTargetGetApplicationRevision XAmzTarget { get; init; }
}

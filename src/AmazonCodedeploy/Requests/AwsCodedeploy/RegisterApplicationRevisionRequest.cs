using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the RegisterApplicationRevision operation.
/// </summary>
public sealed record RegisterApplicationRevisionRequest
{
    public required XAmzTargetRegisterApplicationRevision XAmzTarget { get; init; }
}

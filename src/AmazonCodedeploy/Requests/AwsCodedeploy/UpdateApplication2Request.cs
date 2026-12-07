using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the UpdateApplication2 operation.
/// </summary>
public sealed record UpdateApplication2Request
{
    public required XAmzTargetUpdateApplication XAmzTarget { get; init; }
}

using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the DeleteApplication2 operation.
/// </summary>
public sealed record DeleteApplication2Request
{
    public required XAmzTargetDeleteApplication XAmzTarget { get; init; }
}

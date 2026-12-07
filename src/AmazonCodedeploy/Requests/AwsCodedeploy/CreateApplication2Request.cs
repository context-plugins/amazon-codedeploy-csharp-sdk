using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the CreateApplication2 operation.
/// </summary>
public sealed record CreateApplication2Request
{
    public required XAmzTargetCreateApplication XAmzTarget { get; init; }
}

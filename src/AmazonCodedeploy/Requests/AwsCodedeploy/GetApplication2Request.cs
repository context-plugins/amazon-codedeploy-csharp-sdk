using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the GetApplication2 operation.
/// </summary>
public sealed record GetApplication2Request
{
    public required XAmzTargetGetApplication XAmzTarget { get; init; }
}

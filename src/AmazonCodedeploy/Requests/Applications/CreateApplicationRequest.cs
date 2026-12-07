using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Applications;

/// <summary>
/// The inputs of the CreateApplication operation.
/// </summary>
public sealed record CreateApplicationRequest
{
    public required XAmzTargetCreateApplication XAmzTarget { get; init; }
}

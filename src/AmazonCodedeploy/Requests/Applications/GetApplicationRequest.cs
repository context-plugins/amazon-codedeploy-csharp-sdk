using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Applications;

/// <summary>
/// The inputs of the GetApplication operation.
/// </summary>
public sealed record GetApplicationRequest
{
    public required XAmzTargetGetApplication XAmzTarget { get; init; }
}

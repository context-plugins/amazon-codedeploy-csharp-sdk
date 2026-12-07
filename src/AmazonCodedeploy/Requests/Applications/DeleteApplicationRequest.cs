using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Applications;

/// <summary>
/// The inputs of the DeleteApplication operation.
/// </summary>
public sealed record DeleteApplicationRequest
{
    public required XAmzTargetDeleteApplication XAmzTarget { get; init; }
}

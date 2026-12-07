using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the DeleteResourcesByExternalId operation.
/// </summary>
public sealed record DeleteResourcesByExternalIdRequest
{
    public required XAmzTargetDeleteResourcesByExternalId XAmzTarget { get; init; }
}

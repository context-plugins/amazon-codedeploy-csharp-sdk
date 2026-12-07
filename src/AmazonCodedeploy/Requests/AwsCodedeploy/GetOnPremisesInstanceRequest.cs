using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the GetOnPremisesInstance operation.
/// </summary>
public sealed record GetOnPremisesInstanceRequest
{
    public required XAmzTargetGetOnPremisesInstance XAmzTarget { get; init; }
}

using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the DeregisterOnPremisesInstance operation.
/// </summary>
public sealed record DeregisterOnPremisesInstanceRequest
{
    public required XAmzTargetDeregisterOnPremisesInstance XAmzTarget { get; init; }
}

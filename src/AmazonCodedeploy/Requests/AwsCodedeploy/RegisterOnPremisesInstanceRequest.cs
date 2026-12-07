using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.AwsCodedeploy;

/// <summary>
/// The inputs of the RegisterOnPremisesInstance operation.
/// </summary>
public sealed record RegisterOnPremisesInstanceRequest
{
    public required XAmzTargetRegisterOnPremisesInstance XAmzTarget { get; init; }
}

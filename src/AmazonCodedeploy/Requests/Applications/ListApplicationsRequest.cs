using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Applications;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsRequest
{
    public required XAmzTargetListApplications XAmzTarget { get; init; }
}

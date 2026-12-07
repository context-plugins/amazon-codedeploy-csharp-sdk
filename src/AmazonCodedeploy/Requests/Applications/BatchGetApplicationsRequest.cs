using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Requests.Applications;

/// <summary>
/// The inputs of the BatchGetApplications operation.
/// </summary>
public sealed record BatchGetApplicationsRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}

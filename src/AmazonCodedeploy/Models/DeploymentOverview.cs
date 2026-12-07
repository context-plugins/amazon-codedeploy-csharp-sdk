using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record DeploymentOverview
{
    /// <summary>
    /// The number of instances in the deployment in a pending state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pending")]
    public int? Pending { get; init; }

    /// <summary>
    /// The number of instances in which the deployment is in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InProgress")]
    public int? InProgress { get; init; }

    /// <summary>
    /// The number of instances in the deployment to which revisions have been successfully deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Succeeded")]
    public int? Succeeded { get; init; }

    /// <summary>
    /// The number of instances in the deployment in a failed state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Failed")]
    public int? Failed { get; init; }

    /// <summary>
    /// The number of instances in the deployment in a skipped state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Skipped")]
    public int? Skipped { get; init; }

    /// <summary>
    /// The number of instances in a replacement environment ready to receive traffic in a blue/green deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ready")]
    public int? Ready { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record DeploymentStyle
{
    /// <summary>
    /// Indicates whether to run an in-place deployment or a blue/green deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentType")]
    public DeploymentType? DeploymentType { get; init; }

    /// <summary>
    /// Indicates whether to route deployment traffic behind a load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentOption")]
    public DeploymentOption? DeploymentOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

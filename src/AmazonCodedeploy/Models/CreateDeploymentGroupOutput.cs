using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record CreateDeploymentGroupOutput
{
    /// <summary>
    /// A unique deployment group ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentGroupId")]
    public string? DeploymentGroupId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

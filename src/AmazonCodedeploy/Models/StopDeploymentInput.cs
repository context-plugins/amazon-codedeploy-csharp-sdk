using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record StopDeploymentInput
{
    /// <summary>
    /// The unique ID of a deployment.
    /// </summary>
    [JsonPropertyName("deploymentId")]
    public required string DeploymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates, when a deployment is stopped, whether instances that have been updated should be rolled back to the previous version of the application revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoRollbackEnabled")]
    public bool? AutoRollbackEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

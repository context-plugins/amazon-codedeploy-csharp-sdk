using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record RollbackInfo
{
    /// <summary>
    /// The ID of the deployment rollback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollbackDeploymentId")]
    public string? RollbackDeploymentId { get; init; }

    /// <summary>
    /// The deployment ID of the deployment that was underway and triggered a rollback deployment because it failed or was stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollbackTriggeringDeploymentId")]
    public string? RollbackTriggeringDeploymentId { get; init; }

    /// <summary>
    /// Information that describes the status of a deployment rollback (for example, whether the deployment can't be rolled back, is in progress, failed, or succeeded).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollbackMessage")]
    public string? RollbackMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

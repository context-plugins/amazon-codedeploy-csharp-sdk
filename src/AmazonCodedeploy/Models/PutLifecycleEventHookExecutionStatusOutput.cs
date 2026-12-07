using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record PutLifecycleEventHookExecutionStatusOutput
{
    /// <summary>
    /// The execution ID of the lifecycle event hook. A hook is specified in the hooks section of the deployment's AppSpec file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleEventHookExecutionId")]
    public string? LifecycleEventHookExecutionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

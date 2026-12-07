using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record EcsTarget
{
    /// <summary>
    /// The unique ID of a deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentId")]
    public string? DeploymentId { get; init; }

    /// <summary>
    /// The unique ID of a deployment target that has a type of ecsTarget.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetId")]
    public string? TargetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetArn")]
    public string? TargetArn { get; init; }

    /// <summary>
    /// The date and time when the target Amazon ECS application was updated by a deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The lifecycle events of the deployment to this target Amazon ECS application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleEvents")]
    public IReadOnlyList<LifecycleEvent>? LifecycleEvents { get; init; }

    /// <summary>
    /// The status an Amazon ECS deployment's target ECS application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusEcsTarget? Status { get; init; }

    /// <summary>
    /// The ECSTaskSet objects associated with the ECS target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskSetsInfo")]
    public IReadOnlyList<EcsTaskSet>? TaskSetsInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeploymentId.ValueEquals(other.DeploymentId)
            && TargetId.ValueEquals(other.TargetId)
            && TargetArn.ValueEquals(other.TargetArn)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && LifecycleEvents.ValueEquals(other.LifecycleEvents)
            && Status.ValueEquals(other.Status)
            && TaskSetsInfo.ValueEquals(other.TaskSetsInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeploymentId);
        hash.AddValue(TargetId);
        hash.AddValue(TargetArn);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(LifecycleEvents);
        hash.AddValue(Status);
        hash.AddValue(TaskSetsInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

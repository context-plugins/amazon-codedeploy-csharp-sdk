using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record InstanceTarget
{
    /// <summary>
    /// The unique ID of a deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentId")]
    public string? DeploymentId { get; init; }

    /// <summary>
    /// The unique ID of a deployment target that has a type of instanceTarget.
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
    /// The status an EC2/On-premises deployment's target instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusInstanceTarget? Status { get; init; }

    /// <summary>
    /// The date and time when the target instance was updated by a deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The lifecycle events of the deployment to this target instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleEvents")]
    public IReadOnlyList<LifecycleEvent>? LifecycleEvents { get; init; }

    /// <summary>
    /// A label that identifies whether the instance is an original target (BLUE) or a replacement target (GREEN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceLabel")]
    public InstanceLabel? InstanceLabel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeploymentId.ValueEquals(other.DeploymentId)
            && TargetId.ValueEquals(other.TargetId)
            && TargetArn.ValueEquals(other.TargetArn)
            && Status.ValueEquals(other.Status)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && LifecycleEvents.ValueEquals(other.LifecycleEvents)
            && InstanceLabel.ValueEquals(other.InstanceLabel)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeploymentId);
        hash.AddValue(TargetId);
        hash.AddValue(TargetArn);
        hash.AddValue(Status);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(LifecycleEvents);
        hash.AddValue(InstanceLabel);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

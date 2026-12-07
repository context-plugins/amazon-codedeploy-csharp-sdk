using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record CloudFormationTarget
{
    /// <summary>
    /// The unique ID of an CloudFormation blue/green deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentId")]
    public string? DeploymentId { get; init; }

    /// <summary>
    /// The unique ID of a deployment target that has a type of CloudFormationTarget.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetId")]
    public string? TargetId { get; init; }

    /// <summary>
    /// The date and time when the target application was updated by an CloudFormation blue/green deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The lifecycle events of the CloudFormation blue/green deployment to this target application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleEvents")]
    public IReadOnlyList<LifecycleEvent>? LifecycleEvents { get; init; }

    /// <summary>
    /// The status of an CloudFormation blue/green deployment's target application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusCloudFormationTarget? Status { get; init; }

    /// <summary>
    /// The resource type for the CloudFormation blue/green deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// The percentage of production traffic that the target version of an CloudFormation blue/green deployment receives.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetVersionWeight")]
    public double? TargetVersionWeight { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CloudFormationTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeploymentId.ValueEquals(other.DeploymentId)
            && TargetId.ValueEquals(other.TargetId)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && LifecycleEvents.ValueEquals(other.LifecycleEvents)
            && Status.ValueEquals(other.Status)
            && ResourceType.ValueEquals(other.ResourceType)
            && TargetVersionWeight.ValueEquals(other.TargetVersionWeight)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeploymentId);
        hash.AddValue(TargetId);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(LifecycleEvents);
        hash.AddValue(Status);
        hash.AddValue(ResourceType);
        hash.AddValue(TargetVersionWeight);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record InstanceInfo
{
    /// <summary>
    /// The name of the on-premises instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceName")]
    public string? InstanceName { get; init; }

    /// <summary>
    /// The ARN of the IAM session associated with the on-premises instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamSessionArn")]
    public string? IamSessionArn { get; init; }

    /// <summary>
    /// The user ARN associated with the on-premises instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamUserArn")]
    public string? IamUserArn { get; init; }

    /// <summary>
    /// The ARN of the on-premises instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceArn")]
    public string? InstanceArn { get; init; }

    /// <summary>
    /// The time at which the on-premises instance was registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registerTime")]
    public DateTimeOffset? RegisterTime { get; init; }

    /// <summary>
    /// If the on-premises instance was deregistered, the time at which the on-premises instance was deregistered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deregisterTime")]
    public DateTimeOffset? DeregisterTime { get; init; }

    /// <summary>
    /// The tags currently associated with the on-premises instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceName.ValueEquals(other.InstanceName)
            && IamSessionArn.ValueEquals(other.IamSessionArn)
            && IamUserArn.ValueEquals(other.IamUserArn)
            && InstanceArn.ValueEquals(other.InstanceArn)
            && RegisterTime.ValueEquals(other.RegisterTime)
            && DeregisterTime.ValueEquals(other.DeregisterTime)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceName);
        hash.AddValue(IamSessionArn);
        hash.AddValue(IamUserArn);
        hash.AddValue(InstanceArn);
        hash.AddValue(RegisterTime);
        hash.AddValue(DeregisterTime);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

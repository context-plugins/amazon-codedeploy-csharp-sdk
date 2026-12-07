using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record TargetInstances
{
    /// <summary>
    /// The tag filter key, type, and value used to identify Amazon EC2 instances in a replacement environment for a blue/green deployment. Cannot be used in the same call as ec2TagSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagFilters")]
    public IReadOnlyList<Ec2TagFilter>? TagFilters { get; init; }

    /// <summary>
    /// The names of one or more Auto Scaling groups to identify a replacement environment for a blue/green deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroups")]
    public IReadOnlyList<string>? AutoScalingGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2TagSet")]
    public Ec2TagSet? Ec2TagSet { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TargetInstances? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TagFilters.ValueEquals(other.TagFilters)
            && AutoScalingGroups.ValueEquals(other.AutoScalingGroups)
            && Ec2TagSet.ValueEquals(other.Ec2TagSet)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TagFilters);
        hash.AddValue(AutoScalingGroups);
        hash.AddValue(Ec2TagSet);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

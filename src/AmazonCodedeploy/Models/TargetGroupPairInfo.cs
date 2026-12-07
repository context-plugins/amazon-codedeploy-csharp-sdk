using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record TargetGroupPairInfo
{
    /// <summary>
    /// One pair of target groups. One is associated with the original task set. The second is associated with the task set that serves traffic after the deployment is complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetGroups")]
    public IReadOnlyList<TargetGroupInfo>? TargetGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prodTrafficRoute")]
    public TrafficRoute? ProdTrafficRoute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testTrafficRoute")]
    public TrafficRoute? TestTrafficRoute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TargetGroupPairInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetGroups.ValueEquals(other.TargetGroups)
            && ProdTrafficRoute.ValueEquals(other.ProdTrafficRoute)
            && TestTrafficRoute.ValueEquals(other.TestTrafficRoute)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetGroups);
        hash.AddValue(ProdTrafficRoute);
        hash.AddValue(TestTrafficRoute);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

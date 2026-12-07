using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record LoadBalancerInfo
{
    /// <summary>
    /// An array that contains information about the load balancers to use for load balancing in a deployment. If you're using Classic Load Balancers, specify those load balancers in this array. You can add up to 10 load balancers to the array. If you're using Application Load Balancers or Network Load Balancers, use the targetGroupInfoList array instead of this one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("elbInfoList")]
    public IReadOnlyList<ElbInfo>? ElbInfoList { get; init; }

    /// <summary>
    /// An array that contains information about the target groups to use for load balancing in a deployment. If you're using Application Load Balancers and Network Load Balancers, specify their associated target groups in this array. You can add up to 10 target groups to the array. If you're using Classic Load Balancers, use the elbInfoList array instead of this one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetGroupInfoList")]
    public IReadOnlyList<TargetGroupInfo>? TargetGroupInfoList { get; init; }

    /// <summary>
    /// The target group pair information. This is an array of TargeGroupPairInfo objects with a maximum size of one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetGroupPairInfoList")]
    public IReadOnlyList<TargetGroupPairInfo>? TargetGroupPairInfoList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LoadBalancerInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ElbInfoList.ValueEquals(other.ElbInfoList)
            && TargetGroupInfoList.ValueEquals(other.TargetGroupInfoList)
            && TargetGroupPairInfoList.ValueEquals(other.TargetGroupPairInfoList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ElbInfoList);
        hash.AddValue(TargetGroupInfoList);
        hash.AddValue(TargetGroupPairInfoList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

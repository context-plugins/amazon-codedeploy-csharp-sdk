using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record Ec2DeploymentOptions
{
    /// <summary>
    /// The Amazon EC2 Auto Scaling processes to suspend during the deployment. CodeDeploy suspends these processes before it deploys to instances in an Auto Scaling group, and resumes them when the deployment succeeds, fails, or is stopped. Valid values are Terminate, AZRebalance, InstanceRefresh, and ScheduledActions. This parameter applies only to in-place deployments on the EC2/On-premises compute platform. If the list is empty, or if the deployment does not target instances in an Auto Scaling group, no processes are suspended. The service role for the deployment group must have permission to call
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroupProcessesToSuspend")]
    public IReadOnlyList<AutoScalingGroupProcessesToSuspend>? AutoScalingGroupProcessesToSuspend { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ec2DeploymentOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoScalingGroupProcessesToSuspend.ValueEquals(other.AutoScalingGroupProcessesToSuspend)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoScalingGroupProcessesToSuspend);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

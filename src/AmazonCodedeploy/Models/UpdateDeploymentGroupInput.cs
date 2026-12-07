using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record UpdateDeploymentGroupInput
{
    /// <summary>
    /// The application name that corresponds to the deployment group to update.
    /// </summary>
    [JsonPropertyName("applicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current name of the deployment group.
    /// </summary>
    [JsonPropertyName("currentDeploymentGroupName")]
    public required string CurrentDeploymentGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name of the deployment group, if you want to change it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newDeploymentGroupName")]
    public string? NewDeploymentGroupName { get; init; }

    /// <summary>
    /// The replacement deployment configuration name to use, if you want to change it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfigName")]
    public string? DeploymentConfigName { get; init; }

    /// <summary>
    /// The replacement set of Amazon EC2 tags on which to filter, if you want to change them. To keep the existing tags, enter their names. To remove tags, do not enter any tag names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2TagFilters")]
    public IReadOnlyList<Ec2TagFilter>? Ec2TagFilters { get; init; }

    /// <summary>
    /// The replacement set of on-premises instance tags on which to filter, if you want to change them. To keep the existing tags, enter their names. To remove tags, do not enter any tag names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onPremisesInstanceTagFilters")]
    public IReadOnlyList<TagFilter>? OnPremisesInstanceTagFilters { get; init; }

    /// <summary>
    /// The replacement list of Auto Scaling groups to be included in the deployment group, if you want to change them. To keep the Auto Scaling groups, enter their names or do not specify this parameter. To remove Auto Scaling groups, specify a non-null empty list of Auto Scaling group names to detach all CodeDeploy-managed Auto Scaling lifecycle hooks. For examples, see Amazon EC2 instances in an Amazon EC2 Auto Scaling group fail to launch and receive the error "Heartbeat Timeout" in the CodeDeploy User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroups")]
    public IReadOnlyList<string>? AutoScalingGroups { get; init; }

    /// <summary>
    /// A replacement ARN for the service role, if you want to change it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRoleArn")]
    public string? ServiceRoleArn { get; init; }

    /// <summary>
    /// Information about triggers to change when the deployment group is updated. For examples, see Edit a Trigger in a CodeDeploy Deployment Group in the CodeDeploy User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerConfigurations")]
    public IReadOnlyList<TriggerConfig>? TriggerConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarmConfiguration")]
    public AlarmConfiguration? AlarmConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoRollbackConfiguration")]
    public AutoRollbackConfiguration? AutoRollbackConfiguration { get; init; }

    /// <summary>
    /// Indicates what happens when new Amazon EC2 instances are launched mid-deployment and do not receive the deployed application revision. If this option is set to UPDATE or is unspecified, CodeDeploy initiates one or more 'auto-update outdated instances' deployments to apply the deployed application revision to the new Amazon EC2 instances. If this option is set to IGNORE, CodeDeploy does not initiate a deployment to update the new Amazon EC2 instances. This may result in instances having different revisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outdatedInstancesStrategy")]
    public OutdatedInstancesStrategy? OutdatedInstancesStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentStyle")]
    public DeploymentStyle? DeploymentStyle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueGreenDeploymentConfiguration")]
    public BlueGreenDeploymentConfiguration? BlueGreenDeploymentConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerInfo")]
    public LoadBalancerInfo? LoadBalancerInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2TagSet")]
    public Ec2TagSet? Ec2TagSet { get; init; }

    /// <summary>
    /// The target Amazon ECS services in the deployment group. This applies only to deployment groups that use the Amazon ECS compute platform. A target Amazon ECS service is specified as an Amazon ECS cluster and service name pair using the format :.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecsServices")]
    public IReadOnlyList<EcsService>? EcsServices { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onPremisesTagSet")]
    public OnPremisesTagSet? OnPremisesTagSet { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2DeploymentOptions")]
    public Ec2DeploymentOptions? Ec2DeploymentOptions { get; init; }

    /// <summary>
    /// This parameter only applies if you are using CodeDeploy with Amazon EC2 Auto Scaling. For more information, see Integrating CodeDeploy with Amazon EC2 Auto Scaling in the CodeDeploy User Guide. Set terminationHookEnabled to true to have CodeDeploy install a termination hook into your Auto Scaling group when you update a deployment group. When this hook is installed, CodeDeploy will perform termination deployments. For information about termination deployments, see Enabling termination deployments during Auto Scaling scale-in events in the CodeDeploy User Guide. For more information about Auto
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminationHookEnabled")]
    public bool? TerminationHookEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDeploymentGroupInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationName.ValueEquals(other.ApplicationName)
            && CurrentDeploymentGroupName.ValueEquals(other.CurrentDeploymentGroupName)
            && NewDeploymentGroupName.ValueEquals(other.NewDeploymentGroupName)
            && DeploymentConfigName.ValueEquals(other.DeploymentConfigName)
            && Ec2TagFilters.ValueEquals(other.Ec2TagFilters)
            && OnPremisesInstanceTagFilters.ValueEquals(other.OnPremisesInstanceTagFilters)
            && AutoScalingGroups.ValueEquals(other.AutoScalingGroups)
            && ServiceRoleArn.ValueEquals(other.ServiceRoleArn)
            && TriggerConfigurations.ValueEquals(other.TriggerConfigurations)
            && AlarmConfiguration.ValueEquals(other.AlarmConfiguration)
            && AutoRollbackConfiguration.ValueEquals(other.AutoRollbackConfiguration)
            && OutdatedInstancesStrategy.ValueEquals(other.OutdatedInstancesStrategy)
            && DeploymentStyle.ValueEquals(other.DeploymentStyle)
            && BlueGreenDeploymentConfiguration.ValueEquals(other.BlueGreenDeploymentConfiguration)
            && LoadBalancerInfo.ValueEquals(other.LoadBalancerInfo)
            && Ec2TagSet.ValueEquals(other.Ec2TagSet)
            && EcsServices.ValueEquals(other.EcsServices)
            && OnPremisesTagSet.ValueEquals(other.OnPremisesTagSet)
            && Ec2DeploymentOptions.ValueEquals(other.Ec2DeploymentOptions)
            && TerminationHookEnabled.ValueEquals(other.TerminationHookEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationName);
        hash.AddValue(CurrentDeploymentGroupName);
        hash.AddValue(NewDeploymentGroupName);
        hash.AddValue(DeploymentConfigName);
        hash.AddValue(Ec2TagFilters);
        hash.AddValue(OnPremisesInstanceTagFilters);
        hash.AddValue(AutoScalingGroups);
        hash.AddValue(ServiceRoleArn);
        hash.AddValue(TriggerConfigurations);
        hash.AddValue(AlarmConfiguration);
        hash.AddValue(AutoRollbackConfiguration);
        hash.AddValue(OutdatedInstancesStrategy);
        hash.AddValue(DeploymentStyle);
        hash.AddValue(BlueGreenDeploymentConfiguration);
        hash.AddValue(LoadBalancerInfo);
        hash.AddValue(Ec2TagSet);
        hash.AddValue(EcsServices);
        hash.AddValue(OnPremisesTagSet);
        hash.AddValue(Ec2DeploymentOptions);
        hash.AddValue(TerminationHookEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record CreateDeploymentGroupInput
{
    /// <summary>
    /// The name of an CodeDeploy application associated with the user or Amazon Web Services account.
    /// </summary>
    [JsonPropertyName("applicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of a new deployment group for the specified application.
    /// </summary>
    [JsonPropertyName("deploymentGroupName")]
    public required string DeploymentGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If specified, the deployment configuration name can be either one of the predefined configurations provided with CodeDeploy or a custom deployment configuration that you create by calling the create deployment configuration operation. CodeDeployDefault.OneAtATime is the default deployment configuration. It is used if a configuration isn't specified for the deployment or deployment group. For more information about the predefined deployment configurations in CodeDeploy, see Working with Deployment Configurations in CodeDeploy in the CodeDeploy User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfigName")]
    public string? DeploymentConfigName { get; init; }

    /// <summary>
    /// The Amazon EC2 tags on which to filter. The deployment group includes Amazon EC2 instances with any of the specified tags. Cannot be used in the same call as ec2TagSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2TagFilters")]
    public IReadOnlyList<Ec2TagFilter>? Ec2TagFilters { get; init; }

    /// <summary>
    /// The on-premises instance tags on which to filter. The deployment group includes on-premises instances with any of the specified tags. Cannot be used in the same call as OnPremisesTagSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onPremisesInstanceTagFilters")]
    public IReadOnlyList<TagFilter>? OnPremisesInstanceTagFilters { get; init; }

    /// <summary>
    /// A list of associated Amazon EC2 Auto Scaling groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroups")]
    public IReadOnlyList<string>? AutoScalingGroups { get; init; }

    /// <summary>
    /// A service role Amazon Resource Name (ARN) that allows CodeDeploy to act on the user's behalf when interacting with Amazon Web Services services.
    /// </summary>
    [JsonPropertyName("serviceRoleArn")]
    public required string ServiceRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about triggers to create when the deployment group is created. For examples, see Create a Trigger for an CodeDeploy Event in the CodeDeploy User Guide.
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

    /// <summary>
    /// The metadata that you apply to CodeDeploy deployment groups to help you organize and categorize them. Each tag consists of a key and an optional value, both of which you define.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2DeploymentOptions")]
    public Ec2DeploymentOptions? Ec2DeploymentOptions { get; init; }

    /// <summary>
    /// This parameter only applies if you are using CodeDeploy with Amazon EC2 Auto Scaling. For more information, see Integrating CodeDeploy with Amazon EC2 Auto Scaling in the CodeDeploy User Guide. Set terminationHookEnabled to true to have CodeDeploy install a termination hook into your Auto Scaling group when you create a deployment group. When this hook is installed, CodeDeploy will perform termination deployments. For information about termination deployments, see Enabling termination deployments during Auto Scaling scale-in events in the CodeDeploy User Guide. For more information about Auto
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminationHookEnabled")]
    public bool? TerminationHookEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDeploymentGroupInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationName.ValueEquals(other.ApplicationName)
            && DeploymentGroupName.ValueEquals(other.DeploymentGroupName)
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
            && Tags.ValueEquals(other.Tags)
            && Ec2DeploymentOptions.ValueEquals(other.Ec2DeploymentOptions)
            && TerminationHookEnabled.ValueEquals(other.TerminationHookEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationName);
        hash.AddValue(DeploymentGroupName);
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
        hash.AddValue(Tags);
        hash.AddValue(Ec2DeploymentOptions);
        hash.AddValue(TerminationHookEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

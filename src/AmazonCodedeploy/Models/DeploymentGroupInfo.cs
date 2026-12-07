using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record DeploymentGroupInfo
{
    /// <summary>
    /// The application name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationName")]
    public string? ApplicationName { get; init; }

    /// <summary>
    /// The deployment group ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentGroupId")]
    public string? DeploymentGroupId { get; init; }

    /// <summary>
    /// The deployment group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentGroupName")]
    public string? DeploymentGroupName { get; init; }

    /// <summary>
    /// The deployment configuration name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfigName")]
    public string? DeploymentConfigName { get; init; }

    /// <summary>
    /// The Amazon EC2 tags on which to filter. The deployment group includes EC2 instances with any of the specified tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2TagFilters")]
    public IReadOnlyList<Ec2TagFilter>? Ec2TagFilters { get; init; }

    /// <summary>
    /// The on-premises instance tags on which to filter. The deployment group includes on-premises instances with any of the specified tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onPremisesInstanceTagFilters")]
    public IReadOnlyList<TagFilter>? OnPremisesInstanceTagFilters { get; init; }

    /// <summary>
    /// A list of associated Auto Scaling groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroups")]
    public IReadOnlyList<AutoScalingGroup>? AutoScalingGroups { get; init; }

    /// <summary>
    /// A service role Amazon Resource Name (ARN) that grants CodeDeploy permission to make calls to Amazon Web Services services on your behalf. For more information, see Create a Service Role for CodeDeploy in the CodeDeploy User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRoleArn")]
    public string? ServiceRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetRevision")]
    public RevisionLocation? TargetRevision { get; init; }

    /// <summary>
    /// Information about triggers associated with the deployment group.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentStyle")]
    public DeploymentStyle? DeploymentStyle { get; init; }

    /// <summary>
    /// Indicates what happens when new Amazon EC2 instances are launched mid-deployment and do not receive the deployed application revision. If this option is set to UPDATE or is unspecified, CodeDeploy initiates one or more 'auto-update outdated instances' deployments to apply the deployed application revision to the new Amazon EC2 instances. If this option is set to IGNORE, CodeDeploy does not initiate a deployment to update the new Amazon EC2 instances. This may result in instances having different revisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outdatedInstancesStrategy")]
    public OutdatedInstancesStrategy? OutdatedInstancesStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueGreenDeploymentConfiguration")]
    public BlueGreenDeploymentConfiguration? BlueGreenDeploymentConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerInfo")]
    public LoadBalancerInfo? LoadBalancerInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSuccessfulDeployment")]
    public LastDeploymentInfo? LastSuccessfulDeployment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastAttemptedDeployment")]
    public LastDeploymentInfo? LastAttemptedDeployment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2TagSet")]
    public Ec2TagSet? Ec2TagSet { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onPremisesTagSet")]
    public OnPremisesTagSet? OnPremisesTagSet { get; init; }

    /// <summary>
    /// The destination platform type for the deployment (Lambda, Server, or ECS).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computePlatform")]
    public ComputePlatformVariantVeytha? ComputePlatform { get; init; }

    /// <summary>
    /// The target Amazon ECS services in the deployment group. This applies only to deployment groups that use the Amazon ECS compute platform. A target Amazon ECS service is specified as an Amazon ECS cluster and service name pair using the format :.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecsServices")]
    public IReadOnlyList<EcsService>? EcsServices { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2DeploymentOptions")]
    public Ec2DeploymentOptions? Ec2DeploymentOptions { get; init; }

    /// <summary>
    /// Indicates whether the deployment group was configured to have CodeDeploy install a termination hook into an Auto Scaling group. For more information about the termination hook, see How Amazon EC2 Auto Scaling works with CodeDeploy in the CodeDeploy User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminationHookEnabled")]
    public bool? TerminationHookEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeploymentGroupInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationName.ValueEquals(other.ApplicationName)
            && DeploymentGroupId.ValueEquals(other.DeploymentGroupId)
            && DeploymentGroupName.ValueEquals(other.DeploymentGroupName)
            && DeploymentConfigName.ValueEquals(other.DeploymentConfigName)
            && Ec2TagFilters.ValueEquals(other.Ec2TagFilters)
            && OnPremisesInstanceTagFilters.ValueEquals(other.OnPremisesInstanceTagFilters)
            && AutoScalingGroups.ValueEquals(other.AutoScalingGroups)
            && ServiceRoleArn.ValueEquals(other.ServiceRoleArn)
            && TargetRevision.ValueEquals(other.TargetRevision)
            && TriggerConfigurations.ValueEquals(other.TriggerConfigurations)
            && AlarmConfiguration.ValueEquals(other.AlarmConfiguration)
            && AutoRollbackConfiguration.ValueEquals(other.AutoRollbackConfiguration)
            && DeploymentStyle.ValueEquals(other.DeploymentStyle)
            && OutdatedInstancesStrategy.ValueEquals(other.OutdatedInstancesStrategy)
            && BlueGreenDeploymentConfiguration.ValueEquals(other.BlueGreenDeploymentConfiguration)
            && LoadBalancerInfo.ValueEquals(other.LoadBalancerInfo)
            && LastSuccessfulDeployment.ValueEquals(other.LastSuccessfulDeployment)
            && LastAttemptedDeployment.ValueEquals(other.LastAttemptedDeployment)
            && Ec2TagSet.ValueEquals(other.Ec2TagSet)
            && OnPremisesTagSet.ValueEquals(other.OnPremisesTagSet)
            && ComputePlatform.ValueEquals(other.ComputePlatform)
            && EcsServices.ValueEquals(other.EcsServices)
            && Ec2DeploymentOptions.ValueEquals(other.Ec2DeploymentOptions)
            && TerminationHookEnabled.ValueEquals(other.TerminationHookEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationName);
        hash.AddValue(DeploymentGroupId);
        hash.AddValue(DeploymentGroupName);
        hash.AddValue(DeploymentConfigName);
        hash.AddValue(Ec2TagFilters);
        hash.AddValue(OnPremisesInstanceTagFilters);
        hash.AddValue(AutoScalingGroups);
        hash.AddValue(ServiceRoleArn);
        hash.AddValue(TargetRevision);
        hash.AddValue(TriggerConfigurations);
        hash.AddValue(AlarmConfiguration);
        hash.AddValue(AutoRollbackConfiguration);
        hash.AddValue(DeploymentStyle);
        hash.AddValue(OutdatedInstancesStrategy);
        hash.AddValue(BlueGreenDeploymentConfiguration);
        hash.AddValue(LoadBalancerInfo);
        hash.AddValue(LastSuccessfulDeployment);
        hash.AddValue(LastAttemptedDeployment);
        hash.AddValue(Ec2TagSet);
        hash.AddValue(OnPremisesTagSet);
        hash.AddValue(ComputePlatform);
        hash.AddValue(EcsServices);
        hash.AddValue(Ec2DeploymentOptions);
        hash.AddValue(TerminationHookEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

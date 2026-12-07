using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record DeploymentInfoAwsCodeDeployDeploymentsApi
{
    /// <summary>
    /// The application name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationName")]
    public string? ApplicationName { get; init; }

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
    /// The unique ID of a deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentId")]
    public string? DeploymentId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previousRevision")]
    public RevisionLocation? PreviousRevision { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public RevisionLocation? Revision { get; init; }

    /// <summary>
    /// The current state of the deployment as a whole.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusDeploymentInfo? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorInformation")]
    public ErrorInformation? ErrorInformation { get; init; }

    /// <summary>
    /// A timestamp that indicates when the deployment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// A timestamp that indicates when the deployment was deployed to the deployment group. In some cases, the reported value of the start time might be later than the complete time. This is due to differences in the clock settings of backend servers that participate in the deployment process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// A timestamp that indicates when the deployment was complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completeTime")]
    public DateTimeOffset? CompleteTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentOverview")]
    public DeploymentOverview? DeploymentOverview { get; init; }

    /// <summary>
    /// A comment about the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The means by which the deployment was created: user: A user created the deployment. autoscaling: Amazon EC2 Auto Scaling created the deployment. codeDeployRollback: A rollback process created the deployment. CodeDeployAutoUpdate: An auto-update process created the deployment when it detected outdated Amazon EC2 instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creator")]
    public Creator? Creator { get; init; }

    /// <summary>
    /// If true, then if an ApplicationStop, BeforeBlockTraffic, or AfterBlockTraffic deployment lifecycle event to an instance fails, then the deployment continues to the next deployment lifecycle event. For example, if ApplicationStop fails, the deployment continues with DownloadBundle. If BeforeBlockTraffic fails, the deployment continues with BlockTraffic. If AfterBlockTraffic fails, the deployment continues with ApplicationStop. If false or not specified, then if a lifecycle event fails during a deployment to an instance, that deployment fails. If deployment to that instance is part of an overall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignoreApplicationStopFailures")]
    public bool? IgnoreApplicationStopFailures { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoRollbackConfiguration")]
    public AutoRollbackConfiguration? AutoRollbackConfiguration { get; init; }

    /// <summary>
    /// Indicates whether only instances that are not running the latest application revision are to be deployed to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateOutdatedInstancesOnly")]
    public bool? UpdateOutdatedInstancesOnly { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollbackInfo")]
    public RollbackInfo? RollbackInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentStyle")]
    public DeploymentStyle? DeploymentStyle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetInstances")]
    public TargetInstances? TargetInstances { get; init; }

    /// <summary>
    /// Indicates whether the wait period set for the termination of instances in the original environment has started. Status is 'false' if the KEEP_ALIVE option is specified. Otherwise, 'true' as soon as the termination wait period starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceTerminationWaitTimeStarted")]
    public bool? InstanceTerminationWaitTimeStarted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blueGreenDeploymentConfiguration")]
    public BlueGreenDeploymentConfiguration? BlueGreenDeploymentConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerInfo")]
    public LoadBalancerInfo? LoadBalancerInfo { get; init; }

    /// <summary>
    /// Provides information about the results of a deployment, such as whether instances in the original environment in a blue/green deployment were not terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalDeploymentStatusInfo")]
    public string? AdditionalDeploymentStatusInfo { get; init; }

    /// <summary>
    /// Information about how CodeDeploy handles files that already exist in a deployment target location but weren't part of the previous successful deployment. DISALLOW: The deployment fails. This is also the default behavior if no option is specified. OVERWRITE: The version of the file from the application revision currently being deployed replaces the version already on the instance. RETAIN: The version of the file already on the instance is kept and used as part of the new deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileExistsBehavior")]
    public FileExistsBehavior? FileExistsBehavior { get; init; }

    /// <summary>
    /// The deployment's type. Valid values are: STANDARD: The deployment installed the specified revision. RESTART: The deployment restarted the application on the target instances using the revision from the deployment group's last successful deployment, without downloading a new revision. This field is absent for deployments created before deploymentMode existed, and for STANDARD deployments. An absent value must not be interpreted as STANDARD; it simply means no value was recorded either way.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentMode")]
    public DeploymentMode? DeploymentMode { get; init; }

    /// <summary>
    /// Messages that contain information about the status of a deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentStatusMessages")]
    public IReadOnlyList<string>? DeploymentStatusMessages { get; init; }

    /// <summary>
    /// The destination platform type for the deployment (Lambda, Server, or ECS).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computePlatform")]
    public ComputePlatformCreateApplicationInput? ComputePlatform { get; init; }

    /// <summary>
    /// The unique ID for an external resource (for example, a CloudFormation stack ID) that is linked to this deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedDeployments")]
    public RelatedDeployments? RelatedDeployments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrideAlarmConfiguration")]
    public AlarmConfiguration? OverrideAlarmConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2DeploymentOptions")]
    public Ec2DeploymentOptions? Ec2DeploymentOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeploymentInfoAwsCodeDeployDeploymentsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationName.ValueEquals(other.ApplicationName)
            && DeploymentGroupName.ValueEquals(other.DeploymentGroupName)
            && DeploymentConfigName.ValueEquals(other.DeploymentConfigName)
            && DeploymentId.ValueEquals(other.DeploymentId)
            && PreviousRevision.ValueEquals(other.PreviousRevision)
            && Revision.ValueEquals(other.Revision)
            && Status.ValueEquals(other.Status)
            && ErrorInformation.ValueEquals(other.ErrorInformation)
            && CreateTime.ValueEquals(other.CreateTime)
            && StartTime.ValueEquals(other.StartTime)
            && CompleteTime.ValueEquals(other.CompleteTime)
            && DeploymentOverview.ValueEquals(other.DeploymentOverview)
            && Description.ValueEquals(other.Description)
            && Creator.ValueEquals(other.Creator)
            && IgnoreApplicationStopFailures.ValueEquals(other.IgnoreApplicationStopFailures)
            && AutoRollbackConfiguration.ValueEquals(other.AutoRollbackConfiguration)
            && UpdateOutdatedInstancesOnly.ValueEquals(other.UpdateOutdatedInstancesOnly)
            && RollbackInfo.ValueEquals(other.RollbackInfo)
            && DeploymentStyle.ValueEquals(other.DeploymentStyle)
            && TargetInstances.ValueEquals(other.TargetInstances)
            && InstanceTerminationWaitTimeStarted.ValueEquals(other.InstanceTerminationWaitTimeStarted)
            && BlueGreenDeploymentConfiguration.ValueEquals(other.BlueGreenDeploymentConfiguration)
            && LoadBalancerInfo.ValueEquals(other.LoadBalancerInfo)
            && AdditionalDeploymentStatusInfo.ValueEquals(other.AdditionalDeploymentStatusInfo)
            && FileExistsBehavior.ValueEquals(other.FileExistsBehavior)
            && DeploymentMode.ValueEquals(other.DeploymentMode)
            && DeploymentStatusMessages.ValueEquals(other.DeploymentStatusMessages)
            && ComputePlatform.ValueEquals(other.ComputePlatform)
            && ExternalId.ValueEquals(other.ExternalId)
            && RelatedDeployments.ValueEquals(other.RelatedDeployments)
            && OverrideAlarmConfiguration.ValueEquals(other.OverrideAlarmConfiguration)
            && Ec2DeploymentOptions.ValueEquals(other.Ec2DeploymentOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationName);
        hash.AddValue(DeploymentGroupName);
        hash.AddValue(DeploymentConfigName);
        hash.AddValue(DeploymentId);
        hash.AddValue(PreviousRevision);
        hash.AddValue(Revision);
        hash.AddValue(Status);
        hash.AddValue(ErrorInformation);
        hash.AddValue(CreateTime);
        hash.AddValue(StartTime);
        hash.AddValue(CompleteTime);
        hash.AddValue(DeploymentOverview);
        hash.AddValue(Description);
        hash.AddValue(Creator);
        hash.AddValue(IgnoreApplicationStopFailures);
        hash.AddValue(AutoRollbackConfiguration);
        hash.AddValue(UpdateOutdatedInstancesOnly);
        hash.AddValue(RollbackInfo);
        hash.AddValue(DeploymentStyle);
        hash.AddValue(TargetInstances);
        hash.AddValue(InstanceTerminationWaitTimeStarted);
        hash.AddValue(BlueGreenDeploymentConfiguration);
        hash.AddValue(LoadBalancerInfo);
        hash.AddValue(AdditionalDeploymentStatusInfo);
        hash.AddValue(FileExistsBehavior);
        hash.AddValue(DeploymentMode);
        hash.AddValue(DeploymentStatusMessages);
        hash.AddValue(ComputePlatform);
        hash.AddValue(ExternalId);
        hash.AddValue(RelatedDeployments);
        hash.AddValue(OverrideAlarmConfiguration);
        hash.AddValue(Ec2DeploymentOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

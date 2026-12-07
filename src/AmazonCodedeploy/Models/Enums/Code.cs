using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// For more information, see Error Codes for CodeDeploy in the CodeDeploy User Guide. The error code: APPLICATION_MISSING: The application was missing. This error code is most likely raised if the application is deleted after the deployment is created, but before it is started. DEPLOYMENT_GROUP_MISSING: The deployment group was missing. This error code is most likely raised if the deployment group is deleted after the deployment is created, but before it is started. HEALTH_CONSTRAINTS: The deployment failed on too many instances to be successfully deployed within the instance health constraints s
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code AgentIssue = new("AGENT_ISSUE");

    public static readonly Code AlarmActive = new("ALARM_ACTIVE");

    public static readonly Code ApplicationMissing = new("APPLICATION_MISSING");

    public static readonly Code AutoscalingValidationError = new("AUTOSCALING_VALIDATION_ERROR");

    public static readonly Code AutoScalingConfiguration = new("AUTO_SCALING_CONFIGURATION");

    public static readonly Code AutoScalingIamRolePermissions = new("AUTO_SCALING_IAM_ROLE_PERMISSIONS");

    public static readonly Code CodedeployResourceCannotBeFound = new("CODEDEPLOY_RESOURCE_CANNOT_BE_FOUND");

    public static readonly Code CustomerApplicationUnhealthy = new("CUSTOMER_APPLICATION_UNHEALTHY");

    public static readonly Code DeploymentGroupMissing = new("DEPLOYMENT_GROUP_MISSING");

    public static readonly Code EcsUpdateError = new("ECS_UPDATE_ERROR");

    public static readonly Code ElasticLoadBalancingInvalid = new("ELASTIC_LOAD_BALANCING_INVALID");

    public static readonly Code ElbInvalidInstance = new("ELB_INVALID_INSTANCE");

    public static readonly Code HealthConstraints = new("HEALTH_CONSTRAINTS");

    public static readonly Code HealthConstraintsInvalid = new("HEALTH_CONSTRAINTS_INVALID");

    public static readonly Code HookExecutionFailure = new("HOOK_EXECUTION_FAILURE");

    public static readonly Code IamRoleMissing = new("IAM_ROLE_MISSING");

    public static readonly Code IamRolePermissions = new("IAM_ROLE_PERMISSIONS");

    public static readonly Code InternalError = new("INTERNAL_ERROR");

    public static readonly Code InvalidEcsService = new("INVALID_ECS_SERVICE");

    public static readonly Code InvalidLambdaConfiguration = new("INVALID_LAMBDA_CONFIGURATION");

    public static readonly Code InvalidLambdaFunction = new("INVALID_LAMBDA_FUNCTION");

    public static readonly Code InvalidRevision = new("INVALID_REVISION");

    public static readonly Code ManualStop = new("MANUAL_STOP");

    public static readonly Code MissingBlueGreenDeploymentConfiguration = new(
        "MISSING_BLUE_GREEN_DEPLOYMENT_CONFIGURATION");

    public static readonly Code MissingElbInformation = new("MISSING_ELB_INFORMATION");

    public static readonly Code MissingGithubToken = new("MISSING_GITHUB_TOKEN");

    public static readonly Code NoEc2Subscription = new("NO_EC2_SUBSCRIPTION");

    public static readonly Code NoInstances = new("NO_INSTANCES");

    public static readonly Code OverMaxInstances = new("OVER_MAX_INSTANCES");

    public static readonly Code ResourceLimitExceeded = new("RESOURCE_LIMIT_EXCEEDED");

    public static readonly Code RevisionMissing = new("REVISION_MISSING");

    public static readonly Code Throttled = new("THROTTLED");

    public static readonly Code Timeout = new("TIMEOUT");

    public static readonly Code CloudformationStackFailure = new("CLOUDFORMATION_STACK_FAILURE");

    public TResult Match<TResult>(Func<TResult> onAgentIssue,
        Func<TResult> onAlarmActive,
        Func<TResult> onApplicationMissing,
        Func<TResult> onAutoscalingValidationError,
        Func<TResult> onAutoScalingConfiguration,
        Func<TResult> onAutoScalingIamRolePermissions,
        Func<TResult> onCodedeployResourceCannotBeFound,
        Func<TResult> onCustomerApplicationUnhealthy,
        Func<TResult> onDeploymentGroupMissing,
        Func<TResult> onEcsUpdateError,
        Func<TResult> onElasticLoadBalancingInvalid,
        Func<TResult> onElbInvalidInstance,
        Func<TResult> onHealthConstraints,
        Func<TResult> onHealthConstraintsInvalid,
        Func<TResult> onHookExecutionFailure,
        Func<TResult> onIamRoleMissing,
        Func<TResult> onIamRolePermissions,
        Func<TResult> onInternalError,
        Func<TResult> onInvalidEcsService,
        Func<TResult> onInvalidLambdaConfiguration,
        Func<TResult> onInvalidLambdaFunction,
        Func<TResult> onInvalidRevision,
        Func<TResult> onManualStop,
        Func<TResult> onMissingBlueGreenDeploymentConfiguration,
        Func<TResult> onMissingElbInformation,
        Func<TResult> onMissingGithubToken,
        Func<TResult> onNoEc2Subscription,
        Func<TResult> onNoInstances,
        Func<TResult> onOverMaxInstances,
        Func<TResult> onResourceLimitExceeded,
        Func<TResult> onRevisionMissing,
        Func<TResult> onThrottled,
        Func<TResult> onTimeout,
        Func<TResult> onCloudformationStackFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AgentIssue => onAgentIssue(),
            _ when this == AlarmActive => onAlarmActive(),
            _ when this == ApplicationMissing => onApplicationMissing(),
            _ when this == AutoscalingValidationError => onAutoscalingValidationError(),
            _ when this == AutoScalingConfiguration => onAutoScalingConfiguration(),
            _ when this == AutoScalingIamRolePermissions => onAutoScalingIamRolePermissions(),
            _ when this == CodedeployResourceCannotBeFound => onCodedeployResourceCannotBeFound(),
            _ when this == CustomerApplicationUnhealthy => onCustomerApplicationUnhealthy(),
            _ when this == DeploymentGroupMissing => onDeploymentGroupMissing(),
            _ when this == EcsUpdateError => onEcsUpdateError(),
            _ when this == ElasticLoadBalancingInvalid => onElasticLoadBalancingInvalid(),
            _ when this == ElbInvalidInstance => onElbInvalidInstance(),
            _ when this == HealthConstraints => onHealthConstraints(),
            _ when this == HealthConstraintsInvalid => onHealthConstraintsInvalid(),
            _ when this == HookExecutionFailure => onHookExecutionFailure(),
            _ when this == IamRoleMissing => onIamRoleMissing(),
            _ when this == IamRolePermissions => onIamRolePermissions(),
            _ when this == InternalError => onInternalError(),
            _ when this == InvalidEcsService => onInvalidEcsService(),
            _ when this == InvalidLambdaConfiguration => onInvalidLambdaConfiguration(),
            _ when this == InvalidLambdaFunction => onInvalidLambdaFunction(),
            _ when this == InvalidRevision => onInvalidRevision(),
            _ when this == ManualStop => onManualStop(),
            _ when this == MissingBlueGreenDeploymentConfiguration => onMissingBlueGreenDeploymentConfiguration(),
            _ when this == MissingElbInformation => onMissingElbInformation(),
            _ when this == MissingGithubToken => onMissingGithubToken(),
            _ when this == NoEc2Subscription => onNoEc2Subscription(),
            _ when this == NoInstances => onNoInstances(),
            _ when this == OverMaxInstances => onOverMaxInstances(),
            _ when this == ResourceLimitExceeded => onResourceLimitExceeded(),
            _ when this == RevisionMissing => onRevisionMissing(),
            _ when this == Throttled => onThrottled(),
            _ when this == Timeout => onTimeout(),
            _ when this == CloudformationStackFailure => onCloudformationStackFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgentIssue,
        Action onAlarmActive,
        Action onApplicationMissing,
        Action onAutoscalingValidationError,
        Action onAutoScalingConfiguration,
        Action onAutoScalingIamRolePermissions,
        Action onCodedeployResourceCannotBeFound,
        Action onCustomerApplicationUnhealthy,
        Action onDeploymentGroupMissing,
        Action onEcsUpdateError,
        Action onElasticLoadBalancingInvalid,
        Action onElbInvalidInstance,
        Action onHealthConstraints,
        Action onHealthConstraintsInvalid,
        Action onHookExecutionFailure,
        Action onIamRoleMissing,
        Action onIamRolePermissions,
        Action onInternalError,
        Action onInvalidEcsService,
        Action onInvalidLambdaConfiguration,
        Action onInvalidLambdaFunction,
        Action onInvalidRevision,
        Action onManualStop,
        Action onMissingBlueGreenDeploymentConfiguration,
        Action onMissingElbInformation,
        Action onMissingGithubToken,
        Action onNoEc2Subscription,
        Action onNoInstances,
        Action onOverMaxInstances,
        Action onResourceLimitExceeded,
        Action onRevisionMissing,
        Action onThrottled,
        Action onTimeout,
        Action onCloudformationStackFailure,
        Action<string> otherwise)
    {
        if (this == AgentIssue) onAgentIssue();
        else if (this == AlarmActive) onAlarmActive();
        else if (this == ApplicationMissing) onApplicationMissing();
        else if (this == AutoscalingValidationError) onAutoscalingValidationError();
        else if (this == AutoScalingConfiguration) onAutoScalingConfiguration();
        else if (this == AutoScalingIamRolePermissions) onAutoScalingIamRolePermissions();
        else if (this == CodedeployResourceCannotBeFound) onCodedeployResourceCannotBeFound();
        else if (this == CustomerApplicationUnhealthy) onCustomerApplicationUnhealthy();
        else if (this == DeploymentGroupMissing) onDeploymentGroupMissing();
        else if (this == EcsUpdateError) onEcsUpdateError();
        else if (this == ElasticLoadBalancingInvalid) onElasticLoadBalancingInvalid();
        else if (this == ElbInvalidInstance) onElbInvalidInstance();
        else if (this == HealthConstraints) onHealthConstraints();
        else if (this == HealthConstraintsInvalid) onHealthConstraintsInvalid();
        else if (this == HookExecutionFailure) onHookExecutionFailure();
        else if (this == IamRoleMissing) onIamRoleMissing();
        else if (this == IamRolePermissions) onIamRolePermissions();
        else if (this == InternalError) onInternalError();
        else if (this == InvalidEcsService) onInvalidEcsService();
        else if (this == InvalidLambdaConfiguration) onInvalidLambdaConfiguration();
        else if (this == InvalidLambdaFunction) onInvalidLambdaFunction();
        else if (this == InvalidRevision) onInvalidRevision();
        else if (this == ManualStop) onManualStop();
        else if (this == MissingBlueGreenDeploymentConfiguration) onMissingBlueGreenDeploymentConfiguration();
        else if (this == MissingElbInformation) onMissingElbInformation();
        else if (this == MissingGithubToken) onMissingGithubToken();
        else if (this == NoEc2Subscription) onNoEc2Subscription();
        else if (this == NoInstances) onNoInstances();
        else if (this == OverMaxInstances) onOverMaxInstances();
        else if (this == ResourceLimitExceeded) onResourceLimitExceeded();
        else if (this == RevisionMissing) onRevisionMissing();
        else if (this == Throttled) onThrottled();
        else if (this == Timeout) onTimeout();
        else if (this == CloudformationStackFailure) onCloudformationStackFailure();
        else otherwise(Value);
    }
}

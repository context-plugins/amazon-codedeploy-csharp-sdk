using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The means by which the deployment was created: user: A user created the deployment. autoscaling: Amazon EC2 Auto Scaling created the deployment. codeDeployRollback: A rollback process created the deployment. CodeDeployAutoUpdate: An auto-update process created the deployment when it detected outdated Amazon EC2 instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Creator>))]
public sealed class Creator : OpenStringEnum<Creator>
{
    private Creator(string value) : base(value)
    {
    }

    public static readonly Creator User = new("user");

    public static readonly Creator Autoscaling = new("autoscaling");

    public static readonly Creator CodeDeployRollback = new("codeDeployRollback");

    public static readonly Creator CodeDeploy = new("CodeDeploy");

    public static readonly Creator CodeDeployAutoUpdate = new("CodeDeployAutoUpdate");

    public static readonly Creator CloudFormation = new("CloudFormation");

    public static readonly Creator CloudFormationRollback = new("CloudFormationRollback");

    public static readonly Creator AutoscalingTermination = new("autoscalingTermination");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onAutoscaling,
        Func<TResult> onCodeDeployRollback,
        Func<TResult> onCodeDeploy,
        Func<TResult> onCodeDeployAutoUpdate,
        Func<TResult> onCloudFormation,
        Func<TResult> onCloudFormationRollback,
        Func<TResult> onAutoscalingTermination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Autoscaling => onAutoscaling(),
            _ when this == CodeDeployRollback => onCodeDeployRollback(),
            _ when this == CodeDeploy => onCodeDeploy(),
            _ when this == CodeDeployAutoUpdate => onCodeDeployAutoUpdate(),
            _ when this == CloudFormation => onCloudFormation(),
            _ when this == CloudFormationRollback => onCloudFormationRollback(),
            _ when this == AutoscalingTermination => onAutoscalingTermination(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser,
        Action onAutoscaling,
        Action onCodeDeployRollback,
        Action onCodeDeploy,
        Action onCodeDeployAutoUpdate,
        Action onCloudFormation,
        Action onCloudFormationRollback,
        Action onAutoscalingTermination,
        Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Autoscaling) onAutoscaling();
        else if (this == CodeDeployRollback) onCodeDeployRollback();
        else if (this == CodeDeploy) onCodeDeploy();
        else if (this == CodeDeployAutoUpdate) onCodeDeployAutoUpdate();
        else if (this == CloudFormation) onCloudFormation();
        else if (this == CloudFormationRollback) onCloudFormationRollback();
        else if (this == AutoscalingTermination) onAutoscalingTermination();
        else otherwise(Value);
    }
}

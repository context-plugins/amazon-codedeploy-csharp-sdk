using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The deployment type that is specific to the deployment's compute platform or deployments initiated by a CloudFormation stack update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentTargetType>))]
public sealed class DeploymentTargetType : OpenStringEnum<DeploymentTargetType>
{
    private DeploymentTargetType(string value) : base(value)
    {
    }

    public static readonly DeploymentTargetType InstanceTarget = new("InstanceTarget");

    public static readonly DeploymentTargetType LambdaTarget = new("LambdaTarget");

    public static readonly DeploymentTargetType EcsTarget = new("ECSTarget");

    public static readonly DeploymentTargetType CloudFormationTarget = new("CloudFormationTarget");

    public TResult Match<TResult>(Func<TResult> onInstanceTarget,
        Func<TResult> onLambdaTarget,
        Func<TResult> onEcsTarget,
        Func<TResult> onCloudFormationTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceTarget => onInstanceTarget(),
            _ when this == LambdaTarget => onLambdaTarget(),
            _ when this == EcsTarget => onEcsTarget(),
            _ when this == CloudFormationTarget => onCloudFormationTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceTarget,
        Action onLambdaTarget,
        Action onEcsTarget,
        Action onCloudFormationTarget,
        Action<string> otherwise)
    {
        if (this == InstanceTarget) onInstanceTarget();
        else if (this == LambdaTarget) onLambdaTarget();
        else if (this == EcsTarget) onEcsTarget();
        else if (this == CloudFormationTarget) onCloudFormationTarget();
        else otherwise(Value);
    }
}

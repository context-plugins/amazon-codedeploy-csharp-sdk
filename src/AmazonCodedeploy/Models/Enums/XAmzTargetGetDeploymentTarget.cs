using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDeploymentTarget>))]
public sealed class XAmzTargetGetDeploymentTarget : OpenStringEnum<XAmzTargetGetDeploymentTarget>
{
    private XAmzTargetGetDeploymentTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDeploymentTarget CodeDeploy20141006GetDeploymentTarget = new(
        "CodeDeploy_20141006.GetDeploymentTarget");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006GetDeploymentTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006GetDeploymentTarget => onCodeDeploy20141006GetDeploymentTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006GetDeploymentTarget, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006GetDeploymentTarget) onCodeDeploy20141006GetDeploymentTarget();
        else otherwise(Value);
    }
}

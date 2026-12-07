using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDeploymentInstance>))]
public sealed class XAmzTargetGetDeploymentInstance : OpenStringEnum<XAmzTargetGetDeploymentInstance>
{
    private XAmzTargetGetDeploymentInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDeploymentInstance CodeDeploy20141006GetDeploymentInstance = new(
        "CodeDeploy_20141006.GetDeploymentInstance");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006GetDeploymentInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006GetDeploymentInstance => onCodeDeploy20141006GetDeploymentInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006GetDeploymentInstance, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006GetDeploymentInstance) onCodeDeploy20141006GetDeploymentInstance();
        else otherwise(Value);
    }
}

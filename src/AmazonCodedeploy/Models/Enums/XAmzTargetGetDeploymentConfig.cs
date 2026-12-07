using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDeploymentConfig>))]
public sealed class XAmzTargetGetDeploymentConfig : OpenStringEnum<XAmzTargetGetDeploymentConfig>
{
    private XAmzTargetGetDeploymentConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDeploymentConfig CodeDeploy20141006GetDeploymentConfig = new(
        "CodeDeploy_20141006.GetDeploymentConfig");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006GetDeploymentConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006GetDeploymentConfig => onCodeDeploy20141006GetDeploymentConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006GetDeploymentConfig, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006GetDeploymentConfig) onCodeDeploy20141006GetDeploymentConfig();
        else otherwise(Value);
    }
}

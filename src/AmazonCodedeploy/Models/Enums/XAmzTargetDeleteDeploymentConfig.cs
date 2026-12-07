using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDeploymentConfig>))]
public sealed class XAmzTargetDeleteDeploymentConfig : OpenStringEnum<XAmzTargetDeleteDeploymentConfig>
{
    private XAmzTargetDeleteDeploymentConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDeploymentConfig CodeDeploy20141006DeleteDeploymentConfig = new(
        "CodeDeploy_20141006.DeleteDeploymentConfig");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006DeleteDeploymentConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006DeleteDeploymentConfig => onCodeDeploy20141006DeleteDeploymentConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006DeleteDeploymentConfig, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006DeleteDeploymentConfig) onCodeDeploy20141006DeleteDeploymentConfig();
        else otherwise(Value);
    }
}

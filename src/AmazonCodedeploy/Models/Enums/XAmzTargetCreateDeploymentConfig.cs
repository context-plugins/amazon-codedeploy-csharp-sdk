using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateDeploymentConfig>))]
public sealed class XAmzTargetCreateDeploymentConfig : OpenStringEnum<XAmzTargetCreateDeploymentConfig>
{
    private XAmzTargetCreateDeploymentConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateDeploymentConfig CodeDeploy20141006CreateDeploymentConfig = new(
        "CodeDeploy_20141006.CreateDeploymentConfig");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006CreateDeploymentConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006CreateDeploymentConfig => onCodeDeploy20141006CreateDeploymentConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006CreateDeploymentConfig, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006CreateDeploymentConfig) onCodeDeploy20141006CreateDeploymentConfig();
        else otherwise(Value);
    }
}

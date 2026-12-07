using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDeploymentConfigs>))]
public sealed class XAmzTargetListDeploymentConfigs : OpenStringEnum<XAmzTargetListDeploymentConfigs>
{
    private XAmzTargetListDeploymentConfigs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDeploymentConfigs CodeDeploy20141006ListDeploymentConfigs = new(
        "CodeDeploy_20141006.ListDeploymentConfigs");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListDeploymentConfigs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListDeploymentConfigs => onCodeDeploy20141006ListDeploymentConfigs(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListDeploymentConfigs, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListDeploymentConfigs) onCodeDeploy20141006ListDeploymentConfigs();
        else otherwise(Value);
    }
}

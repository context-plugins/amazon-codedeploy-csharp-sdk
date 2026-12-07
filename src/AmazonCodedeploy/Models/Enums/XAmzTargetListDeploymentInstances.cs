using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDeploymentInstances>))]
public sealed class XAmzTargetListDeploymentInstances : OpenStringEnum<XAmzTargetListDeploymentInstances>
{
    private XAmzTargetListDeploymentInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDeploymentInstances CodeDeploy20141006ListDeploymentInstances = new(
        "CodeDeploy_20141006.ListDeploymentInstances");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListDeploymentInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListDeploymentInstances => onCodeDeploy20141006ListDeploymentInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListDeploymentInstances, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListDeploymentInstances) onCodeDeploy20141006ListDeploymentInstances();
        else otherwise(Value);
    }
}

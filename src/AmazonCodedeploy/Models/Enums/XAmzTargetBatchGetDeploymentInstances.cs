using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetDeploymentInstances>))]
public sealed class XAmzTargetBatchGetDeploymentInstances : OpenStringEnum<XAmzTargetBatchGetDeploymentInstances>
{
    private XAmzTargetBatchGetDeploymentInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetDeploymentInstances CodeDeploy20141006BatchGetDeploymentInstances = new(
        "CodeDeploy_20141006.BatchGetDeploymentInstances");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006BatchGetDeploymentInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006BatchGetDeploymentInstances => onCodeDeploy20141006BatchGetDeploymentInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006BatchGetDeploymentInstances, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006BatchGetDeploymentInstances) onCodeDeploy20141006BatchGetDeploymentInstances();
        else otherwise(Value);
    }
}

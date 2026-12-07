using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetDeploymentGroups>))]
public sealed class XAmzTargetBatchGetDeploymentGroups : OpenStringEnum<XAmzTargetBatchGetDeploymentGroups>
{
    private XAmzTargetBatchGetDeploymentGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetDeploymentGroups CodeDeploy20141006BatchGetDeploymentGroups = new(
        "CodeDeploy_20141006.BatchGetDeploymentGroups");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006BatchGetDeploymentGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006BatchGetDeploymentGroups => onCodeDeploy20141006BatchGetDeploymentGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006BatchGetDeploymentGroups, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006BatchGetDeploymentGroups) onCodeDeploy20141006BatchGetDeploymentGroups();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetDeploymentTargets>))]
public sealed class XAmzTargetBatchGetDeploymentTargets : OpenStringEnum<XAmzTargetBatchGetDeploymentTargets>
{
    private XAmzTargetBatchGetDeploymentTargets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetDeploymentTargets CodeDeploy20141006BatchGetDeploymentTargets = new(
        "CodeDeploy_20141006.BatchGetDeploymentTargets");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006BatchGetDeploymentTargets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006BatchGetDeploymentTargets => onCodeDeploy20141006BatchGetDeploymentTargets(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006BatchGetDeploymentTargets, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006BatchGetDeploymentTargets) onCodeDeploy20141006BatchGetDeploymentTargets();
        else otherwise(Value);
    }
}

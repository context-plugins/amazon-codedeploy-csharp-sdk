using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetDeployments>))]
public sealed class XAmzTargetBatchGetDeployments : OpenStringEnum<XAmzTargetBatchGetDeployments>
{
    private XAmzTargetBatchGetDeployments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetDeployments CodeDeploy20141006BatchGetDeployments = new(
        "CodeDeploy_20141006.BatchGetDeployments");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006BatchGetDeployments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006BatchGetDeployments => onCodeDeploy20141006BatchGetDeployments(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006BatchGetDeployments, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006BatchGetDeployments) onCodeDeploy20141006BatchGetDeployments();
        else otherwise(Value);
    }
}

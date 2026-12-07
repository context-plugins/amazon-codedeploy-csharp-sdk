using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetOnPremisesInstances>))]
public sealed class XAmzTargetBatchGetOnPremisesInstances : OpenStringEnum<XAmzTargetBatchGetOnPremisesInstances>
{
    private XAmzTargetBatchGetOnPremisesInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetOnPremisesInstances CodeDeploy20141006BatchGetOnPremisesInstances = new(
        "CodeDeploy_20141006.BatchGetOnPremisesInstances");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006BatchGetOnPremisesInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006BatchGetOnPremisesInstances => onCodeDeploy20141006BatchGetOnPremisesInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006BatchGetOnPremisesInstances, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006BatchGetOnPremisesInstances) onCodeDeploy20141006BatchGetOnPremisesInstances();
        else otherwise(Value);
    }
}

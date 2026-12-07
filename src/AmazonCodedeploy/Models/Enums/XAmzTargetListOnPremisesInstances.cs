using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListOnPremisesInstances>))]
public sealed class XAmzTargetListOnPremisesInstances : OpenStringEnum<XAmzTargetListOnPremisesInstances>
{
    private XAmzTargetListOnPremisesInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListOnPremisesInstances CodeDeploy20141006ListOnPremisesInstances = new(
        "CodeDeploy_20141006.ListOnPremisesInstances");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListOnPremisesInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListOnPremisesInstances => onCodeDeploy20141006ListOnPremisesInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListOnPremisesInstances, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListOnPremisesInstances) onCodeDeploy20141006ListOnPremisesInstances();
        else otherwise(Value);
    }
}

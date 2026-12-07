using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeregisterOnPremisesInstance>))]
public sealed class XAmzTargetDeregisterOnPremisesInstance : OpenStringEnum<XAmzTargetDeregisterOnPremisesInstance>
{
    private XAmzTargetDeregisterOnPremisesInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeregisterOnPremisesInstance CodeDeploy20141006DeregisterOnPremisesInstance = new(
        "CodeDeploy_20141006.DeregisterOnPremisesInstance");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006DeregisterOnPremisesInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006DeregisterOnPremisesInstance => onCodeDeploy20141006DeregisterOnPremisesInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006DeregisterOnPremisesInstance, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006DeregisterOnPremisesInstance) onCodeDeploy20141006DeregisterOnPremisesInstance();
        else otherwise(Value);
    }
}

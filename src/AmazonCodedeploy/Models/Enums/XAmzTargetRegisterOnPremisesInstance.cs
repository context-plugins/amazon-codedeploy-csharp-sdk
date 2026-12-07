using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterOnPremisesInstance>))]
public sealed class XAmzTargetRegisterOnPremisesInstance : OpenStringEnum<XAmzTargetRegisterOnPremisesInstance>
{
    private XAmzTargetRegisterOnPremisesInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterOnPremisesInstance CodeDeploy20141006RegisterOnPremisesInstance = new(
        "CodeDeploy_20141006.RegisterOnPremisesInstance");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006RegisterOnPremisesInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006RegisterOnPremisesInstance => onCodeDeploy20141006RegisterOnPremisesInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006RegisterOnPremisesInstance, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006RegisterOnPremisesInstance) onCodeDeploy20141006RegisterOnPremisesInstance();
        else otherwise(Value);
    }
}

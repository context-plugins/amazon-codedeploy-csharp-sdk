using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetOnPremisesInstance>))]
public sealed class XAmzTargetGetOnPremisesInstance : OpenStringEnum<XAmzTargetGetOnPremisesInstance>
{
    private XAmzTargetGetOnPremisesInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetOnPremisesInstance CodeDeploy20141006GetOnPremisesInstance = new(
        "CodeDeploy_20141006.GetOnPremisesInstance");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006GetOnPremisesInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006GetOnPremisesInstance => onCodeDeploy20141006GetOnPremisesInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006GetOnPremisesInstance, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006GetOnPremisesInstance) onCodeDeploy20141006GetOnPremisesInstance();
        else otherwise(Value);
    }
}

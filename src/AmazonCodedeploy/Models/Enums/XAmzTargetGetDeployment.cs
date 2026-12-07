using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDeployment>))]
public sealed class XAmzTargetGetDeployment : OpenStringEnum<XAmzTargetGetDeployment>
{
    private XAmzTargetGetDeployment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDeployment CodeDeploy20141006GetDeployment = new(
        "CodeDeploy_20141006.GetDeployment");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006GetDeployment, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006GetDeployment => onCodeDeploy20141006GetDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006GetDeployment, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006GetDeployment) onCodeDeploy20141006GetDeployment();
        else otherwise(Value);
    }
}

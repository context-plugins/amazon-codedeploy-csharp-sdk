using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateDeployment>))]
public sealed class XAmzTargetCreateDeployment : OpenStringEnum<XAmzTargetCreateDeployment>
{
    private XAmzTargetCreateDeployment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateDeployment CodeDeploy20141006CreateDeployment = new(
        "CodeDeploy_20141006.CreateDeployment");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006CreateDeployment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006CreateDeployment => onCodeDeploy20141006CreateDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006CreateDeployment, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006CreateDeployment) onCodeDeploy20141006CreateDeployment();
        else otherwise(Value);
    }
}

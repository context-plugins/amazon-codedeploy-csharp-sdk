using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetContinueDeployment>))]
public sealed class XAmzTargetContinueDeployment : OpenStringEnum<XAmzTargetContinueDeployment>
{
    private XAmzTargetContinueDeployment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetContinueDeployment CodeDeploy20141006ContinueDeployment = new(
        "CodeDeploy_20141006.ContinueDeployment");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ContinueDeployment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ContinueDeployment => onCodeDeploy20141006ContinueDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ContinueDeployment, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ContinueDeployment) onCodeDeploy20141006ContinueDeployment();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopDeployment>))]
public sealed class XAmzTargetStopDeployment : OpenStringEnum<XAmzTargetStopDeployment>
{
    private XAmzTargetStopDeployment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopDeployment CodeDeploy20141006StopDeployment = new(
        "CodeDeploy_20141006.StopDeployment");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006StopDeployment, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006StopDeployment => onCodeDeploy20141006StopDeployment(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006StopDeployment, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006StopDeployment) onCodeDeploy20141006StopDeployment();
        else otherwise(Value);
    }
}

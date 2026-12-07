using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApplication>))]
public sealed class XAmzTargetUpdateApplication : OpenStringEnum<XAmzTargetUpdateApplication>
{
    private XAmzTargetUpdateApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApplication CodeDeploy20141006UpdateApplication = new(
        "CodeDeploy_20141006.UpdateApplication");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006UpdateApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006UpdateApplication => onCodeDeploy20141006UpdateApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006UpdateApplication, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006UpdateApplication) onCodeDeploy20141006UpdateApplication();
        else otherwise(Value);
    }
}

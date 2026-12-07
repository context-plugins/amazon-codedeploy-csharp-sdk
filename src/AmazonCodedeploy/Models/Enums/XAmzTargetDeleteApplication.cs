using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApplication>))]
public sealed class XAmzTargetDeleteApplication : OpenStringEnum<XAmzTargetDeleteApplication>
{
    private XAmzTargetDeleteApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApplication CodeDeploy20141006DeleteApplication = new(
        "CodeDeploy_20141006.DeleteApplication");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006DeleteApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006DeleteApplication => onCodeDeploy20141006DeleteApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006DeleteApplication, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006DeleteApplication) onCodeDeploy20141006DeleteApplication();
        else otherwise(Value);
    }
}

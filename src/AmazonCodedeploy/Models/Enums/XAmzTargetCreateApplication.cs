using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateApplication>))]
public sealed class XAmzTargetCreateApplication : OpenStringEnum<XAmzTargetCreateApplication>
{
    private XAmzTargetCreateApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateApplication CodeDeploy20141006CreateApplication = new(
        "CodeDeploy_20141006.CreateApplication");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006CreateApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006CreateApplication => onCodeDeploy20141006CreateApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006CreateApplication, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006CreateApplication) onCodeDeploy20141006CreateApplication();
        else otherwise(Value);
    }
}

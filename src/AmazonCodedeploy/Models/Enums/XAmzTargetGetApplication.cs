using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetApplication>))]
public sealed class XAmzTargetGetApplication : OpenStringEnum<XAmzTargetGetApplication>
{
    private XAmzTargetGetApplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetApplication CodeDeploy20141006GetApplication = new(
        "CodeDeploy_20141006.GetApplication");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006GetApplication, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006GetApplication => onCodeDeploy20141006GetApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006GetApplication, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006GetApplication) onCodeDeploy20141006GetApplication();
        else otherwise(Value);
    }
}

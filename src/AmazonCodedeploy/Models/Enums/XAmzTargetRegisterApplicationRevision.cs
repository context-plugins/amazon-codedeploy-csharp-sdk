using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterApplicationRevision>))]
public sealed class XAmzTargetRegisterApplicationRevision : OpenStringEnum<XAmzTargetRegisterApplicationRevision>
{
    private XAmzTargetRegisterApplicationRevision(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterApplicationRevision CodeDeploy20141006RegisterApplicationRevision = new(
        "CodeDeploy_20141006.RegisterApplicationRevision");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006RegisterApplicationRevision,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006RegisterApplicationRevision => onCodeDeploy20141006RegisterApplicationRevision(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006RegisterApplicationRevision, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006RegisterApplicationRevision) onCodeDeploy20141006RegisterApplicationRevision();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetApplicationRevision>))]
public sealed class XAmzTargetGetApplicationRevision : OpenStringEnum<XAmzTargetGetApplicationRevision>
{
    private XAmzTargetGetApplicationRevision(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetApplicationRevision CodeDeploy20141006GetApplicationRevision = new(
        "CodeDeploy_20141006.GetApplicationRevision");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006GetApplicationRevision,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006GetApplicationRevision => onCodeDeploy20141006GetApplicationRevision(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006GetApplicationRevision, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006GetApplicationRevision) onCodeDeploy20141006GetApplicationRevision();
        else otherwise(Value);
    }
}

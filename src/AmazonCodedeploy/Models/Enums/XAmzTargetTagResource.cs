using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource CodeDeploy20141006TagResource = new("CodeDeploy_20141006.TagResource");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006TagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006TagResource => onCodeDeploy20141006TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006TagResource, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006TagResource) onCodeDeploy20141006TagResource();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource CodeDeploy20141006UntagResource = new(
        "CodeDeploy_20141006.UntagResource");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006UntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006UntagResource => onCodeDeploy20141006UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006UntagResource, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006UntagResource) onCodeDeploy20141006UntagResource();
        else otherwise(Value);
    }
}

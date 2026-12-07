using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource CodeDeploy20141006ListTagsForResource = new(
        "CodeDeploy_20141006.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListTagsForResource => onCodeDeploy20141006ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListTagsForResource, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListTagsForResource) onCodeDeploy20141006ListTagsForResource();
        else otherwise(Value);
    }
}

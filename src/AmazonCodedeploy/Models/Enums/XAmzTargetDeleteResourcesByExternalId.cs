using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteResourcesByExternalId>))]
public sealed class XAmzTargetDeleteResourcesByExternalId : OpenStringEnum<XAmzTargetDeleteResourcesByExternalId>
{
    private XAmzTargetDeleteResourcesByExternalId(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteResourcesByExternalId CodeDeploy20141006DeleteResourcesByExternalId = new(
        "CodeDeploy_20141006.DeleteResourcesByExternalId");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006DeleteResourcesByExternalId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006DeleteResourcesByExternalId => onCodeDeploy20141006DeleteResourcesByExternalId(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006DeleteResourcesByExternalId, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006DeleteResourcesByExternalId) onCodeDeploy20141006DeleteResourcesByExternalId();
        else otherwise(Value);
    }
}

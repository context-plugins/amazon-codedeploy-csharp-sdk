using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationRevisions>))]
public sealed class XAmzTargetListApplicationRevisions : OpenStringEnum<XAmzTargetListApplicationRevisions>
{
    private XAmzTargetListApplicationRevisions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationRevisions CodeDeploy20141006ListApplicationRevisions = new(
        "CodeDeploy_20141006.ListApplicationRevisions");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListApplicationRevisions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListApplicationRevisions => onCodeDeploy20141006ListApplicationRevisions(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListApplicationRevisions, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListApplicationRevisions) onCodeDeploy20141006ListApplicationRevisions();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetApplicationRevisions>))]
public sealed class XAmzTargetBatchGetApplicationRevisions : OpenStringEnum<XAmzTargetBatchGetApplicationRevisions>
{
    private XAmzTargetBatchGetApplicationRevisions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetApplicationRevisions CodeDeploy20141006BatchGetApplicationRevisions = new(
        "CodeDeploy_20141006.BatchGetApplicationRevisions");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006BatchGetApplicationRevisions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006BatchGetApplicationRevisions => onCodeDeploy20141006BatchGetApplicationRevisions(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006BatchGetApplicationRevisions, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006BatchGetApplicationRevisions) onCodeDeploy20141006BatchGetApplicationRevisions();
        else otherwise(Value);
    }
}

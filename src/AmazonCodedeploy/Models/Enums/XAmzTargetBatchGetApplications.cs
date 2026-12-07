using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchGetApplications>))]
public sealed class XAmzTargetBatchGetApplications : OpenStringEnum<XAmzTargetBatchGetApplications>
{
    private XAmzTargetBatchGetApplications(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchGetApplications CodeDeploy20141006BatchGetApplications = new(
        "CodeDeploy_20141006.BatchGetApplications");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006BatchGetApplications,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006BatchGetApplications => onCodeDeploy20141006BatchGetApplications(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006BatchGetApplications, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006BatchGetApplications) onCodeDeploy20141006BatchGetApplications();
        else otherwise(Value);
    }
}

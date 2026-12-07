using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplications>))]
public sealed class XAmzTargetListApplications : OpenStringEnum<XAmzTargetListApplications>
{
    private XAmzTargetListApplications(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplications CodeDeploy20141006ListApplications = new(
        "CodeDeploy_20141006.ListApplications");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListApplications,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListApplications => onCodeDeploy20141006ListApplications(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListApplications, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListApplications) onCodeDeploy20141006ListApplications();
        else otherwise(Value);
    }
}

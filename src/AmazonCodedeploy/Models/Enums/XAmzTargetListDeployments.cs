using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDeployments>))]
public sealed class XAmzTargetListDeployments : OpenStringEnum<XAmzTargetListDeployments>
{
    private XAmzTargetListDeployments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDeployments CodeDeploy20141006ListDeployments = new(
        "CodeDeploy_20141006.ListDeployments");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListDeployments, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListDeployments => onCodeDeploy20141006ListDeployments(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListDeployments, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListDeployments) onCodeDeploy20141006ListDeployments();
        else otherwise(Value);
    }
}

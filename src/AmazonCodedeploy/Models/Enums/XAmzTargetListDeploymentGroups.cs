using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDeploymentGroups>))]
public sealed class XAmzTargetListDeploymentGroups : OpenStringEnum<XAmzTargetListDeploymentGroups>
{
    private XAmzTargetListDeploymentGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDeploymentGroups CodeDeploy20141006ListDeploymentGroups = new(
        "CodeDeploy_20141006.ListDeploymentGroups");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListDeploymentGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListDeploymentGroups => onCodeDeploy20141006ListDeploymentGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListDeploymentGroups, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListDeploymentGroups) onCodeDeploy20141006ListDeploymentGroups();
        else otherwise(Value);
    }
}

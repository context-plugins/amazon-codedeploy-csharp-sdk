using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDeploymentTargets>))]
public sealed class XAmzTargetListDeploymentTargets : OpenStringEnum<XAmzTargetListDeploymentTargets>
{
    private XAmzTargetListDeploymentTargets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDeploymentTargets CodeDeploy20141006ListDeploymentTargets = new(
        "CodeDeploy_20141006.ListDeploymentTargets");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006ListDeploymentTargets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006ListDeploymentTargets => onCodeDeploy20141006ListDeploymentTargets(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006ListDeploymentTargets, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006ListDeploymentTargets) onCodeDeploy20141006ListDeploymentTargets();
        else otherwise(Value);
    }
}

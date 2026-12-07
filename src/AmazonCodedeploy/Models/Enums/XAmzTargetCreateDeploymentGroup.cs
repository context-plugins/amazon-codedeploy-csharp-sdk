using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateDeploymentGroup>))]
public sealed class XAmzTargetCreateDeploymentGroup : OpenStringEnum<XAmzTargetCreateDeploymentGroup>
{
    private XAmzTargetCreateDeploymentGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateDeploymentGroup CodeDeploy20141006CreateDeploymentGroup = new(
        "CodeDeploy_20141006.CreateDeploymentGroup");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006CreateDeploymentGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006CreateDeploymentGroup => onCodeDeploy20141006CreateDeploymentGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006CreateDeploymentGroup, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006CreateDeploymentGroup) onCodeDeploy20141006CreateDeploymentGroup();
        else otherwise(Value);
    }
}

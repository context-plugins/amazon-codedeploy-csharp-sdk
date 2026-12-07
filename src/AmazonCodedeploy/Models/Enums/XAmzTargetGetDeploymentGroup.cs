using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDeploymentGroup>))]
public sealed class XAmzTargetGetDeploymentGroup : OpenStringEnum<XAmzTargetGetDeploymentGroup>
{
    private XAmzTargetGetDeploymentGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDeploymentGroup CodeDeploy20141006GetDeploymentGroup = new(
        "CodeDeploy_20141006.GetDeploymentGroup");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006GetDeploymentGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006GetDeploymentGroup => onCodeDeploy20141006GetDeploymentGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006GetDeploymentGroup, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006GetDeploymentGroup) onCodeDeploy20141006GetDeploymentGroup();
        else otherwise(Value);
    }
}

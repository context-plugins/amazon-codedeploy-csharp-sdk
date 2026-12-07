using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDeploymentGroup>))]
public sealed class XAmzTargetDeleteDeploymentGroup : OpenStringEnum<XAmzTargetDeleteDeploymentGroup>
{
    private XAmzTargetDeleteDeploymentGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDeploymentGroup CodeDeploy20141006DeleteDeploymentGroup = new(
        "CodeDeploy_20141006.DeleteDeploymentGroup");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006DeleteDeploymentGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006DeleteDeploymentGroup => onCodeDeploy20141006DeleteDeploymentGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006DeleteDeploymentGroup, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006DeleteDeploymentGroup) onCodeDeploy20141006DeleteDeploymentGroup();
        else otherwise(Value);
    }
}

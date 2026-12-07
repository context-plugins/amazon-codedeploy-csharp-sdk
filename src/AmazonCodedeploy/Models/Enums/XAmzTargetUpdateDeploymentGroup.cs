using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDeploymentGroup>))]
public sealed class XAmzTargetUpdateDeploymentGroup : OpenStringEnum<XAmzTargetUpdateDeploymentGroup>
{
    private XAmzTargetUpdateDeploymentGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDeploymentGroup CodeDeploy20141006UpdateDeploymentGroup = new(
        "CodeDeploy_20141006.UpdateDeploymentGroup");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006UpdateDeploymentGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodeDeploy20141006UpdateDeploymentGroup => onCodeDeploy20141006UpdateDeploymentGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006UpdateDeploymentGroup, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006UpdateDeploymentGroup) onCodeDeploy20141006UpdateDeploymentGroup();
        else otherwise(Value);
    }
}

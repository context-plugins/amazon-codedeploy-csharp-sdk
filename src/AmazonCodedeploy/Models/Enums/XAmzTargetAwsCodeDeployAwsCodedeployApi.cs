using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsCodeDeployAwsCodedeployApi>))]
public sealed class XAmzTargetAwsCodeDeployAwsCodedeployApi : OpenStringEnum<XAmzTargetAwsCodeDeployAwsCodedeployApi>
{
    private XAmzTargetAwsCodeDeployAwsCodedeployApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsCodeDeployAwsCodedeployApi CodeDeploy20141006AddTagsToOnPremisesInstances = new(
        "CodeDeploy_20141006.AddTagsToOnPremisesInstances");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006AddTagsToOnPremisesInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006AddTagsToOnPremisesInstances => onCodeDeploy20141006AddTagsToOnPremisesInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006AddTagsToOnPremisesInstances, Action<string> otherwise)
    {
        if (this == CodeDeploy20141006AddTagsToOnPremisesInstances) onCodeDeploy20141006AddTagsToOnPremisesInstances();
        else otherwise(Value);
    }
}

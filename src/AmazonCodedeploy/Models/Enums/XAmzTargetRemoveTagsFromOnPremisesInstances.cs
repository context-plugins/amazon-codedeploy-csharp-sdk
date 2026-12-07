using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveTagsFromOnPremisesInstances>))]
public sealed class XAmzTargetRemoveTagsFromOnPremisesInstances : OpenStringEnum<XAmzTargetRemoveTagsFromOnPremisesInstances>
{
    private XAmzTargetRemoveTagsFromOnPremisesInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveTagsFromOnPremisesInstances CodeDeploy20141006RemoveTagsFromOnPremisesInstances = new(
        "CodeDeploy_20141006.RemoveTagsFromOnPremisesInstances");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006RemoveTagsFromOnPremisesInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006RemoveTagsFromOnPremisesInstances => onCodeDeploy20141006RemoveTagsFromOnPremisesInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006RemoveTagsFromOnPremisesInstances, Action<string> otherwise)
    {
        if (this ==
            CodeDeploy20141006RemoveTagsFromOnPremisesInstances) onCodeDeploy20141006RemoveTagsFromOnPremisesInstances();
        else otherwise(Value);
    }
}

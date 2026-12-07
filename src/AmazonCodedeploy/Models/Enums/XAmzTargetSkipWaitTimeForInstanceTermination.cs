using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSkipWaitTimeForInstanceTermination>))]
public sealed class XAmzTargetSkipWaitTimeForInstanceTermination : OpenStringEnum<XAmzTargetSkipWaitTimeForInstanceTermination>
{
    private XAmzTargetSkipWaitTimeForInstanceTermination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSkipWaitTimeForInstanceTermination CodeDeploy20141006SkipWaitTimeForInstanceTermination = new(
        "CodeDeploy_20141006.SkipWaitTimeForInstanceTermination");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006SkipWaitTimeForInstanceTermination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006SkipWaitTimeForInstanceTermination => onCodeDeploy20141006SkipWaitTimeForInstanceTermination(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006SkipWaitTimeForInstanceTermination, Action<string> otherwise)
    {
        if (this ==
            CodeDeploy20141006SkipWaitTimeForInstanceTermination) onCodeDeploy20141006SkipWaitTimeForInstanceTermination();
        else otherwise(Value);
    }
}

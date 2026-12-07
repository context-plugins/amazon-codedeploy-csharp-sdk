using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutLifecycleEventHookExecutionStatus>))]
public sealed class XAmzTargetPutLifecycleEventHookExecutionStatus : OpenStringEnum<XAmzTargetPutLifecycleEventHookExecutionStatus>
{
    private XAmzTargetPutLifecycleEventHookExecutionStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutLifecycleEventHookExecutionStatus CodeDeploy20141006PutLifecycleEventHookExecutionStatus = new(
        "CodeDeploy_20141006.PutLifecycleEventHookExecutionStatus");

    public TResult Match<TResult>(Func<TResult> onCodeDeploy20141006PutLifecycleEventHookExecutionStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodeDeploy20141006PutLifecycleEventHookExecutionStatus => onCodeDeploy20141006PutLifecycleEventHookExecutionStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodeDeploy20141006PutLifecycleEventHookExecutionStatus, Action<string> otherwise)
    {
        if (this ==
            CodeDeploy20141006PutLifecycleEventHookExecutionStatus) onCodeDeploy20141006PutLifecycleEventHookExecutionStatus();
        else otherwise(Value);
    }
}

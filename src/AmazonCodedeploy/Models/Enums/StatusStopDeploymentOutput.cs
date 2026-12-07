using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The status of the stop deployment operation: Pending: The stop operation is pending. Succeeded: The stop operation was successful.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStopDeploymentOutput>))]
public sealed class StatusStopDeploymentOutput : OpenStringEnum<StatusStopDeploymentOutput>
{
    private StatusStopDeploymentOutput(string value) : base(value)
    {
    }

    public static readonly StatusStopDeploymentOutput Pending = new("Pending");

    public static readonly StatusStopDeploymentOutput Succeeded = new("Succeeded");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onSucceeded, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}

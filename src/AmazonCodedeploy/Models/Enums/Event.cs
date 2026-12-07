using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed class Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event DeploymentFailure = new("DEPLOYMENT_FAILURE");

    public static readonly Event DeploymentStopOnAlarm = new("DEPLOYMENT_STOP_ON_ALARM");

    public static readonly Event DeploymentStopOnRequest = new("DEPLOYMENT_STOP_ON_REQUEST");

    public TResult Match<TResult>(Func<TResult> onDeploymentFailure,
        Func<TResult> onDeploymentStopOnAlarm,
        Func<TResult> onDeploymentStopOnRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeploymentFailure => onDeploymentFailure(),
            _ when this == DeploymentStopOnAlarm => onDeploymentStopOnAlarm(),
            _ when this == DeploymentStopOnRequest => onDeploymentStopOnRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeploymentFailure,
        Action onDeploymentStopOnAlarm,
        Action onDeploymentStopOnRequest,
        Action<string> otherwise)
    {
        if (this == DeploymentFailure) onDeploymentFailure();
        else if (this == DeploymentStopOnAlarm) onDeploymentStopOnAlarm();
        else if (this == DeploymentStopOnRequest) onDeploymentStopOnRequest();
        else otherwise(Value);
    }
}

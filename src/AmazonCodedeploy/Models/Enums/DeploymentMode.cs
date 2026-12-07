using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The deployment's type. Valid values are: STANDARD: The deployment installed the specified revision. RESTART: The deployment restarted the application on the target instances using the revision from the deployment group's last successful deployment, without downloading a new revision. This field is absent for deployments created before deploymentMode existed, and for STANDARD deployments. An absent value must not be interpreted as STANDARD; it simply means no value was recorded either way.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentMode>))]
public sealed class DeploymentMode : OpenStringEnum<DeploymentMode>
{
    private DeploymentMode(string value) : base(value)
    {
    }

    public static readonly DeploymentMode Standard = new("STANDARD");

    public static readonly DeploymentMode Restart = new("RESTART");

    public TResult Match<TResult>(Func<TResult> onStandard, Func<TResult> onRestart, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Restart => onRestart(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onRestart, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Restart) onRestart();
        else otherwise(Value);
    }
}

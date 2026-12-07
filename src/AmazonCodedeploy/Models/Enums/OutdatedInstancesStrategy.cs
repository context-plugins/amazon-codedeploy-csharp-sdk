using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// Indicates what happens when new Amazon EC2 instances are launched mid-deployment and do not receive the deployed application revision. If this option is set to UPDATE or is unspecified, CodeDeploy initiates one or more 'auto-update outdated instances' deployments to apply the deployed application revision to the new Amazon EC2 instances. If this option is set to IGNORE, CodeDeploy does not initiate a deployment to update the new Amazon EC2 instances. This may result in instances having different revisions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutdatedInstancesStrategy>))]
public sealed class OutdatedInstancesStrategy : OpenStringEnum<OutdatedInstancesStrategy>
{
    private OutdatedInstancesStrategy(string value) : base(value)
    {
    }

    public static readonly OutdatedInstancesStrategy Update = new("UPDATE");

    public static readonly OutdatedInstancesStrategy Ignore = new("IGNORE");

    public TResult Match<TResult>(Func<TResult> onUpdate, Func<TResult> onIgnore, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Update => onUpdate(),
            _ when this == Ignore => onIgnore(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdate, Action onIgnore, Action<string> otherwise)
    {
        if (this == Update) onUpdate();
        else if (this == Ignore) onIgnore();
        else otherwise(Value);
    }
}

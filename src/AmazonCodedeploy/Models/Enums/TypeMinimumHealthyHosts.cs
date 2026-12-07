using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The minimum healthy instance type: HOST_COUNT: The minimum number of healthy instances as an absolute value. FLEET_PERCENT: The minimum number of healthy instances as a percentage of the total number of instances in the deployment. In an example of nine instances, if a HOST_COUNT of six is specified, deploy to up to three instances at a time. The deployment is successful if six or more instances are deployed to successfully. Otherwise, the deployment fails. If a FLEET_PERCENT of 40 is specified, deploy to up to five instances at a time. The deployment is successful if four or more instances ar
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeMinimumHealthyHosts>))]
public sealed class TypeMinimumHealthyHosts : OpenStringEnum<TypeMinimumHealthyHosts>
{
    private TypeMinimumHealthyHosts(string value) : base(value)
    {
    }

    public static readonly TypeMinimumHealthyHosts HostCount = new("HOST_COUNT");

    public static readonly TypeMinimumHealthyHosts FleetPercent = new("FLEET_PERCENT");

    public TResult Match<TResult>(Func<TResult> onHostCount,
        Func<TResult> onFleetPercent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HostCount => onHostCount(),
            _ when this == FleetPercent => onFleetPercent(),
            _ => otherwise(Value)
        };

    public void Match(Action onHostCount, Action onFleetPercent, Action<string> otherwise)
    {
        if (this == HostCount) onHostCount();
        else if (this == FleetPercent) onFleetPercent();
        else otherwise(Value);
    }
}

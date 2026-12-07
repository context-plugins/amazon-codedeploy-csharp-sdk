using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The type of traffic shifting (TimeBasedCanary or TimeBasedLinear) used by a deployment configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeTrafficRoutingConfig>))]
public sealed class TypeTrafficRoutingConfig : OpenStringEnum<TypeTrafficRoutingConfig>
{
    private TypeTrafficRoutingConfig(string value) : base(value)
    {
    }

    public static readonly TypeTrafficRoutingConfig TimeBasedCanary = new("TimeBasedCanary");

    public static readonly TypeTrafficRoutingConfig TimeBasedLinear = new("TimeBasedLinear");

    public static readonly TypeTrafficRoutingConfig AllAtOnce = new("AllAtOnce");

    public TResult Match<TResult>(Func<TResult> onTimeBasedCanary,
        Func<TResult> onTimeBasedLinear,
        Func<TResult> onAllAtOnce,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TimeBasedCanary => onTimeBasedCanary(),
            _ when this == TimeBasedLinear => onTimeBasedLinear(),
            _ when this == AllAtOnce => onAllAtOnce(),
            _ => otherwise(Value)
        };

    public void Match(Action onTimeBasedCanary, Action onTimeBasedLinear, Action onAllAtOnce, Action<string> otherwise)
    {
        if (this == TimeBasedCanary) onTimeBasedCanary();
        else if (this == TimeBasedLinear) onTimeBasedLinear();
        else if (this == AllAtOnce) onAllAtOnce();
        else otherwise(Value);
    }
}

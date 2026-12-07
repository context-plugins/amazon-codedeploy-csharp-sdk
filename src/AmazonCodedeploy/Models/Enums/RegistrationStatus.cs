using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The registration status of the on-premises instances: Deregistered: Include deregistered on-premises instances in the resulting list. Registered: Include registered on-premises instances in the resulting list.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegistrationStatus>))]
public sealed class RegistrationStatus : OpenStringEnum<RegistrationStatus>
{
    private RegistrationStatus(string value) : base(value)
    {
    }

    public static readonly RegistrationStatus Registered = new("Registered");

    public static readonly RegistrationStatus Deregistered = new("Deregistered");

    public TResult Match<TResult>(Func<TResult> onRegistered,
        Func<TResult> onDeregistered,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Registered => onRegistered(),
            _ when this == Deregistered => onDeregistered(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistered, Action onDeregistered, Action<string> otherwise)
    {
        if (this == Registered) onRegistered();
        else if (this == Deregistered) onDeregistered();
        else otherwise(Value);
    }
}

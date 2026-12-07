using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The column name to use to sort the list results: registerTime: Sort by the time the revisions were registered with CodeDeploy. firstUsedTime: Sort by the time the revisions were first used in a deployment. lastUsedTime: Sort by the time the revisions were last used in a deployment. If not specified or set to null, the results are returned in an arbitrary order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortBy>))]
public sealed class SortBy : OpenStringEnum<SortBy>
{
    private SortBy(string value) : base(value)
    {
    }

    public static readonly SortBy RegisterTime = new("registerTime");

    public static readonly SortBy FirstUsedTime = new("firstUsedTime");

    public static readonly SortBy LastUsedTime = new("lastUsedTime");

    public TResult Match<TResult>(Func<TResult> onRegisterTime,
        Func<TResult> onFirstUsedTime,
        Func<TResult> onLastUsedTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RegisterTime => onRegisterTime(),
            _ when this == FirstUsedTime => onFirstUsedTime(),
            _ when this == LastUsedTime => onLastUsedTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegisterTime, Action onFirstUsedTime, Action onLastUsedTime, Action<string> otherwise)
    {
        if (this == RegisterTime) onRegisterTime();
        else if (this == FirstUsedTime) onFirstUsedTime();
        else if (this == LastUsedTime) onLastUsedTime();
        else otherwise(Value);
    }
}

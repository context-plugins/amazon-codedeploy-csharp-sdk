using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The on-premises instance tag filter type: KEY_ONLY: Key only. VALUE_ONLY: Value only. KEY_AND_VALUE: Key and value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeTagFilter>))]
public sealed class TypeTagFilter : OpenStringEnum<TypeTagFilter>
{
    private TypeTagFilter(string value) : base(value)
    {
    }

    public static readonly TypeTagFilter KeyOnly = new("KEY_ONLY");

    public static readonly TypeTagFilter ValueOnly = new("VALUE_ONLY");

    public static readonly TypeTagFilter KeyAndValue = new("KEY_AND_VALUE");

    public TResult Match<TResult>(Func<TResult> onKeyOnly,
        Func<TResult> onValueOnly,
        Func<TResult> onKeyAndValue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KeyOnly => onKeyOnly(),
            _ when this == ValueOnly => onValueOnly(),
            _ when this == KeyAndValue => onKeyAndValue(),
            _ => otherwise(Value)
        };

    public void Match(Action onKeyOnly, Action onValueOnly, Action onKeyAndValue, Action<string> otherwise)
    {
        if (this == KeyOnly) onKeyOnly();
        else if (this == ValueOnly) onValueOnly();
        else if (this == KeyAndValue) onKeyAndValue();
        else otherwise(Value);
    }
}

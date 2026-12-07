using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// Whether to list revisions based on whether the revision is the target revision of a deployment group: include: List revisions that are target revisions of a deployment group. exclude: Do not list revisions that are target revisions of a deployment group. ignore: List all revisions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Deployed>))]
public sealed class Deployed : OpenStringEnum<Deployed>
{
    private Deployed(string value) : base(value)
    {
    }

    public static readonly Deployed Include = new("include");

    public static readonly Deployed Exclude = new("exclude");

    public static readonly Deployed Ignore = new("ignore");

    public TResult Match<TResult>(Func<TResult> onInclude,
        Func<TResult> onExclude,
        Func<TResult> onIgnore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ when this == Ignore => onIgnore(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action onIgnore, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else if (this == Ignore) onIgnore();
        else otherwise(Value);
    }
}

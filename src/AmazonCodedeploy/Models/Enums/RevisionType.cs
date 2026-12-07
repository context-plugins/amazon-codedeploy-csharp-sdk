using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The type of application revision: S3: An application revision stored in Amazon S3. GitHub: An application revision stored in GitHub (EC2/On-premises deployments only). String: A YAML-formatted or JSON-formatted string (Lambda deployments only). AppSpecContent: An AppSpecContent object that contains the contents of an AppSpec file for an Lambda or Amazon ECS deployment. The content is formatted as JSON or YAML stored as a RawString.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RevisionType>))]
public sealed class RevisionType : OpenStringEnum<RevisionType>
{
    private RevisionType(string value) : base(value)
    {
    }

    public static readonly RevisionType S3 = new("S3");

    public static readonly RevisionType GitHub = new("GitHub");

    public static readonly RevisionType String = new("String");

    public static readonly RevisionType AppSpecContent = new("AppSpecContent");

    public TResult Match<TResult>(Func<TResult> onS3,
        Func<TResult> onGitHub,
        Func<TResult> onString,
        Func<TResult> onAppSpecContent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == GitHub => onGitHub(),
            _ when this == String => onString(),
            _ when this == AppSpecContent => onAppSpecContent(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3, Action onGitHub, Action onString, Action onAppSpecContent, Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == GitHub) onGitHub();
        else if (this == String) onString();
        else if (this == AppSpecContent) onAppSpecContent();
        else otherwise(Value);
    }
}

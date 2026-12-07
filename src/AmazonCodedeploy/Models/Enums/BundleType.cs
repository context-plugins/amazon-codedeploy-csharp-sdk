using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The file type of the application revision. Must be one of the following: tar: A tar archive file. tgz: A compressed tar archive file. zip: A zip archive file. YAML: A YAML-formatted file. JSON: A JSON-formatted file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BundleType>))]
public sealed class BundleType : OpenStringEnum<BundleType>
{
    private BundleType(string value) : base(value)
    {
    }

    public static readonly BundleType Tar = new("tar");

    public static readonly BundleType Tgz = new("tgz");

    public static readonly BundleType Zip = new("zip");

    public static readonly BundleType Yaml = new("YAML");

    public static readonly BundleType Json = new("JSON");

    public TResult Match<TResult>(Func<TResult> onTar,
        Func<TResult> onTgz,
        Func<TResult> onZip,
        Func<TResult> onYaml,
        Func<TResult> onJson,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tar => onTar(),
            _ when this == Tgz => onTgz(),
            _ when this == Zip => onZip(),
            _ when this == Yaml => onYaml(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onTar, Action onTgz, Action onZip, Action onYaml, Action onJson, Action<string> otherwise)
    {
        if (this == Tar) onTar();
        else if (this == Tgz) onTgz();
        else if (this == Zip) onZip();
        else if (this == Yaml) onYaml();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}

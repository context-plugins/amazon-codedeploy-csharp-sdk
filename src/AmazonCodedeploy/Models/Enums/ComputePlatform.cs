using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The destination platform type for deployment of the application (Lambda or Server).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputePlatform>))]
public sealed class ComputePlatform : OpenStringEnum<ComputePlatform>
{
    private ComputePlatform(string value) : base(value)
    {
    }

    public static readonly ComputePlatform Server = new("Server");

    public static readonly ComputePlatform Lambda = new("Lambda");

    public static readonly ComputePlatform Ecs = new("ECS");

    public TResult Match<TResult>(Func<TResult> onServer,
        Func<TResult> onLambda,
        Func<TResult> onEcs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Server => onServer(),
            _ when this == Lambda => onLambda(),
            _ when this == Ecs => onEcs(),
            _ => otherwise(Value)
        };

    public void Match(Action onServer, Action onLambda, Action onEcs, Action<string> otherwise)
    {
        if (this == Server) onServer();
        else if (this == Lambda) onLambda();
        else if (this == Ecs) onEcs();
        else otherwise(Value);
    }
}

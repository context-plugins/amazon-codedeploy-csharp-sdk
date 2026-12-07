using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The destination platform type for the deployment (Lambda, Server, or ECS).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputePlatformCreateApplicationInput>))]
public sealed class ComputePlatformCreateApplicationInput : OpenStringEnum<ComputePlatformCreateApplicationInput>
{
    private ComputePlatformCreateApplicationInput(string value) : base(value)
    {
    }

    public static readonly ComputePlatformCreateApplicationInput Server = new("Server");

    public static readonly ComputePlatformCreateApplicationInput Lambda = new("Lambda");

    public static readonly ComputePlatformCreateApplicationInput Ecs = new("ECS");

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

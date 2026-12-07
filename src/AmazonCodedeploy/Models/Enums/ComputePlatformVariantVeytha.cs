using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The destination platform type for the deployment (Lambda, Server, or ECS).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComputePlatformVariantVeytha>))]
public sealed class ComputePlatformVariantVeytha : OpenStringEnum<ComputePlatformVariantVeytha>
{
    private ComputePlatformVariantVeytha(string value) : base(value)
    {
    }

    public static readonly ComputePlatformVariantVeytha Server = new("Server");

    public static readonly ComputePlatformVariantVeytha Lambda = new("Lambda");

    public static readonly ComputePlatformVariantVeytha Ecs = new("ECS");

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

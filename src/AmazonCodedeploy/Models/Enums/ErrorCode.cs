using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The associated error code: Success: The specified script ran. ScriptMissing: The specified script was not found in the specified location. ScriptNotExecutable: The specified script is not a recognized executable file type. ScriptTimedOut: The specified script did not finish running in the specified time period. ScriptFailed: The specified script failed to run as expected. UnknownError: The specified script did not run for an unknown reason.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCode>))]
public sealed class ErrorCode : OpenStringEnum<ErrorCode>
{
    private ErrorCode(string value) : base(value)
    {
    }

    public static readonly ErrorCode Success = new("Success");

    public static readonly ErrorCode ScriptMissing = new("ScriptMissing");

    public static readonly ErrorCode ScriptNotExecutable = new("ScriptNotExecutable");

    public static readonly ErrorCode ScriptTimedOut = new("ScriptTimedOut");

    public static readonly ErrorCode ScriptFailed = new("ScriptFailed");

    public static readonly ErrorCode UnknownError = new("UnknownError");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onScriptMissing,
        Func<TResult> onScriptNotExecutable,
        Func<TResult> onScriptTimedOut,
        Func<TResult> onScriptFailed,
        Func<TResult> onUnknownError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == ScriptMissing => onScriptMissing(),
            _ when this == ScriptNotExecutable => onScriptNotExecutable(),
            _ when this == ScriptTimedOut => onScriptTimedOut(),
            _ when this == ScriptFailed => onScriptFailed(),
            _ when this == UnknownError => onUnknownError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess,
        Action onScriptMissing,
        Action onScriptNotExecutable,
        Action onScriptTimedOut,
        Action onScriptFailed,
        Action onUnknownError,
        Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == ScriptMissing) onScriptMissing();
        else if (this == ScriptNotExecutable) onScriptNotExecutable();
        else if (this == ScriptTimedOut) onScriptTimedOut();
        else if (this == ScriptFailed) onScriptFailed();
        else if (this == UnknownError) onUnknownError();
        else otherwise(Value);
    }
}

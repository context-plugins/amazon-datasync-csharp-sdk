using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether to preserve metadata indicating the last time that a file was written to before the PREPARING step of your task execution. This option is required when you need to run the a task more than once. PRESERVE (default) - Preserves original Mtime, which is recommended. NONE - Ignores Mtime. The following applies only to Basic mode tasks: If Mtime is set to PRESERVE, Atime must be set to BEST_EFFORT. If Mtime is set to NONE, Atime must also be set to NONE. Enhanced mode tasks don't support Mtime set to NONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mtime>))]
public sealed class Mtime : OpenStringEnum<Mtime>
{
    private Mtime(string value) : base(value)
    {
    }

    public static readonly Mtime None = new("NONE");

    public static readonly Mtime Preserve = new("PRESERVE");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onPreserve, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Preserve => onPreserve(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onPreserve, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Preserve) onPreserve();
        else otherwise(Value);
    }
}

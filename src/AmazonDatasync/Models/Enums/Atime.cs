using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether to preserve metadata indicating the last time a file was read or written to. The behavior of Atime isn't fully standard across platforms, so DataSync can only do this on a best-effort basis. BEST_EFFORT (default) - DataSync attempts to preserve the original Atime attribute on all source files (that is, the version before the PREPARING steps of the task execution). This option is recommended. NONE - Ignores Atime. The following applies only to Basic mode tasks: If Atime is set to BEST_EFFORT, Mtime must be set to PRESERVE. If Atime is set to NONE, Mtime must also be NONE. Enha
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Atime>))]
public sealed class Atime : OpenStringEnum<Atime>
{
    private Atime(string value) : base(value)
    {
    }

    public static readonly Atime None = new("NONE");

    public static readonly Atime BestEffort = new("BEST_EFFORT");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onBestEffort, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == BestEffort => onBestEffort(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onBestEffort, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == BestEffort) onBestEffort();
        else otherwise(Value);
    }
}

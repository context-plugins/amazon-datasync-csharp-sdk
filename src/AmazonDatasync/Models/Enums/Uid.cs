using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the POSIX user ID (UID) of the file's owner. INT_VALUE (default) - Preserves the integer value of UID and group ID (GID), which is recommended. NONE - Ignores UID and GID. For more information, see Metadata copied by DataSync.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Uid>))]
public sealed class Uid : OpenStringEnum<Uid>
{
    private Uid(string value) : base(value)
    {
    }

    public static readonly Uid None = new("NONE");

    public static readonly Uid IntValue = new("INT_VALUE");

    public static readonly Uid Name = new("NAME");

    public static readonly Uid Both = new("BOTH");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onIntValue,
        Func<TResult> onName,
        Func<TResult> onBoth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == IntValue => onIntValue(),
            _ when this == Name => onName(),
            _ when this == Both => onBoth(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onIntValue, Action onName, Action onBoth, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == IntValue) onIntValue();
        else if (this == Name) onName();
        else if (this == Both) onBoth();
        else otherwise(Value);
    }
}

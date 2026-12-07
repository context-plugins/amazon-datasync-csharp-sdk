using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the POSIX group ID (GID) of the file's owners. INT_VALUE (default) - Preserves the integer value of user ID (UID) and GID, which is recommended. NONE - Ignores UID and GID. For more information, see Understanding how DataSync handles file and object metadata.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Gid>))]
public sealed class Gid : OpenStringEnum<Gid>
{
    private Gid(string value) : base(value)
    {
    }

    public static readonly Gid None = new("NONE");

    public static readonly Gid IntValue = new("INT_VALUE");

    public static readonly Gid Name = new("NAME");

    public static readonly Gid Both = new("BOTH");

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

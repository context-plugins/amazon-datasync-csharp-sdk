using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies which users or groups can access a file for a specific purpose such as reading, writing, or execution of the file. For more information, see Understanding how DataSync handles file and object metadata. PRESERVE (default) - Preserves POSIX-style permissions, which is recommended. NONE - Ignores POSIX-style permissions. DataSync can preserve extant permissions of a source location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PosixPermissions>))]
public sealed class PosixPermissions : OpenStringEnum<PosixPermissions>
{
    private PosixPermissions(string value) : base(value)
    {
    }

    public static readonly PosixPermissions None = new("NONE");

    public static readonly PosixPermissions Preserve = new("PRESERVE");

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

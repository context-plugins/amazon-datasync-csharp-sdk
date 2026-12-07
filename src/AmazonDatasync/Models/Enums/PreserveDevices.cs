using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether DataSync should preserve the metadata of block and character devices in the source location and recreate the files with that device name and metadata on the destination. DataSync copies only the name and metadata of such devices. DataSync can't copy the actual contents of these devices because they're nonterminal and don't return an end-of-file (EOF) marker. NONE (default) - Ignores special devices (recommended). PRESERVE - Preserves character and block device metadata. This option currently isn't supported for Amazon EFS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PreserveDevices>))]
public sealed class PreserveDevices : OpenStringEnum<PreserveDevices>
{
    private PreserveDevices(string value) : base(value)
    {
    }

    public static readonly PreserveDevices None = new("NONE");

    public static readonly PreserveDevices Preserve = new("PRESERVE");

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

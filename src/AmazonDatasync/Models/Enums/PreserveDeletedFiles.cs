using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether files in the destination location that don't exist in the source should be preserved. This option can affect your Amazon S3 storage cost. If your task deletes objects, you might incur minimum storage duration charges for certain storage classes. For detailed information, see Considerations when working with Amazon S3 storage classes in DataSync. PRESERVE (default) - Ignores such destination files, which is recommended. REMOVE - Deletes destination files that aren’t present in the source. If you set this parameter to REMOVE, you can't set TransferMode to ALL. When you transfer
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PreserveDeletedFiles>))]
public sealed class PreserveDeletedFiles : OpenStringEnum<PreserveDeletedFiles>
{
    private PreserveDeletedFiles(string value) : base(value)
    {
    }

    public static readonly PreserveDeletedFiles Preserve = new("PRESERVE");

    public static readonly PreserveDeletedFiles Remove = new("REMOVE");

    public TResult Match<TResult>(Func<TResult> onPreserve, Func<TResult> onRemove, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Preserve => onPreserve(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreserve, Action onRemove, Action<string> otherwise)
    {
        if (this == Preserve) onPreserve();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}

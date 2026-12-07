using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether DataSync should modify or preserve data at the destination location. ALWAYS (default) - DataSync modifies data in the destination location when source data (including metadata) has changed. If DataSync overwrites objects, you might incur additional charges for certain Amazon S3 storage classes (for example, for retrieval or early deletion). For more information, see Storage class considerations with Amazon S3 transfers. NEVER - DataSync doesn't overwrite data in the destination location even if the source data has changed. You can use this option to protect against overwritin
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OverwriteMode>))]
public sealed class OverwriteMode : OpenStringEnum<OverwriteMode>
{
    private OverwriteMode(string value) : base(value)
    {
    }

    public static readonly OverwriteMode Always = new("ALWAYS");

    public static readonly OverwriteMode Never = new("NEVER");

    public TResult Match<TResult>(Func<TResult> onAlways, Func<TResult> onNever, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Always => onAlways(),
            _ when this == Never => onNever(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlways, Action onNever, Action<string> otherwise)
    {
        if (this == Always) onAlways();
        else if (this == Never) onNever();
        else otherwise(Value);
    }
}

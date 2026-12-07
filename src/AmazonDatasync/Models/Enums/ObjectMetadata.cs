using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether you want DataSync to PRESERVE object metadata (default behavior) when transferring between object storage systems. If you want your DataSync task to ignore object metadata, specify the NONE value. Even if you specify NONE, metadata for the last modified time is still preserved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectMetadata>))]
public sealed class ObjectMetadata : OpenStringEnum<ObjectMetadata>
{
    private ObjectMetadata(string value) : base(value)
    {
    }

    public static readonly ObjectMetadata Preserve = new("PRESERVE");

    public static readonly ObjectMetadata None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onPreserve, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Preserve => onPreserve(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreserve, Action onNone, Action<string> otherwise)
    {
        if (this == Preserve) onPreserve();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}

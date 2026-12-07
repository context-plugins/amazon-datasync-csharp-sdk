using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether you want DataSync to PRESERVE object tags (default behavior) when transferring between object storage systems. If you want your DataSync task to ignore object tags, specify the NONE value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectTags>))]
public sealed class ObjectTags : OpenStringEnum<ObjectTags>
{
    private ObjectTags(string value) : base(value)
    {
    }

    public static readonly ObjectTags Preserve = new("PRESERVE");

    public static readonly ObjectTags None = new("NONE");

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

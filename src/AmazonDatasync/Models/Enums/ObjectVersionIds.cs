using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether your task report includes the new version of each object transferred into an S3 bucket. This only applies if you enable versioning on your bucket. Keep in mind that setting this to INCLUDE can increase the duration of your task execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectVersionIds>))]
public sealed class ObjectVersionIds : OpenStringEnum<ObjectVersionIds>
{
    private ObjectVersionIds(string value) : base(value)
    {
    }

    public static readonly ObjectVersionIds Include = new("INCLUDE");

    public static readonly ObjectVersionIds None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onNone, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}

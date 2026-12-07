using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the access tier that you want your objects or files transferred into. This only applies when using the location as a transfer destination. For more information, see Access tiers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessTier>))]
public sealed class AccessTier : OpenStringEnum<AccessTier>
{
    private AccessTier(string value) : base(value)
    {
    }

    public static readonly AccessTier Hot = new("HOT");

    public static readonly AccessTier Cool = new("COOL");

    public static readonly AccessTier Archive = new("ARCHIVE");

    public TResult Match<TResult>(Func<TResult> onHot,
        Func<TResult> onCool,
        Func<TResult> onArchive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hot => onHot(),
            _ when this == Cool => onCool(),
            _ when this == Archive => onArchive(),
            _ => otherwise(Value)
        };

    public void Match(Action onHot, Action onCool, Action onArchive, Action<string> otherwise)
    {
        if (this == Hot) onHot();
        else if (this == Cool) onCool();
        else if (this == Archive) onArchive();
        else otherwise(Value);
    }
}

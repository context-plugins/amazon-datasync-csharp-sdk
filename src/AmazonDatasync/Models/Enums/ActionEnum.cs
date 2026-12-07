using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies what DataSync uses the manifest for.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Transfer = new("TRANSFER");

    public TResult Match<TResult>(Func<TResult> onTransfer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Transfer => onTransfer(),
            _ => otherwise(Value)
        };

    public void Match(Action onTransfer, Action<string> otherwise)
    {
        if (this == Transfer) onTransfer();
        else otherwise(Value);
    }
}

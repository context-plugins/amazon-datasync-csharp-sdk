using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the file format of your manifest. For more information, see Creating a manifest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed class Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Csv = new("CSV");

    public TResult Match<TResult>(Func<TResult> onCsv, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else otherwise(Value);
    }
}

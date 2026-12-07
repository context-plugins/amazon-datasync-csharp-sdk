using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The type of filter rule to apply. DataSync only supports the SIMPLE_PATTERN rule type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FilterType>))]
public sealed class FilterType : OpenStringEnum<FilterType>
{
    private FilterType(string value) : base(value)
    {
    }

    public static readonly FilterType SimplePattern = new("SIMPLE_PATTERN");

    public TResult Match<TResult>(Func<TResult> onSimplePattern, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SimplePattern => onSimplePattern(),
            _ => otherwise(Value)
        };

    public void Match(Action onSimplePattern, Action<string> otherwise)
    {
        if (this == SimplePattern) onSimplePattern();
        else otherwise(Value);
    }
}

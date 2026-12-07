using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The task mode that you're using. For more information, see Choosing a task mode for your data transfer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskModeVariantXvirzk>))]
public sealed class TaskModeVariantXvirzk : OpenStringEnum<TaskModeVariantXvirzk>
{
    private TaskModeVariantXvirzk(string value) : base(value)
    {
    }

    public static readonly TaskModeVariantXvirzk Basic = new("BASIC");

    public static readonly TaskModeVariantXvirzk Enhanced = new("ENHANCED");

    public TResult Match<TResult>(Func<TResult> onBasic, Func<TResult> onEnhanced, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Enhanced => onEnhanced(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onEnhanced, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Enhanced) onEnhanced();
        else otherwise(Value);
    }
}

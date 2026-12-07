using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether DataSync transfers only the data (including metadata) that differs between locations following an initial copy or transfers all data every time you run the task. If you're planning on recurring transfers, you might only want to transfer what's changed since your previous task execution. CHANGED (default) - After your initial full transfer, DataSync copies only the data and metadata that differs between the source and destination location. ALL - DataSync copies everything in the source to the destination without comparing differences between the locations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransferMode>))]
public sealed class TransferMode : OpenStringEnum<TransferMode>
{
    private TransferMode(string value) : base(value)
    {
    }

    public static readonly TransferMode Changed = new("CHANGED");

    public static readonly TransferMode All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onChanged, Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Changed => onChanged(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onChanged, Action onAll, Action<string> otherwise)
    {
        if (this == Changed) onChanged();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the type of task report that you want: SUMMARY_ONLY: Provides necessary details about your task, including the number of files, objects, and directories transferred and transfer duration. STANDARD: Provides complete details about your task, including a full list of files, objects, and directories that were transferred, skipped, verified, and more.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputType>))]
public sealed class OutputType : OpenStringEnum<OutputType>
{
    private OutputType(string value) : base(value)
    {
    }

    public static readonly OutputType SummaryOnly = new("SUMMARY_ONLY");

    public static readonly OutputType Standard = new("STANDARD");

    public TResult Match<TResult>(Func<TResult> onSummaryOnly,
        Func<TResult> onStandard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SummaryOnly => onSummaryOnly(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onSummaryOnly, Action onStandard, Action<string> otherwise)
    {
        if (this == SummaryOnly) onSummaryOnly();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}

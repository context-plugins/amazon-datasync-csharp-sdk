using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether your task report includes errors only or successes and errors. For example, your report might mostly include only what didn't go well in your transfer (ERRORS_ONLY). At the same time, you want to verify that your task filter is working correctly. In this situation, you can get a list of what files DataSync successfully skipped and if something transferred that you didn't to transfer (SUCCESSES_AND_ERRORS).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportLevelReportOverride>))]
public sealed class ReportLevelReportOverride : OpenStringEnum<ReportLevelReportOverride>
{
    private ReportLevelReportOverride(string value) : base(value)
    {
    }

    public static readonly ReportLevelReportOverride ErrorsOnly = new("ERRORS_ONLY");

    public static readonly ReportLevelReportOverride SuccessesAndErrors = new("SUCCESSES_AND_ERRORS");

    public TResult Match<TResult>(Func<TResult> onErrorsOnly,
        Func<TResult> onSuccessesAndErrors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ErrorsOnly => onErrorsOnly(),
            _ when this == SuccessesAndErrors => onSuccessesAndErrors(),
            _ => otherwise(Value)
        };

    public void Match(Action onErrorsOnly, Action onSuccessesAndErrors, Action<string> otherwise)
    {
        if (this == ErrorsOnly) onErrorsOnly();
        else if (this == SuccessesAndErrors) onSuccessesAndErrors();
        else otherwise(Value);
    }
}

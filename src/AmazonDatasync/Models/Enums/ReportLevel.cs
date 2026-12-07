using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether you want your task report to include only what went wrong with your transfer or a list of what succeeded and didn't. ERRORS_ONLY: A report shows what DataSync was unable to transfer, skip, verify, and delete. SUCCESSES_AND_ERRORS: A report shows what DataSync was able and unable to transfer, skip, verify, and delete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReportLevel>))]
public sealed class ReportLevel : OpenStringEnum<ReportLevel>
{
    private ReportLevel(string value) : base(value)
    {
    }

    public static readonly ReportLevel ErrorsOnly = new("ERRORS_ONLY");

    public static readonly ReportLevel SuccessesAndErrors = new("SUCCESSES_AND_ERRORS");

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

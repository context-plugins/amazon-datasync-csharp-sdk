using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Indicates whether DataSync is still working on your report, created a report, or can't create a complete report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusReportResult>))]
public sealed class StatusReportResult : OpenStringEnum<StatusReportResult>
{
    private StatusReportResult(string value) : base(value)
    {
    }

    public static readonly StatusReportResult Pending = new("PENDING");

    public static readonly StatusReportResult Success = new("SUCCESS");

    public static readonly StatusReportResult Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onSuccess,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Success => onSuccess(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onSuccess, Action onError, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Success) onSuccess();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}

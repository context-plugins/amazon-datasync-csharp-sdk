using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The status of the VERIFYING step for your task execution. For more information, see Task execution statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerifyStatus>))]
public sealed class VerifyStatus : OpenStringEnum<VerifyStatus>
{
    private VerifyStatus(string value) : base(value)
    {
    }

    public static readonly VerifyStatus Pending = new("PENDING");

    public static readonly VerifyStatus Success = new("SUCCESS");

    public static readonly VerifyStatus Error = new("ERROR");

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

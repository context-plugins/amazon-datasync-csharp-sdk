using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The status of the PREPARING step for your task execution. For more information, see Task execution statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrepareStatus>))]
public sealed class PrepareStatus : OpenStringEnum<PrepareStatus>
{
    private PrepareStatus(string value) : base(value)
    {
    }

    public static readonly PrepareStatus Pending = new("PENDING");

    public static readonly PrepareStatus Success = new("SUCCESS");

    public static readonly PrepareStatus Error = new("ERROR");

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

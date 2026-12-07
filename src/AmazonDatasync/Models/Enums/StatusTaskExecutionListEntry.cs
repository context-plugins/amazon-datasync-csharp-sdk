using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The status of a task execution. For more information, see Task execution statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTaskExecutionListEntry>))]
public sealed class StatusTaskExecutionListEntry : OpenStringEnum<StatusTaskExecutionListEntry>
{
    private StatusTaskExecutionListEntry(string value) : base(value)
    {
    }

    public static readonly StatusTaskExecutionListEntry Queued = new("QUEUED");

    public static readonly StatusTaskExecutionListEntry Cancelling = new("CANCELLING");

    public static readonly StatusTaskExecutionListEntry Launching = new("LAUNCHING");

    public static readonly StatusTaskExecutionListEntry Preparing = new("PREPARING");

    public static readonly StatusTaskExecutionListEntry Transferring = new("TRANSFERRING");

    public static readonly StatusTaskExecutionListEntry Verifying = new("VERIFYING");

    public static readonly StatusTaskExecutionListEntry Success = new("SUCCESS");

    public static readonly StatusTaskExecutionListEntry Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onCancelling,
        Func<TResult> onLaunching,
        Func<TResult> onPreparing,
        Func<TResult> onTransferring,
        Func<TResult> onVerifying,
        Func<TResult> onSuccess,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Launching => onLaunching(),
            _ when this == Preparing => onPreparing(),
            _ when this == Transferring => onTransferring(),
            _ when this == Verifying => onVerifying(),
            _ when this == Success => onSuccess(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onCancelling,
        Action onLaunching,
        Action onPreparing,
        Action onTransferring,
        Action onVerifying,
        Action onSuccess,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Cancelling) onCancelling();
        else if (this == Launching) onLaunching();
        else if (this == Preparing) onPreparing();
        else if (this == Transferring) onTransferring();
        else if (this == Verifying) onVerifying();
        else if (this == Success) onSuccess();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}

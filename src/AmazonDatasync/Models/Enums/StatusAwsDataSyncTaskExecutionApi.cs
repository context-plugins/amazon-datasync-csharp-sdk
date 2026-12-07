using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The status of the task execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDataSyncTaskExecutionApi>))]
public sealed class StatusAwsDataSyncTaskExecutionApi : OpenStringEnum<StatusAwsDataSyncTaskExecutionApi>
{
    private StatusAwsDataSyncTaskExecutionApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDataSyncTaskExecutionApi Queued = new("QUEUED");

    public static readonly StatusAwsDataSyncTaskExecutionApi Cancelling = new("CANCELLING");

    public static readonly StatusAwsDataSyncTaskExecutionApi Launching = new("LAUNCHING");

    public static readonly StatusAwsDataSyncTaskExecutionApi Preparing = new("PREPARING");

    public static readonly StatusAwsDataSyncTaskExecutionApi Transferring = new("TRANSFERRING");

    public static readonly StatusAwsDataSyncTaskExecutionApi Verifying = new("VERIFYING");

    public static readonly StatusAwsDataSyncTaskExecutionApi Success = new("SUCCESS");

    public static readonly StatusAwsDataSyncTaskExecutionApi Error = new("ERROR");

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

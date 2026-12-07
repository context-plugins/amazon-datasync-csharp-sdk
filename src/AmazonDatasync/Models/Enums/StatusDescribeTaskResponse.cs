using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The status of your task. For information about what each status means, see Task statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeTaskResponse>))]
public sealed class StatusDescribeTaskResponse : OpenStringEnum<StatusDescribeTaskResponse>
{
    private StatusDescribeTaskResponse(string value) : base(value)
    {
    }

    public static readonly StatusDescribeTaskResponse Available = new("AVAILABLE");

    public static readonly StatusDescribeTaskResponse Creating = new("CREATING");

    public static readonly StatusDescribeTaskResponse Queued = new("QUEUED");

    public static readonly StatusDescribeTaskResponse Running = new("RUNNING");

    public static readonly StatusDescribeTaskResponse Unavailable = new("UNAVAILABLE");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onCreating,
        Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Creating => onCreating(),
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onCreating,
        Action onQueued,
        Action onRunning,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Creating) onCreating();
        else if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}

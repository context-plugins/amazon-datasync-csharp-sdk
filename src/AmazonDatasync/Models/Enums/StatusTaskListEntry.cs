using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The status of the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTaskListEntry>))]
public sealed class StatusTaskListEntry : OpenStringEnum<StatusTaskListEntry>
{
    private StatusTaskListEntry(string value) : base(value)
    {
    }

    public static readonly StatusTaskListEntry Available = new("AVAILABLE");

    public static readonly StatusTaskListEntry Creating = new("CREATING");

    public static readonly StatusTaskListEntry Queued = new("QUEUED");

    public static readonly StatusTaskListEntry Running = new("RUNNING");

    public static readonly StatusTaskListEntry Unavailable = new("UNAVAILABLE");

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

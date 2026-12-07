using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the type of logs that DataSync publishes to a Amazon CloudWatch Logs log group. To specify the log group, see CloudWatchLogGroupArn. BASIC - Publishes logs with only basic information (such as transfer errors). TRANSFER - Publishes logs for all files or objects that your DataSync task transfers and performs data-integrity checks on. OFF - No logs are published.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelEnum>))]
public sealed class LogLevelEnum : OpenStringEnum<LogLevelEnum>
{
    private LogLevelEnum(string value) : base(value)
    {
    }

    public static readonly LogLevelEnum Off = new("OFF");

    public static readonly LogLevelEnum Basic = new("BASIC");

    public static readonly LogLevelEnum Transfer = new("TRANSFER");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onBasic,
        Func<TResult> onTransfer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Basic => onBasic(),
            _ when this == Transfer => onTransfer(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onBasic, Action onTransfer, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Basic) onBasic();
        else if (this == Transfer) onTransfer();
        else otherwise(Value);
    }
}

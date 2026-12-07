using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The status of the agent. If the status is ONLINE, the agent is configured properly and ready to use. If the status is OFFLINE, the agent has been out of contact with DataSync for five minutes or longer. This can happen for a few reasons. For more information, see What do I do if my agent is offline?
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeAgentResponse>))]
public sealed class StatusDescribeAgentResponse : OpenStringEnum<StatusDescribeAgentResponse>
{
    private StatusDescribeAgentResponse(string value) : base(value)
    {
    }

    public static readonly StatusDescribeAgentResponse Online = new("ONLINE");

    public static readonly StatusDescribeAgentResponse Offline = new("OFFLINE");

    public TResult Match<TResult>(Func<TResult> onOnline, Func<TResult> onOffline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Online => onOnline(),
            _ when this == Offline => onOffline(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnline, Action onOffline, Action<string> otherwise)
    {
        if (this == Online) onOnline();
        else if (this == Offline) onOffline();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAgent>))]
public sealed class XAmzTargetDeleteAgent : OpenStringEnum<XAmzTargetDeleteAgent>
{
    private XAmzTargetDeleteAgent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAgent FmrsServiceDeleteAgent = new("FmrsService.DeleteAgent");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDeleteAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDeleteAgent => onFmrsServiceDeleteAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDeleteAgent, Action<string> otherwise)
    {
        if (this == FmrsServiceDeleteAgent) onFmrsServiceDeleteAgent();
        else otherwise(Value);
    }
}

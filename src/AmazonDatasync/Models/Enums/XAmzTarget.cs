using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget FmrsServiceCreateAgent = new("FmrsService.CreateAgent");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateAgent => onFmrsServiceCreateAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateAgent, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateAgent) onFmrsServiceCreateAgent();
        else otherwise(Value);
    }
}

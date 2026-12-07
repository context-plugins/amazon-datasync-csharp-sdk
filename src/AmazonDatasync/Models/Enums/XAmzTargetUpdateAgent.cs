using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAgent>))]
public sealed class XAmzTargetUpdateAgent : OpenStringEnum<XAmzTargetUpdateAgent>
{
    private XAmzTargetUpdateAgent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAgent FmrsServiceUpdateAgent = new("FmrsService.UpdateAgent");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateAgent => onFmrsServiceUpdateAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateAgent, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateAgent) onFmrsServiceUpdateAgent();
        else otherwise(Value);
    }
}

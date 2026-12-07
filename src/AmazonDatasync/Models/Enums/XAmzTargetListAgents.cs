using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAgents>))]
public sealed class XAmzTargetListAgents : OpenStringEnum<XAmzTargetListAgents>
{
    private XAmzTargetListAgents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAgents FmrsServiceListAgents = new("FmrsService.ListAgents");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceListAgents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceListAgents => onFmrsServiceListAgents(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceListAgents, Action<string> otherwise)
    {
        if (this == FmrsServiceListAgents) onFmrsServiceListAgents();
        else otherwise(Value);
    }
}

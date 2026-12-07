using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListLocations>))]
public sealed class XAmzTargetListLocations : OpenStringEnum<XAmzTargetListLocations>
{
    private XAmzTargetListLocations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListLocations FmrsServiceListLocations = new("FmrsService.ListLocations");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceListLocations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceListLocations => onFmrsServiceListLocations(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceListLocations, Action<string> otherwise)
    {
        if (this == FmrsServiceListLocations) onFmrsServiceListLocations();
        else otherwise(Value);
    }
}

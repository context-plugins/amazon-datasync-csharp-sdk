using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationSmb>))]
public sealed class XAmzTargetUpdateLocationSmb : OpenStringEnum<XAmzTargetUpdateLocationSmb>
{
    private XAmzTargetUpdateLocationSmb(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationSmb FmrsServiceUpdateLocationSmb = new(
        "FmrsService.UpdateLocationSmb");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationSmb, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationSmb => onFmrsServiceUpdateLocationSmb(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationSmb, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationSmb) onFmrsServiceUpdateLocationSmb();
        else otherwise(Value);
    }
}

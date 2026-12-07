using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteLocation>))]
public sealed class XAmzTargetDeleteLocation : OpenStringEnum<XAmzTargetDeleteLocation>
{
    private XAmzTargetDeleteLocation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteLocation FmrsServiceDeleteLocation = new("FmrsService.DeleteLocation");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDeleteLocation, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDeleteLocation => onFmrsServiceDeleteLocation(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDeleteLocation, Action<string> otherwise)
    {
        if (this == FmrsServiceDeleteLocation) onFmrsServiceDeleteLocation();
        else otherwise(Value);
    }
}

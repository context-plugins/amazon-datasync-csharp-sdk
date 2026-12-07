using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationFsxOntap>))]
public sealed class XAmzTargetUpdateLocationFsxOntap : OpenStringEnum<XAmzTargetUpdateLocationFsxOntap>
{
    private XAmzTargetUpdateLocationFsxOntap(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationFsxOntap FmrsServiceUpdateLocationFsxOntap = new(
        "FmrsService.UpdateLocationFsxOntap");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationFsxOntap, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationFsxOntap => onFmrsServiceUpdateLocationFsxOntap(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationFsxOntap, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationFsxOntap) onFmrsServiceUpdateLocationFsxOntap();
        else otherwise(Value);
    }
}

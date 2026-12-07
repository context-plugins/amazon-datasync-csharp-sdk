using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationObjectStorage>))]
public sealed class XAmzTargetUpdateLocationObjectStorage : OpenStringEnum<XAmzTargetUpdateLocationObjectStorage>
{
    private XAmzTargetUpdateLocationObjectStorage(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationObjectStorage FmrsServiceUpdateLocationObjectStorage = new(
        "FmrsService.UpdateLocationObjectStorage");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationObjectStorage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationObjectStorage => onFmrsServiceUpdateLocationObjectStorage(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationObjectStorage, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationObjectStorage) onFmrsServiceUpdateLocationObjectStorage();
        else otherwise(Value);
    }
}

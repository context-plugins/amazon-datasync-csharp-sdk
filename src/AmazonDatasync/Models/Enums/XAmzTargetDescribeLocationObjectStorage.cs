using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationObjectStorage>))]
public sealed class XAmzTargetDescribeLocationObjectStorage : OpenStringEnum<XAmzTargetDescribeLocationObjectStorage>
{
    private XAmzTargetDescribeLocationObjectStorage(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationObjectStorage FmrsServiceDescribeLocationObjectStorage = new(
        "FmrsService.DescribeLocationObjectStorage");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationObjectStorage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationObjectStorage => onFmrsServiceDescribeLocationObjectStorage(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationObjectStorage, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationObjectStorage) onFmrsServiceDescribeLocationObjectStorage();
        else otherwise(Value);
    }
}

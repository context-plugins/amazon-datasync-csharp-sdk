using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateLocationAzureBlob>))]
public sealed class XAmzTargetUpdateLocationAzureBlob : OpenStringEnum<XAmzTargetUpdateLocationAzureBlob>
{
    private XAmzTargetUpdateLocationAzureBlob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateLocationAzureBlob FmrsServiceUpdateLocationAzureBlob = new(
        "FmrsService.UpdateLocationAzureBlob");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateLocationAzureBlob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateLocationAzureBlob => onFmrsServiceUpdateLocationAzureBlob(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateLocationAzureBlob, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateLocationAzureBlob) onFmrsServiceUpdateLocationAzureBlob();
        else otherwise(Value);
    }
}

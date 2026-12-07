using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationAzureBlobApi>))]
public sealed class XAmzTargetAwsDataSyncLocationAzureBlobApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationAzureBlobApi>
{
    private XAmzTargetAwsDataSyncLocationAzureBlobApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationAzureBlobApi FmrsServiceCreateLocationAzureBlob = new(
        "FmrsService.CreateLocationAzureBlob");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationAzureBlob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationAzureBlob => onFmrsServiceCreateLocationAzureBlob(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationAzureBlob, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationAzureBlob) onFmrsServiceCreateLocationAzureBlob();
        else otherwise(Value);
    }
}

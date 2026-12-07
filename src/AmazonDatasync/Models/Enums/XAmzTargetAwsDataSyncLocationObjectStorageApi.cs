using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationObjectStorageApi>))]
public sealed class XAmzTargetAwsDataSyncLocationObjectStorageApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationObjectStorageApi>
{
    private XAmzTargetAwsDataSyncLocationObjectStorageApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationObjectStorageApi FmrsServiceCreateLocationObjectStorage = new(
        "FmrsService.CreateLocationObjectStorage");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationObjectStorage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationObjectStorage => onFmrsServiceCreateLocationObjectStorage(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationObjectStorage, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationObjectStorage) onFmrsServiceCreateLocationObjectStorage();
        else otherwise(Value);
    }
}

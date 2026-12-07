using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the storage class that you want your objects to use when Amazon S3 is a transfer destination. For buckets in Amazon Web Services Regions, the storage class defaults to STANDARD. For buckets on Outposts, the storage class defaults to OUTPOSTS. For more information, see Storage class considerations with Amazon S3 transfers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3StorageClassUpdateLocationS3Request>))]
public sealed class S3StorageClassUpdateLocationS3Request : OpenStringEnum<S3StorageClassUpdateLocationS3Request>
{
    private S3StorageClassUpdateLocationS3Request(string value) : base(value)
    {
    }

    public static readonly S3StorageClassUpdateLocationS3Request Standard = new("STANDARD");

    public static readonly S3StorageClassUpdateLocationS3Request StandardIa = new("STANDARD_IA");

    public static readonly S3StorageClassUpdateLocationS3Request OnezoneIa = new("ONEZONE_IA");

    public static readonly S3StorageClassUpdateLocationS3Request IntelligentTiering = new("INTELLIGENT_TIERING");

    public static readonly S3StorageClassUpdateLocationS3Request Glacier = new("GLACIER");

    public static readonly S3StorageClassUpdateLocationS3Request DeepArchive = new("DEEP_ARCHIVE");

    public static readonly S3StorageClassUpdateLocationS3Request Outposts = new("OUTPOSTS");

    public static readonly S3StorageClassUpdateLocationS3Request GlacierInstantRetrieval = new(
        "GLACIER_INSTANT_RETRIEVAL");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onStandardIa,
        Func<TResult> onOnezoneIa,
        Func<TResult> onIntelligentTiering,
        Func<TResult> onGlacier,
        Func<TResult> onDeepArchive,
        Func<TResult> onOutposts,
        Func<TResult> onGlacierInstantRetrieval,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == StandardIa => onStandardIa(),
            _ when this == OnezoneIa => onOnezoneIa(),
            _ when this == IntelligentTiering => onIntelligentTiering(),
            _ when this == Glacier => onGlacier(),
            _ when this == DeepArchive => onDeepArchive(),
            _ when this == Outposts => onOutposts(),
            _ when this == GlacierInstantRetrieval => onGlacierInstantRetrieval(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action onStandardIa,
        Action onOnezoneIa,
        Action onIntelligentTiering,
        Action onGlacier,
        Action onDeepArchive,
        Action onOutposts,
        Action onGlacierInstantRetrieval,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == StandardIa) onStandardIa();
        else if (this == OnezoneIa) onOnezoneIa();
        else if (this == IntelligentTiering) onIntelligentTiering();
        else if (this == Glacier) onGlacier();
        else if (this == DeepArchive) onDeepArchive();
        else if (this == Outposts) onOutposts();
        else if (this == GlacierInstantRetrieval) onGlacierInstantRetrieval();
        else otherwise(Value);
    }
}

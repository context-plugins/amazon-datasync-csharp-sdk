using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The type of service endpoint that your agent is connected to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndpointType>))]
public sealed class EndpointType : OpenStringEnum<EndpointType>
{
    private EndpointType(string value) : base(value)
    {
    }

    public static readonly EndpointType Public = new("PUBLIC");

    public static readonly EndpointType PrivateLink = new("PRIVATE_LINK");

    public static readonly EndpointType Fips = new("FIPS");

    public static readonly EndpointType FipsPrivateLink = new("FIPS_PRIVATE_LINK");

    public TResult Match<TResult>(Func<TResult> onPublic,
        Func<TResult> onPrivateLink,
        Func<TResult> onFips,
        Func<TResult> onFipsPrivateLink,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == PrivateLink => onPrivateLink(),
            _ when this == Fips => onFips(),
            _ when this == FipsPrivateLink => onFipsPrivateLink(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic,
        Action onPrivateLink,
        Action onFips,
        Action onFipsPrivateLink,
        Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == PrivateLink) onPrivateLink();
        else if (this == Fips) onFips();
        else if (this == FipsPrivateLink) onFipsPrivateLink();
        else otherwise(Value);
    }
}

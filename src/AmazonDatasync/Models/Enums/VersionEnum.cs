using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the NFS version that you want DataSync to use when mounting your NFS share. If the server refuses to use the version specified, the task fails. You can specify the following options: AUTOMATIC (default): DataSync chooses NFS version 4.1. For Amazon FSx for OpenZFS locations, DataSync first attempts to use NFS version 4.2, then falls back to version 4.1, and then to earlier versions if needed. NFS3: Stateless protocol version that allows for asynchronous writes on the server. NFSv4_0: Stateful, firewall-friendly protocol version that supports delegations and pseudo file systems. NFSv4
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VersionEnum>))]
public sealed class VersionEnum : OpenStringEnum<VersionEnum>
{
    private VersionEnum(string value) : base(value)
    {
    }

    public static readonly VersionEnum Automatic = new("AUTOMATIC");

    public static readonly VersionEnum Nfs3 = new("NFS3");

    public static readonly VersionEnum Nfs40 = new("NFS4_0");

    public static readonly VersionEnum Nfs41 = new("NFS4_1");

    public static readonly VersionEnum Nfs42 = new("NFS4_2");

    public TResult Match<TResult>(Func<TResult> onAutomatic,
        Func<TResult> onNfs3,
        Func<TResult> onNfs40,
        Func<TResult> onNfs41,
        Func<TResult> onNfs42,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Nfs3 => onNfs3(),
            _ when this == Nfs40 => onNfs40(),
            _ when this == Nfs41 => onNfs41(),
            _ when this == Nfs42 => onNfs42(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic,
        Action onNfs3,
        Action onNfs40,
        Action onNfs41,
        Action onNfs42,
        Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Nfs3) onNfs3();
        else if (this == Nfs40) onNfs40();
        else if (this == Nfs41) onNfs41();
        else if (this == Nfs42) onNfs42();
        else otherwise(Value);
    }
}

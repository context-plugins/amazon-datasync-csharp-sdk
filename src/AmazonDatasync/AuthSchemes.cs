using AmazonDatasync.Core;
using AmazonDatasync.Core.Authentication;
using AmazonDatasync.Core.Authentication.ApiKey;

namespace AmazonDatasync;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDatasyncClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DATASYNC_SIGV4"));
    }
}

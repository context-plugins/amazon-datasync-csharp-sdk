using System.Net.Http;
using AmazonDatasync.Api;
using AmazonDatasync.Core;
using AmazonDatasync.Core.Configuration;
using AmazonDatasync.Core.Logging;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync;

/// <summary>
/// Generated from AWS's published Smithy model for AWS DataSync. 5 operation(s).
/// </summary>
public sealed class AmazonDatasyncClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDatasyncClient(HttpClient httpClient, AmazonDatasyncClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDatasyncClient/2018-11-09 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-11-09"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DATASYNC_LOG"),
            "AmazonDatasyncClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Agent Agent => field ??= new Agent(_rawClient, _server, _auth);

    public AmazonDatasyncRestApi AmazonDatasyncRestApi =>
        field ??= new AmazonDatasyncRestApi(_rawClient, _server, _auth);

    public LocationAzureBlob LocationAzureBlob => field ??= new LocationAzureBlob(_rawClient, _server, _auth);

    public LocationEf LocationEf => field ??= new LocationEf(_rawClient, _server, _auth);

    public LocationFsxLustre LocationFsxLustre => field ??= new LocationFsxLustre(_rawClient, _server, _auth);

    public LocationFsxOntap LocationFsxOntap => field ??= new LocationFsxOntap(_rawClient, _server, _auth);

    public LocationFsxOpenZf LocationFsxOpenZf => field ??= new LocationFsxOpenZf(_rawClient, _server, _auth);

    public LocationFsxWindow LocationFsxWindow => field ??= new LocationFsxWindow(_rawClient, _server, _auth);

    public LocationHdf LocationHdf => field ??= new LocationHdf(_rawClient, _server, _auth);

    public LocationNf LocationNf => field ??= new LocationNf(_rawClient, _server, _auth);

    public LocationObjectStorage LocationObjectStorage =>
        field ??= new LocationObjectStorage(_rawClient, _server, _auth);

    public LocationSmb LocationSmb => field ??= new LocationSmb(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public TaskExecution TaskExecution => field ??= new TaskExecution(_rawClient, _server, _auth);
}

using System.Net.Http;

namespace AmazonDatasync.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}

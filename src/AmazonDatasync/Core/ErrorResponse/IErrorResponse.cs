using System.Threading;
using System.Threading.Tasks;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}

using System.Threading;
using System.Threading.Tasks;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}

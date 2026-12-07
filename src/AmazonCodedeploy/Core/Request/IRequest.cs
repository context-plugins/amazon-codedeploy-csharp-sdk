using System.Net.Http;

namespace AmazonCodedeploy.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}

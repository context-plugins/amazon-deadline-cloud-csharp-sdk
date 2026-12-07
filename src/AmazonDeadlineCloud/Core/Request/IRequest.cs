using System.Net.Http;

namespace AmazonDeadlineCloud.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}

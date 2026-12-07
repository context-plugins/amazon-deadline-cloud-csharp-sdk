using AmazonDeadlineCloud.Core;
using AmazonDeadlineCloud.Core.Authentication;
using AmazonDeadlineCloud.Core.Authentication.ApiKey;

namespace AmazonDeadlineCloud;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDeadlineCloudClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DEADLINE_CLOUD_SIGV4"));
    }
}

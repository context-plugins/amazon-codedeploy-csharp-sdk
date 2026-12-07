using AmazonCodedeploy.Core;
using AmazonCodedeploy.Core.Authentication;
using AmazonCodedeploy.Core.Authentication.ApiKey;

namespace AmazonCodedeploy;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCodedeployClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CODEDEPLOY_SIGV4"));
    }
}

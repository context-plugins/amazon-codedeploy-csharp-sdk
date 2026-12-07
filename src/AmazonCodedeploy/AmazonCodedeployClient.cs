using System.Net.Http;
using AmazonCodedeploy.Api;
using AmazonCodedeploy.Core;
using AmazonCodedeploy.Core.Configuration;
using AmazonCodedeploy.Core.Logging;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy;

/// <summary>
/// Generated from AWS's published Smithy model for AWS CodeDeploy. 6 operation(s).
/// </summary>
public sealed class AmazonCodedeployClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCodedeployClient(HttpClient httpClient, AmazonCodedeployClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCodedeployClient/2014-10-06 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2014-10-06"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CODEDEPLOY_LOG"),
            "AmazonCodedeployClient",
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

    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    public AwsCodedeploy AwsCodedeploy => field ??= new AwsCodedeploy(_rawClient, _server, _auth);

    public Deployments Deployments => field ??= new Deployments(_rawClient, _server, _auth);
}

using System.Net.Http;
using AmazonDeadlineCloud.Api;
using AmazonDeadlineCloud.Core;
using AmazonDeadlineCloud.Core.Configuration;
using AmazonDeadlineCloud.Core.Logging;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud;

/// <summary>
/// Generated from AWS's published Smithy model for AWSDeadlineCloud. 5 operation(s).
/// </summary>
public sealed class AmazonDeadlineCloudClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDeadlineCloudClient(HttpClient httpClient, AmazonDeadlineCloudClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDeadlineCloudClient/2023-10-12 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2023-10-12"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DEADLINE_CLOUD_LOG"),
            "AmazonDeadlineCloudClient",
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

    public Budgets Budgets => field ??= new Budgets(_rawClient, _server, _auth);

    public Environments Environments => field ??= new Environments(_rawClient, _server, _auth);

    public Farms Farms => field ??= new Farms(_rawClient, _server, _auth);

    public Fleets Fleets => field ??= new Fleets(_rawClient, _server, _auth);

    public Jobs Jobs => field ??= new Jobs(_rawClient, _server, _auth);

    public LicenseEndpoints LicenseEndpoints => field ??= new LicenseEndpoints(_rawClient, _server, _auth);

    public Limits Limits => field ??= new Limits(_rawClient, _server, _auth);

    public Members Members => field ??= new Members(_rawClient, _server, _auth);

    public MeteredProducts MeteredProducts => field ??= new MeteredProducts(_rawClient, _server, _auth);

    public Monitors Monitors => field ??= new Monitors(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public QueueFleetAssociations QueueFleetAssociations =>
        field ??= new QueueFleetAssociations(_rawClient, _server, _auth);

    public QueueLimitAssociations QueueLimitAssociations =>
        field ??= new QueueLimitAssociations(_rawClient, _server, _auth);

    public Queues Queues => field ??= new Queues(_rawClient, _server, _auth);

    public Search Search => field ??= new Search(_rawClient, _server, _auth);

    public Sessions Sessions => field ??= new Sessions(_rawClient, _server, _auth);

    public Steps Steps => field ??= new Steps(_rawClient, _server, _auth);

    public StorageProfiles StorageProfiles => field ??= new StorageProfiles(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Tasks Tasks => field ??= new Tasks(_rawClient, _server, _auth);

    public Volumes Volumes => field ??= new Volumes(_rawClient, _server, _auth);

    public Workers Workers => field ??= new Workers(_rawClient, _server, _auth);
}

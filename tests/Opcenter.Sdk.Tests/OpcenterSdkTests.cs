using System.Data;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Opcenter.Sdk.Apps.Configuration.Commands;
using Opcenter.Sdk.Apps.Configuration.ReadingFunctions;
using Opcenter.Sdk.Librarys.ATN_MS.Entities;
using Opcenter.Sdk.Librarys.BPF_MS.Entities;
using Opcenter.Sdk.Librarys.BPF_OP.Entities;
using Opcenter.Sdk.Librarys.CHR_MS.Entities;
using Opcenter.Sdk.Librarys.CHR_OP.Entities;
using Opcenter.Sdk.Librarys.Configuration_RF.Entities;
using Opcenter.Sdk.Librarys.DEF_MS.Entities;
using Opcenter.Sdk.Librarys.EQU_MS.Entities;
using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using Opcenter.Sdk.Librarys.MaterialLabeling_MS.Facets;
using Opcenter.Sdk.Librarys.PICore_OP.Entities;
using Opcenter.Sdk.Librarys.PICore_OP.Facets;
using Opcenter.Sdk.Librarys.PITnT_OP.Entities;
using Opcenter.Sdk.Librarys.Read_Chn.Entities;
using Opcenter.Sdk.Librarys.UDM_MS.Entities;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Opcenter.Sdk.Librarys.UDM_RF;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;
using Opcenter.Sdk.SqlSugar;
using Opcenter.Sdk.Umc;
using global::SqlSugar;
using Xunit;
using DbType = global::SqlSugar.DbType;

namespace Opcenter.Sdk.Tests;

public sealed class OpcenterSdkTests
{
    private const string Id = "92a859fb-6cf8-4924-9e08-fccd8421824c";
    private const string DatabaseSection = "DBConnectConfigs";
    private const string OpcenterSection = "OPCenterAPI";
    private static readonly Lazy<JsonElement> TestSettings = new(LoadTestSettings);

    [Fact]
    public async Task CommandBindsAnonymousObjectsAndProjectsEntityFields()
    {
        using var client = Configure(async request =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("/sit-svc/Application/Configuration/odata/AddConfigurationAppDomain", request.RequestUri?.AbsolutePath);
            Assert.NotNull(request.Content);
            using var body = JsonDocument.Parse(await request.Content.ReadAsStringAsync());
            var parameter = Assert.Single(body.RootElement.GetProperty("command").EnumerateObject());
            Assert.Equal("NId", parameter.Name);
            Assert.Equal("IntegrationSettings", parameter.Value.GetString());
            return $"{{\"Succeeded\":true,\"ConfigurationAppDomainId\":\"{Id}\"}}";
        });

        var parameters = new { nid = "IntegrationSettings" };
        var domain = new ConfigurationAppDomain { Id = Guid.Parse(Id), NId = "IntegrationSettings", IsSystemDefined = true };
        var results = new[]
        {
            AddConfigurationAppDomain.CallCommand(parameters),
            await AddConfigurationAppDomain.SendCommand(parameters),
            AddConfigurationAppDomain.CallCommand(domain),
            await AddConfigurationAppDomain.SendCommand(domain),
            new AddConfigurationAppDomain(domain).CallCommand(),
            await new AddConfigurationAppDomain().SendCommand(domain)
        };

        Assert.All(results, result =>
        {
            Assert.True(result.Succeeded);
            Assert.Equal(Guid.Parse(Id), result.ConfigurationAppDomainId);
        });
    }

    [Fact]
    public async Task MissingRequiredCommandValuesAreRejectedBeforeSendingThroughAnyEntryPoint()
    {
        var sent = 0;
        using var client = Configure(_ =>
        {
            sent++;
            return Task.FromResult("{\"Succeeded\":true}");
        });
        var invalid = new AddConfigurationAppDomain.Request("initial") { NId = null! };
        var bound = new AddConfigurationAppDomain(invalid);
        var endpoint = AddConfigurationAppDomain.Endpoint;
        var direct = new OpcenterODataClient(client, new Uri("https://opcenter.test/sit-svc/Application/"));

        Assert.Throws<ArgumentException>(() => AddConfigurationAppDomain.CallCommand(new { Name = "missing" }));
        Assert.Throws<ArgumentException>(() => AddConfigurationAppDomain.CallCommand(new { nid = (string?)null }));
        Assert.Throws<ArgumentException>(() => bound.CallCommand());
        var error = await Assert.ThrowsAsync<ArgumentException>(() => AddConfigurationAppDomain.SendCommand(invalid));
        Assert.Contains("NId", error.Message);
        await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.InvokeAsync(endpoint, invalid));
        await Assert.ThrowsAsync<ArgumentException>(() => direct.InvokeAsync(endpoint, invalid));
        Assert.Equal(0, sent);

        var valid = new AddConfigurationKeyRequest("Key", "Boolean", "Runtime", false, false, Guid.Parse(Id));
        Assert.True((await AddConfigurationKey.SendCommand(valid)).Succeeded);
        Assert.Equal(1, sent);
    }

    [Fact]
    public void EntityQueryTranslatesSortFunctionsAndProjectsNullableValuesAsFields()
    {
        var query = Material.Queryable()
            .Where(row => row.Name!.Length > 2)
            .OrderBy(row => row.Name!.Length)
            .ThenByDescending(row => row.CreatedOn.Year)
            .ThenBy(row => row.ConcurrencyToken!.Value)
            .Select(row => new { row.Name, row.ConcurrencyToken!.Value });

        Assert.Equal("$filter=length(Name) gt 2&$orderby=length(Name),year(CreatedOn) desc,ConcurrencyToken"
            + "&$select=Name,ConcurrencyToken", Uri.UnescapeDataString(query.ToUrl()));

        var nested = WorkOrderOperationMaterialRequirement.Queryable()
            .OrderByDescending(row => row.Quantity!.QuantityValue!.Value)
            .Select(row => row.Quantity!.QuantityValue!.Value);
        Assert.Equal("$orderby=Quantity/QuantityValue desc&$select=Quantity/QuantityValue",
            Uri.UnescapeDataString(nested.ToUrl()));
    }

    [Fact]
    public void EntityQueryKeepsNestedComparisonsGrouped()
    {
        var query = Material.Queryable().Where(row => row.IsCurrent == (row.Name == "test"));
        Assert.Equal("$filter=IsCurrent eq (Name eq 'test')", Uri.UnescapeDataString(query.ToUrl()));

        var both = Material.Queryable().Where(row => (row.Name != null) == (row.CreatedOn.Year > 2020));
        Assert.Equal("$filter=(Name ne null) eq (year(CreatedOn) gt 2020)", Uri.UnescapeDataString(both.ToUrl()));
    }

    [Fact]
    public void EntityQueryRejectsClrMembersThatAreNotODataFields()
    {
        var query = Material.Queryable();
        Assert.Throws<NotSupportedException>(() => query.Select(row => row.MaterialGroups!.Count));
        Assert.Throws<NotSupportedException>(() => query.Select(row => row.CreatedOn.Year));
        Assert.Throws<NotSupportedException>(() => query.Select(row => row.Name!.Length));
        Assert.Throws<NotSupportedException>(() => query.Select(row => row.ConcurrencyToken.HasValue));
        Assert.Throws<NotSupportedException>(() => query.OrderBy(row => row.MaterialGroups!.Count));
        Assert.Throws<NotSupportedException>(() => query.Where(row => row.Properties!.Count > 0));
        Assert.Throws<NotSupportedException>(() => query.OrderBy(row => DateTimeOffset.UtcNow.Year));
    }

    [Fact]
    public void EntityQueryCombinesFiltersAndIncludes()
    {
        using var client = Configure(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.NotNull(request.RequestUri);
            Assert.Equal("/sit-svc/Application/Configuration/odata/ConfigurationKey", request.RequestUri.AbsolutePath);
            Assert.Equal("?$filter=(NId eq 'UNNeededWI') and (IsFrozen eq false)&$expand=ConfigurationAppDomain",
                Uri.UnescapeDataString(request.RequestUri.Query));
            return Task.FromResult("{\"value\":[{\"NId\":\"UNNeededWI\",\"ConfigurationAppDomain\":{\"NId\":\"Base\"}}]}");
        });

        var predicate = new ODataPredicateBuilder<ConfigurationKey>().And(key => key.NId == "UNNeededWI").ToExpression();
        var keys = ConfigurationKey.Queryable()
            .Where(predicate)
            .WhereIF(true, key => key.IsFrozen == false)
            .WhereIF(false, key => key.Category == "Ignored")
            .Includes(key => key.ConfigurationAppDomain)
            .ToList();

        Assert.Equal("Base", Assert.Single(keys).ConfigurationAppDomain?.NId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OpcenterRequestsTheBearerTokenFromTheAuthorizationService(bool useExplicitBasic)
    {
        const string username = @"LAB\operator";
        const string password = "p+ss@word:测试%";
        const string explicitCredential = "test-client:test-secret";
        const string clientIdVariable = "OPCENTER_OAUTH_CLIENT_ID";
        const string clientSecretVariable = "OPCENTER_OAUTH_CLIENT_SECRET";
        var requestCount = 0;
        using var client = new HttpClient(new StubHandler(async request =>
        {
            requestCount++;
            if (requestCount == 1)
            {
                Assert.Equal(HttpMethod.Post, request.Method);
                Assert.Equal("http://opcenter.test:8080/sit-auth/OAuth/Token", request.RequestUri!.AbsoluteUri);
                var basic = Assert.IsType<AuthenticationHeaderValue>(request.Headers.Authorization);
                Assert.Equal("Basic", basic.Scheme);
                Assert.Equal(useExplicitBasic ? explicitCredential : $"{username}:{password}",
                    Encoding.UTF8.GetString(Convert.FromBase64String(basic.Parameter!)));

                Assert.Equal("application/x-www-form-urlencoded", request.Content!.Headers.ContentType?.MediaType);
                var fields = (await request.Content.ReadAsStringAsync()).Split('&').Select(WebUtility.UrlDecode).ToArray();
                Assert.Equal(4, fields.Length);
                Assert.Contains("grant_type=password", fields);
                Assert.Contains("scope=global", fields);
                Assert.Contains($"username={username}", fields);
                Assert.Contains($"password={password}", fields);
                return "{\"access_token\":\"server-token\",\"expires_in\":600}";
            }

            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("/sit-svc/TestPlant/Application/Configuration/odata/ConfigurationKey", request.RequestUri!.AbsolutePath);
            Assert.Equal("Bearer server-token", request.Headers.Authorization?.ToString());
            return "{\"value\":[]}";
        }));
        if (useExplicitBasic)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(explicitCredential)));
        }

        var oldClientId = Environment.GetEnvironmentVariable(clientIdVariable);
        var oldClientSecret = Environment.GetEnvironmentVariable(clientSecretVariable);
        try
        {
            Environment.SetEnvironmentVariable(clientIdVariable, null);
            Environment.SetEnvironmentVariable(clientSecretVariable, null);
            OpcenterSdk.Configure("http://opcenter.test:8080", plantId: "TestPlant", httpClient: client,
                username: username, password: password);
        }
        finally
        {
            Environment.SetEnvironmentVariable(clientIdVariable, oldClientId);
            Environment.SetEnvironmentVariable(clientSecretVariable, oldClientSecret);
        }

        var requests = new List<ODataRequestEventArgs>();
        EventHandler<ODataRequestEventArgs> onSending = (_, request) => requests.Add(request);
        OpcenterSdk.RequestSending += onSending;
        try
        {
            Assert.Empty(await ConfigurationKey.Queryable().ToListAsync());
        }
        finally
        {
            OpcenterSdk.RequestSending -= onSending;
        }

        Assert.Equal(2, requestCount);
        Assert.EndsWith("/odata/ConfigurationKey", Assert.Single(requests).RequestUri.AbsolutePath);
    }

    [Fact]
    public async Task ODataLogRedactionPreservesOriginalWireDataAndEventSnapshots()
    {
        const string response = "{\"Succeeded\":true,\"Details\":[{\"rDnLpAsSwOrD\":\"response-marker\","
            + "\"ServerCertificates\":[\"certificate-marker\"],\"CustomField\":{\"Value\":\"private-marker\"}}]}";
        string? sent = null;
        using var client = Configure(async request =>
        {
            sent = await request.Content!.ReadAsStringAsync();
            return response;
        });
        ODataRequestCompletedEventArgs? completed = null;
        EventHandler<ODataRequestCompletedEventArgs> onCompleted = (_, outcome) => completed = outcome;
        OpcenterSdk.RequestCompleted += onCompleted;
        try
        {
            var result = await Apps.Automation.Commands.UpdateAutomationChannel.SendCommand(
                new { Id = Guid.Parse(Id), Password = "request-marker" });
            Assert.True(result.Succeeded);
        }
        finally
        {
            OpcenterSdk.RequestCompleted -= onCompleted;
        }

        Assert.NotNull(completed);
        var redactor = new ODataLogRedactor("customfield");
        using var logged = JsonDocument.Parse(redactor.RedactBody(completed.Request.RequestBody)!);
        var command = logged.RootElement.GetProperty("command");
        Assert.Equal("***", command.GetProperty("Password").GetString());
        Assert.Equal(Guid.Parse(Id), command.GetProperty("Id").GetGuid());
        Assert.DoesNotContain("marker", redactor.RedactBody(completed.ResponseBody)!);
        Assert.Contains("request-marker", sent!);
        Assert.Equal(sent, completed.Request.RequestBody);
        Assert.Equal(response, completed.ResponseBody);
    }

    [Fact]
    public void ODataLogRedactionWithholdsQueryArgumentsAndUnstructuredBodies()
    {
        var uri = new Uri("https://user:example@opcenter.test:8443/App/odata/Function(function=@x)?@x=private#fragment");
        Assert.Equal("https://opcenter.test:8443/App/odata/Function(function=@x)", ODataLogRedactor.RedactUrl(uri));
        var redactor = new ODataLogRedactor();
        Assert.Null(redactor.RedactBody(null));
        Assert.Equal("***", redactor.RedactBody("<html>private</html>"));
        Assert.Equal("***", redactor.RedactBody("{\"Password\":\"private"));
        Assert.Equal("***", redactor.RedactBody("\"private\""));
        Assert.DoesNotContain("private", redactor.RedactBody(
            "{\"@odata.nextLink\":\"https://opcenter.test/?$filter=private\",\"value\":[{\"Token\":\"private\"}]}")!);
    }

    [Fact]
    public async Task ODataCommandEventsExposeTheSentJsonAndBusinessError()
    {
        const string responseBody = "{\"Succeeded\":false,\"Error\":{\"ErrorCode\":42,\"ErrorMessage\":\"Rejected\"}}";
        var events = new List<string>();
        var started = new List<ODataRequestEventArgs>();
        var completed = new List<ODataRequestCompletedEventArgs>();
        string? sentBody = null;
        Uri? sentUri = null;
        using var client = Configure(async request =>
        {
            events.Add("HTTP");
            sentUri = request.RequestUri;
            sentBody = await request.Content!.ReadAsStringAsync();
            return responseBody;
        });
        EventHandler<ODataRequestEventArgs> brokenSending = (_, _) => throw new InvalidOperationException("Logger failed");
        EventHandler<ODataRequestCompletedEventArgs> brokenCompletion = (_, _) => throw new InvalidOperationException("Logger failed");
        EventHandler<ODataRequestEventArgs> onSending = (_, request) =>
        {
            events.Add("Sending");
            started.Add(request);
        };
        EventHandler<ODataRequestCompletedEventArgs> onCompleted = (_, outcome) =>
        {
            events.Add("Completed");
            completed.Add(outcome);
        };

        OpcenterSdk.RequestSending += brokenSending;
        OpcenterSdk.RequestSending += onSending;
        OpcenterSdk.RequestCompleted += brokenCompletion;
        OpcenterSdk.RequestCompleted += onCompleted;
        try
        {
            var result = await AddConfigurationAppDomain.SendCommand(new { NId = "IntegrationSettings" });
            Assert.False(result.Succeeded);
            Assert.Equal("Rejected", result.Error?.ErrorMessage);
        }
        finally
        {
            OpcenterSdk.RequestSending -= brokenSending;
            OpcenterSdk.RequestSending -= onSending;
            OpcenterSdk.RequestCompleted -= brokenCompletion;
            OpcenterSdk.RequestCompleted -= onCompleted;
        }

        Assert.Equal(new[] { "Sending", "HTTP", "Completed" }, events);
        var request = Assert.Single(started);
        Assert.NotEqual(Guid.Empty, request.RequestId);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal(sentUri, request.RequestUri);
        Assert.Equal(sentBody, request.RequestBody);
        using var body = JsonDocument.Parse(request.RequestBody!);
        Assert.Equal("IntegrationSettings", body.RootElement.GetProperty("command").GetProperty("NId").GetString());
        var outcome = Assert.Single(completed);
        Assert.Same(request, outcome.Request);
        Assert.Equal(HttpStatusCode.OK, outcome.StatusCode);
        Assert.Equal(responseBody, outcome.ResponseBody);
        Assert.True(outcome.Elapsed >= TimeSpan.Zero);
        Assert.Null(outcome.Exception);
    }

    [Fact]
    public async Task ODataQueryEventsCorrelateEachPage()
    {
        const string entityPath = "/sit-svc/Application/Configuration/odata/ConfigurationKey";
        var started = new List<ODataRequestEventArgs>();
        var completed = new List<ODataRequestCompletedEventArgs>();
        using var client = Configure(request => Task.FromResult(
            request.RequestUri!.Query.Contains("$skiptoken", StringComparison.Ordinal)
                ? "{\"value\":[{\"NId\":\"Second\"}]}"
                : $"{{\"value\":[{{\"NId\":\"First\"}}],\"@odata.nextLink\":\"{entityPath}?$skiptoken=page2\"}}"));
        EventHandler<ODataRequestEventArgs> onSending = (_, request) => started.Add(request);
        EventHandler<ODataRequestCompletedEventArgs> onCompleted = (_, outcome) => completed.Add(outcome);

        OpcenterSdk.RequestSending += onSending;
        OpcenterSdk.RequestCompleted += onCompleted;
        try
        {
            var query = ConfigurationKey.Queryable().Where(key => key.NId != "Other");
            var url = query.ToUrl(absolute: true);
            Assert.Empty(started);
            Assert.Empty(completed);

            var values = await query.ToListAsync();
            Assert.Equal(new[] { "First", "Second" }, values.Select(value => value.NId));
            Assert.Collection(started,
                request => Assert.Equal(url, request.RequestUri.AbsoluteUri),
                request => Assert.Equal($"https://opcenter.test{entityPath}?$skiptoken=page2", request.RequestUri.AbsoluteUri));
        }
        finally
        {
            OpcenterSdk.RequestSending -= onSending;
            OpcenterSdk.RequestCompleted -= onCompleted;
        }

        Assert.All(started, request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Null(request.RequestBody);
        });
        Assert.Equal(started, completed.Select(outcome => outcome.Request));
        Assert.NotEqual(started[0].RequestId, started[1].RequestId);
    }

    [Fact]
    public async Task ODataCompletionEventExposesTheHttpErrorBodyBeforeThrowing()
    {
        const string responseBody = "{\"error\":{\"message\":\"Service unavailable\"}}";
        using var client = new HttpClient(new StubHandler((_, _) => Task.FromResult(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
            })));
        OpcenterSdk.Configure("opcenter.test", httpClient: client);
        var completed = new List<ODataRequestCompletedEventArgs>();
        EventHandler<ODataRequestCompletedEventArgs> onCompleted = (_, outcome) => completed.Add(outcome);

        OpcenterSdk.RequestCompleted += onCompleted;
        try
        {
            var exception = await Assert.ThrowsAsync<HttpRequestException>(() => ConfigurationKey.Queryable().ToListAsync());
            Assert.Equal(HttpStatusCode.ServiceUnavailable, exception.StatusCode);
        }
        finally
        {
            OpcenterSdk.RequestCompleted -= onCompleted;
        }

        var outcome = Assert.Single(completed);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, outcome.StatusCode);
        Assert.Equal(responseBody, outcome.ResponseBody);
        Assert.Null(outcome.Exception);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ODataCompletionEventReportsTransportFailureOrCancellation(bool cancel)
    {
        using var cancellation = new CancellationTokenSource();
        var transportError = new HttpRequestException("Connection lost");
        using var client = new HttpClient(new StubHandler((_, token) =>
        {
            if (cancel)
            {
                cancellation.Cancel();
                return Task.FromCanceled<HttpResponseMessage>(token);
            }

            return Task.FromException<HttpResponseMessage>(transportError);
        }));
        OpcenterSdk.Configure("opcenter.test", httpClient: client);
        var completed = new List<ODataRequestCompletedEventArgs>();
        EventHandler<ODataRequestCompletedEventArgs> onCompleted = (_, outcome) => completed.Add(outcome);
        Exception exception;

        OpcenterSdk.RequestCompleted += onCompleted;
        try
        {
            var operation = ConfigurationKey.Queryable().ToListAsync(cancellation.Token);
            exception = cancel
                ? await Assert.ThrowsAnyAsync<OperationCanceledException>(() => operation)
                : await Assert.ThrowsAsync<HttpRequestException>(() => operation);
        }
        finally
        {
            OpcenterSdk.RequestCompleted -= onCompleted;
        }

        var outcome = Assert.Single(completed);
        Assert.Null(outcome.StatusCode);
        Assert.Null(outcome.ResponseBody);
        Assert.Same(exception, outcome.Exception);
    }

    [Theory]
    [InlineData(null, "/sit-svc/Application/PICore/odata/MAT_Material")]
    [InlineData("Test Plant", "/sit-svc/Test%20Plant/Application/PICore/odata/MAT_Material")]
    public async Task AbsoluteQueryUrlMatchesTheRequestAddress(string? plantId, string entityPath)
    {
        string? sentUrl = null;
        using var client = new HttpClient(new StubHandler(request =>
        {
            sentUrl = request.RequestUri!.AbsoluteUri;
            return Task.FromResult("{\"value\":[]}");
        }));
        OpcenterSdk.Configure("http://opcenter.test:8080", plantId: plantId, httpClient: client);

        var materials = Apps.PICoreApp.Materials.Queryable();
        var query = materials.Where(material => material.Name!.Contains("HRB2000"));
        const string encoded = "$filter=contains%28Name%2C%27HRB2000%27%29";
        Assert.Equal(encoded, query.ToUrl());
        Assert.Equal(encoded, query.ToUrl(absolute: false));
        Assert.Equal("http://opcenter.test:8080" + entityPath, materials.ToUrl(absolute: true));
        var absoluteUrl = query.ToUrl(absolute: true);
        Assert.Equal($"http://opcenter.test:8080{entityPath}?{encoded}", absoluteUrl);
        Assert.Null(sentUrl);

        await query.ToListAsync();
        Assert.Equal(absoluteUrl, sentUrl);
    }

    [OpcenterFact]
    public async Task OpcenterAuthenticatesAndReadsMaterialPropertiesThroughOData()
    {
        ConfigureTestOpcenter();
        try
        {
            var sample = await Material.Queryable().Select(m => m.Id).FirstOrDefaultAsync();
            Assert.NotNull(sample);
            Assert.NotEqual(Guid.Empty, sample.Id);

            var material = await Material.Queryable()
                .Where(m => m.Id == sample.Id)
                .Includes(m => m.Properties)
                .FirstOrDefaultAsync();

            Assert.NotNull(material);
            Assert.Equal(sample.Id, material.Id);
            Assert.NotNull(material.Properties);
            Assert.All(material.Properties, property => Assert.Equal(material.Id, property.Material_Id));
        }
        finally
        {
            // Other tests must never inherit the live endpoint or credentials.
            OpcenterSdk.Configure("opcenter.test");
        }
    }

    [Fact]
    public async Task MatMsEntitiesQueryMaterialAppAndReadPublishedProperties()
    {
        var responses = new Dictionary<string, string>
        {
            [nameof(Material)] = "{\"NId\":\"MAT-1\",\"Revision\":\"A\",\"MaterialGroups\":[{\"NId\":\"GROUP-1\"}]}",
            [nameof(MaterialGroup)] = "{\"NId\":\"GROUP-1\"}",
            [nameof(MaterialProperty)] = $"{{\"NId\":\"Weight\",\"Material_Id\":\"{Id}\",\"PropertyType\":\"Quantity\"}}",
            [nameof(MaterialTemplate)] = "{\"NId\":\"TEMPLATE-1\",\"IsDefault\":true}",
            [nameof(MaterialTemplateProperty)] = "{\"NId\":\"Description\",\"PropertyType\":1}"
        };
        using var client = Configure(request =>
        {
            const string prefix = "/sit-svc/Application/Material/odata/";
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.NotNull(request.RequestUri);
            Assert.StartsWith(prefix, request.RequestUri.AbsolutePath);
            var entitySet = request.RequestUri.AbsolutePath[prefix.Length..];
            if (entitySet == nameof(Material))
            {
                Assert.Equal("?$filter=NId eq 'MAT-1'&$expand=MaterialGroups", Uri.UnescapeDataString(request.RequestUri.Query));
            }

            return Task.FromResult($"{{\"value\":[{responses[entitySet]}]}}");
        });

        var materials = await Material.Queryable().Where(row => row.NId == "MAT-1")
            .Includes(row => row.MaterialGroups).ToListAsync();
        var material = Assert.Single(materials);
        Assert.Equal("A", material.Revision);
        Assert.Equal("GROUP-1", Assert.Single(material.MaterialGroups!).NId);
        Assert.Equal("GROUP-1", Assert.Single(MaterialGroup.GetRemoteEntities()).NId);

        var property = Assert.Single(await MaterialProperty.GetRemoteEntitiesAsync(new Dictionary<string, string> { ["top"] = "1" }));
        Assert.Equal(Guid.Parse(Id), property.Material_Id);
        Assert.Equal(SupportedTypes.Quantity, property.PropertyType);
        Assert.True(Assert.Single(await MaterialTemplate.Queryable().ToListAsync()).IsDefault);
        Assert.Equal(SupportedTypes.String, Assert.Single(MaterialTemplateProperty.GetRemoteEntities("$top=1")).PropertyType);
    }

    [Fact]
    public async Task QueryableEntityReadsAViewWithOnlyAGuidKey()
    {
        using var client = Configure(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.NotNull(request.RequestUri);
            Assert.Equal("/sit-svc/Application/Reference/odata/SampleView", request.RequestUri.AbsolutePath);
            Assert.Equal($"?$filter=Id eq {Id}", Uri.UnescapeDataString(request.RequestUri.Query));
            return Task.FromResult($"{{\"value\":[{{\"Id\":\"{Id}\"}}]}}");
        });
        var id = Guid.Parse(Id);

        var rows = await SampleView.Queryable().Where(row => row.Id == id).ToListAsync();

        Assert.Equal(id, Assert.Single(rows).Id);
    }

    [Theory]
    [InlineData("typed", "$top=20")]
    [InlineData("anonymous", "$top=20")]
    [InlineData("dictionary", "$filter=contains(NId,'A&B''s')", "$top=20")]
    [InlineData("expression", "$filter=contains(NId,'A&B''s')")]
    public async Task ReadingFunctionSendsParametersSeparatelyFromQueryOptions(string input, params string[] expectedOptions)
    {
        using var client = Configure(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Null(request.Content);
            Assert.NotNull(request.RequestUri);
            Assert.Equal("/sit-svc/Application/Configuration/odata/GetConfigurationKeyList(function=@x)",
                request.RequestUri.AbsolutePath);
            var options = request.RequestUri.Query[1..].Split('&');
            Assert.StartsWith("@x=%7B", options[0]);
            using var functionParameters = JsonDocument.Parse(Uri.UnescapeDataString(options[0][3..]));
            Assert.Equal(Guid.Parse(Id), functionParameters.RootElement.GetProperty("ConfigurationAppDomain_Id").GetGuid());
            Assert.Equal(expectedOptions, options.Skip(1).Select(Uri.UnescapeDataString));
            return Task.FromResult("{\"@odata.count\":1,\"value\":[{\"NId\":\"UNNeededWI\",\"Val\":\"true\"}]}");
        });

        var id = Guid.Parse(Id);
        var request = new GetConfigurationKeyList.Request(id);
        var parameters = new { configurationAppDomain_id = id };
        var search = "A&B's";
        var page = await (input switch
        {
            "typed" => GetConfigurationKeyList.QueryAsync(request, query: "$top=20"),
            "anonymous" => GetConfigurationKeyList.QueryAsync(parameters, query: "$top=20"),
            "dictionary" => GetConfigurationKeyList.QueryAsync(request, new Dictionary<string, string>
            {
                ["filter"] = "contains(NId,'A&B''s')",
                ["$top"] = "20"
            }),
            "expression" => GetConfigurationKeyList.QueryAsync(parameters, key => key.NId!.Contains(search)),
            _ => throw new ArgumentOutOfRangeException(nameof(input))
        });

        Assert.True(page.Succeeded);
        Assert.Equal("UNNeededWI", Assert.Single(page.Value).NId);
        Assert.Equal(1L, page.Count);
    }

    [Theory]
    [InlineData(typeof(Apps.UDMApp), "UDM", "WorkOrder", true, true)]
    [InlineData(typeof(Apps.SBTaskApp), "SBTask", "WorkOrder", true, true)]
    [InlineData(typeof(Apps.PICoreApp), "PICore", "WorkOrder", true, false)]
    [InlineData(typeof(Apps.MaterialIssuingApp), "MaterialIssuing", "WorkOrder", true, false)]
    [InlineData(typeof(Apps.SamplingApp), "Sampling", "WorkOrder", true, false)]
    [InlineData(typeof(Apps.OPCUAHandshakeForPRApp), "OPCUAHandshakeForPR", "WorkOrder", true, false)]
    [InlineData(typeof(Apps.EquipmentAllocationApp), "EquipmentAllocation", "EquipmentAllocation_WorkOrder", false, false)]
    public async Task WorkOrderFamilyUsesPublishedRoutesAndSharedTypes(
        Type app, string route, string orderSet, bool hasOperations, bool hasUserFields)
    {
        var expectedPaths = new Queue<string>();
        expectedPaths.Enqueue(orderSet);
        if (hasOperations) expectedPaths.Enqueue("WorkOrderOperation");
        if (hasUserFields) expectedPaths.Enqueue("WorkOrderUserField");

        using var client = Configure(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal($"/sit-svc/Application/{route}/odata/{expectedPaths.Dequeue()}", request.RequestUri!.AbsolutePath);
            return Task.FromResult("{\"value\":[{\"NId\":\"WO-1\"}]}");
        });

        var orders = Assert.IsType<ODataEntitySet<WorkOrder>>(app.GetProperty("WorkOrders")!.GetValue(null));
        var page = await orders.Queryable().Where(x => x.NId == "WO-1").Take(1).ToPageAsync();
        Assert.True(page.Succeeded);
        Assert.NotNull(page.Value);
        var order = Assert.Single(page.Value);
        Assert.Equal("WO-1", order.NId);
        Assert.Null(order.UserFields);

        var operations = app.GetProperty("WorkOrderOperations")?.GetValue(null);
        Assert.Equal(hasOperations, operations != null);
        if (hasOperations)
        {
            var set = Assert.IsType<ODataEntitySet<WorkOrderOperation>>(operations);
            Assert.NotNull(await set.Queryable().FirstOrDefaultAsync());
        }

        var fields = app.GetProperty("WorkOrderUserFields")?.GetValue(null);
        Assert.Equal(hasUserFields, fields != null);
        if (hasUserFields)
        {
            var set = Assert.IsType<ODataEntitySet<WorkOrderUserField>>(fields);
            Assert.Single(set.Queryable().ToList());
        }
        Assert.Empty(expectedPaths);
    }

    [Fact]
    public async Task ExpandedWorkOrderUsesSharedOperationAndUserFieldTypes()
    {
        using var client = Configure(request =>
        {
            Assert.Equal("/sit-svc/Application/SBTask/odata/WorkOrder", request.RequestUri!.AbsolutePath);
            Assert.Equal("?$expand=WorkOrderOperations,UserFields", Uri.UnescapeDataString(request.RequestUri.Query));
            return Task.FromResult("{\"value\":[{\"WorkOrderOperations\":[{\"NId\":\"OP-1\"}],\"UserFields\":[{\"NId\":\"UF-1\"}]}]}");
        });

        var result = await Apps.SBTaskApp.WorkOrders.Queryable().Includes(x => x.WorkOrderOperations, x => x.UserFields).ToListAsync();
        var order = Assert.Single(result);
        Assert.Equal("OP-1", Assert.IsType<WorkOrderOperation>(Assert.Single(order.WorkOrderOperations!)).NId);
        Assert.Equal("UF-1", Assert.IsType<WorkOrderUserField>(Assert.Single(order.UserFields!)).NId);
    }

    [Fact]
    public void WorkOrderQueriesRejectUnpublishedMembersAtTheSelectedApp()
    {
        Assert.Throws<NotSupportedException>(() => Apps.PICoreApp.WorkOrders.Queryable().Includes(x => x.UserFields));
        Assert.Throws<NotSupportedException>(() => Apps.EquipmentAllocationApp.WorkOrders.Queryable().Select(x => x.WorkOrderOperations));
        Assert.Throws<NotSupportedException>(() => Apps.SamplingApp.WorkOrderOperations.Queryable()
            .Includes(x => x.WorkOrderOperationMaterialRequirements));
        Assert.Throws<NotSupportedException>(() => Apps.MaterialIssuingApp.WorkOrderOperations.Queryable()
            .Where(x => x.WorkOrder!.UserFields == null));
        Assert.Contains("WorkOrderOperationMaterialRequirements", Apps.PICoreApp.WorkOrderOperations.Queryable()
            .Includes(x => x.WorkOrderOperationMaterialRequirements).ToUrl());
    }

    [Fact]
    public void EachWorkOrderModelHasOneExportedEntityType()
    {
        var entities = typeof(EntityBase).Assembly.GetExportedTypes().Where(typeof(EntityBase).IsAssignableFrom);
        foreach (var model in new[] { typeof(WorkOrder), typeof(WorkOrderOperation), typeof(WorkOrderUserField) })
        {
            Assert.Equal(model, Assert.Single(entities, t => t.Name == model.Name));
        }
        Assert.DoesNotContain(entities, t => t.Name == "EquipmentAllocation_WorkOrder");
    }

    [Fact]
    public async Task EveryPublishedEntityRouteReturnsItsFunctionalBlockModel()
    {
        var sdk = typeof(EntityBase).Assembly;
        var expected = new Dictionary<string, (Type EntityType, string QueryEntry)>();
        using var stream = typeof(OpcenterSdkTests).Assembly.GetManifestResourceStream("OP2307.EntitySets.txt")!;
        using var reader = new StreamReader(stream);
        var modelTypes = new HashSet<Type>();
        while (reader.ReadLine() is { } line)
        {
            if (line.StartsWith('#')) continue;
            var parts = line.Split('|', StringSplitOptions.TrimEntries);
            Assert.Equal(3, parts.Length);
            var type = sdk.GetType(parts[0], throwOnError: true)!;
            modelTypes.Add(type);
            expected.Add(parts[2], (type, parts[1]));
        }

        var exportedEntities = sdk.GetExportedTypes().Where(t => typeof(EntityBase).IsAssignableFrom(t)
            && t.IsDefined(typeof(OpcenterAppAttribute)));
        Assert.True(modelTypes.SetEquals(exportedEntities));

        var expectedPath = string.Empty;
        using var client = Configure(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal(expectedPath, request.RequestUri!.AbsolutePath);
            return Task.FromResult("{\"value\":[{}]}");
        });

        var probe = typeof(OpcenterSdkTests).GetMethod(nameof(ReadOneEntity), BindingFlags.NonPublic | BindingFlags.Static)!;
        foreach (var app in sdk.GetExportedTypes().Where(t => t.Namespace == "Opcenter.Sdk.Apps"))
        {
            Assert.EndsWith("App", app.Name);
            var appName = app.Name[..^3];
            foreach (var entry in app.GetProperties(BindingFlags.Public | BindingFlags.Static))
            {
                var set = entry.GetValue(null)!;
                var entityType = entry.PropertyType.GetGenericArguments().Single();
                var name = (string)entry.PropertyType.GetProperty("Name")!.GetValue(set)!;
                var route = $"{appName}/{name}";
                Assert.True(expected.Remove(route, out var mapping), route);
                Assert.Equal(mapping.EntityType, entityType);
                Assert.Equal(mapping.QueryEntry, $"Apps.{app.Name}.{entry.Name}");
                expectedPath = $"/sit-svc/Application/{appName}/odata/{name}";
                await (Task)probe.MakeGenericMethod(entityType).Invoke(null, new[] { set })!;
            }
        }
        Assert.Empty(expected);
    }

    private static async Task ReadOneEntity<T>(ODataEntitySet<T> set) where T : EntityBase
    {
        Assert.IsType<T>(await set.Queryable().FirstOrDefaultAsync());
    }

    [Fact]
    public void EachPublishedOperationHasOneEntryUnderItsPublishingApp()
    {
        var routes = new HashSet<(Type Kind, string App, string Name)>();
        foreach (var type in typeof(OpcenterSdk).Assembly.GetExportedTypes().Where(t => !t.IsAbstract))
        {
            for (var parent = type.BaseType; parent != null; parent = parent.BaseType)
            {
                if (!parent.IsGenericType) continue;
                var kind = parent.GetGenericTypeDefinition();
                if (kind != typeof(AppCommandBase<,,>) && kind != typeof(ReadingFunctionBase<,,>)) continue;

                var app = type.GetCustomAttribute<OpcenterAppAttribute>(inherit: true)!.Name;
                var category = kind == typeof(AppCommandBase<,,>) ? "Commands" : "ReadingFunctions";
                Assert.Equal($"Opcenter.Sdk.Apps.{app}.{category}", type.Namespace);
                Assert.True(routes.Add((kind, app, type.Name)), $"{category}/{app}/{type.Name}");
                break;
            }
        }
        Assert.Contains((typeof(ReadingFunctionBase<,,>), "StepFlow", "RF_GetStepFlowNextStep"), routes);
        Assert.Contains((typeof(AppCommandBase<,,>), "Material", "CreateMaterial"), routes);
    }

    [Fact]
    public async Task SharedStepFlowFunctionReadsItsPublishedResult()
    {
        using var client = Configure(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("/sit-svc/Application/StepFlow/odata/RF_GetStepFlowNextStep(function=@x)", request.RequestUri!.AbsolutePath);
            return Task.FromResult("{\"value\":[{\"NextStep\":{\"NId\":\"STEP-2\"}}]}");
        });
        var input = new Apps.StepFlow.ReadingFunctions.RF_GetStepFlowNextStep.Request("FLOW-1", "STEP-1", "NEXT");
        var page = await Apps.StepFlow.ReadingFunctions.RF_GetStepFlowNextStep.QueryAsync(input);
        Assert.True(page.Succeeded);
        Assert.NotNull(page.Value);
        Assert.Equal("STEP-2", Assert.Single(page.Value).NextStep?.NId);
    }

    [Fact]
    public async Task SharedEntityDefaultQueryUsesThePublishedPrefix()
    {
        using var client = Configure(request =>
        {
            Assert.Equal("/sit-svc/Application/OPCUAConnect/odata/OPCUAConnect_EquipmentToAutomationNode",
                request.RequestUri!.AbsolutePath);
            return Task.FromResult("{\"value\":[]}");
        });
        Assert.Empty(await Librarys.OPCUAConnect_OP.Entities.EquipmentToAutomationNode.Queryable().ToListAsync());
    }

    [Fact]
    public void CharacteristicMaterialParametersKeepTheirOwnContract()
    {
        var input = typeof(Apps.WorkInstruction.Commands.AssociateReferencedMaterialsToCharacteristicRepresentation.Request);
        Assert.Equal(typeof(List<Librarys.CHR_MS.Contracts.Material>),
            input.GetProperty("ReferencedMaterials")!.PropertyType);
        Assert.IsType<ODataEntitySet<Librarys.MAT_MS.Entities.Material>>(Apps.PICoreApp.Materials);
    }

    [Fact]
    public async Task AppSpecificFieldsSurviveMaterializationAndAreCheckedOnDefaultAndExplicitQueries()
    {
        Assert.Throws<NotSupportedException>(() => AutomationChannel.Queryable().Select(x => x.AccessPoint));
        Assert.Throws<NotSupportedException>(() => Apps.AutomationApp.AutomationNodeTypeParameters.Queryable()
            .Where(x => x.MinValue == "10"));
        using var client = Configure(request =>
        {
            Assert.Equal("/sit-svc/Application/WIForOPCUA/odata/WIForOPCUA_AutomationChannel", request.RequestUri!.AbsolutePath);
            return Task.FromResult("{\"value\":[{\"AccessPoint\":\"test-node\",\"Rack\":2}]}");
        });

        var channel = Assert.Single(await Apps.WIForOPCUAApp.AutomationChannels.Queryable()
            .Select(x => new { x.AccessPoint, x.Rack }).ToListAsync());
        Assert.Equal("test-node", channel.AccessPoint);
        Assert.Equal((short)2, channel.Rack);
    }

    [Theory]
    [InlineData(typeof(WorkOrder), "dbo.WorkOrder_Siemens_S_552758459", nameof(WorkOrder.NId), true)]
    [InlineData(typeof(WorkOrderOperation), "dbo.WorkOrderOperation__171792286", nameof(WorkOrderOperation.Sequence), true)]
    [InlineData(typeof(WorkOrderUserField), "dbo.WorkOrderUserField__677382887", nameof(WorkOrderUserField.UserFieldType), true)]
    public void SqlSugarMapsEachWorkOrderEntityToItsPublishedTable(Type type, string table, string property, bool nullable)
    {
        var services = new ConfigureExternalServices().AddOpcenterMappings();
        services.AddOpcenterMappings();
        using var db = CreateMappingClient(services);
        var entity = db.EntityMaintenance.GetEntityInfo(type);

        Assert.Equal(table, entity.DbTableName);
        var id = Assert.Single(entity.Columns, column => column.IsPrimarykey);
        Assert.Equal(nameof(EntityBase.Id), id.DbColumnName);
        Assert.False(id.IsIdentity);
        Assert.False(id.IsNullable);

        var scalar = entity.Columns.Single(column => column.PropertyName == property);
        Assert.Equal(property, scalar.DbColumnName);
        Assert.Equal(nullable, scalar.IsNullable);
        Assert.False(scalar.IsIgnore);
        Assert.All(new[] { nameof(Entity.AId), nameof(Entity.CreatedOn), nameof(Entity.LastUpdatedOn),
            nameof(Entity.IsDeleted), nameof(Entity.IsFrozen), nameof(Entity.ToBeCleaned), nameof(Entity.EntityType), nameof(Entity.ConcurrencyVersion) },
            field => Assert.False(entity.Columns.Single(column => column.PropertyName == field).IsIgnore));
        Assert.True(entity.Columns.Single(column => column.PropertyName == nameof(Entity.ConcurrencyToken)).IsIgnore);
        var version = entity.Columns.Single(column => column.PropertyName == nameof(Entity.OptimisticVersion));
        Assert.False(version.IsIgnore);
        Assert.False(version.IsNullable);
        Assert.True(version.IsOnlyIgnoreInsert);
        Assert.True(version.IsOnlyIgnoreUpdate);

        var sql = type == typeof(WorkOrder) ? db.Queryable<WorkOrder>().ToSql().Key
            : type == typeof(WorkOrderOperation) ? db.Queryable<WorkOrderOperation>().ToSql().Key
            : db.Queryable<WorkOrderUserField>().ToSql().Key;
        Assert.Contains("[dbo].[" + table[4..] + "]", sql, StringComparison.Ordinal);
        Assert.Contains("[CreatedOn]", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("[ConcurrencyToken]", sql, StringComparison.Ordinal);
        if (type != typeof(WorkOrder))
        {
            Assert.Contains("[WorkOrder_Id]", sql, StringComparison.Ordinal);
            Assert.Contains("[WorkOrder_IsDeleted]", sql, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData(typeof(ActualMaterialMTU), "ActualMaterialMTU__1871174980", nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial))]
    [InlineData(typeof(InspectionOrderToWorkOrder), "InspectionOrderToWo_158989701", nameof(InspectionOrderToWorkOrder.WorkOrder))]
    [InlineData(typeof(MaterialRequirementMTU), "MaterialRequiremen_2042899922", nameof(MaterialRequirementMTU.WorkOrderOperationMaterialRequirement))]
    [InlineData(typeof(WorkOrderHeaderParameter), "WorkOrderHeaderPar_1415093556", nameof(WorkOrderHeaderParameter.WorkOrder))]
    [InlineData(typeof(WorkOrderOperationActualEquipment), "WorkOrderOperation_1945809747", nameof(WorkOrderOperationActualEquipment.WorkOrderOperation))]
    [InlineData(typeof(WorkOrderOperationActualMaterial), "WorkOrderOperation_1724462461", nameof(WorkOrderOperationActualMaterial.WorkOrderOperation))]
    [InlineData(typeof(WorkOrderOperationEquipmentRequirement), "WorkOrderOperationEq_36425342", nameof(WorkOrderOperationEquipmentRequirement.WorkOrderOperation))]
    [InlineData(typeof(WorkOrderOperationInspectionRequirement), "WorkOrderOperationI_705622714", nameof(WorkOrderOperationInspectionRequirement.WorkOrderOperationMaterialRequirement))]
    [InlineData(typeof(WorkOrderOperationParameterSpecification), "WorkOrderOperation_1075185191", nameof(WorkOrderOperationParameterSpecification.WorkOrderOperation))]
    [InlineData(typeof(WorkOrderOperationWorkProcess), "WorkOrderOperation_1504451725", nameof(WorkOrderOperationWorkProcess.WorkOrderOperation))]
    [InlineData(typeof(WorkOrderOperationMaterialRequirement), "WorkOrderOperation_2072960688", nameof(WorkOrderOperationMaterialRequirement.WorkOrderOperation))]
    public void SqlSugarRegistersPICoreTablesAndTheirCompositeParentRelationships(Type type, string tableName, string parentName)
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var entity = db.EntityMaintenance.GetEntityInfo(type);
        var key = Assert.Single(entity.Columns, column => column.IsPrimarykey);
        var parent = Assert.Single(entity.Columns, column => column.PropertyName == parentName);
        var deletionKey = Assert.Single(entity.Columns, column => column.PropertyName == parentName + "_IsDeleted");

        Assert.Equal("dbo." + tableName, entity.DbTableName);
        Assert.Equal(nameof(EntityBase.Id), key.DbColumnName);
        Assert.False(key.IsIdentity);
        Assert.False(key.IsNullable);
        Assert.Equal(NavigateType.Dynamic, parent.Navigat.GetNavigateType());
        Assert.True(deletionKey.IsNullable);

        using var keys = JsonDocument.Parse(parent.Navigat.GetName());
        var pairs = keys.RootElement.EnumerateArray()
            .Select(pair => (pair.GetProperty("m").GetString(), pair.GetProperty("c").GetString()))
            .ToArray();
        var expectedPairs = new (string?, string?)[]
        {
            (parentName + "_IsDeleted", nameof(Entity.IsDeleted)),
            (parentName + "_Id", nameof(EntityBase.Id))
        };
        Assert.Equal(expectedPairs, pairs);
    }

    [Fact]
    public void SqlSugarUsesPhysicalAliasesAndKeepsPICoreODataNames()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var id = Guid.NewGuid();
        var sql = db.Queryable<ActualMaterialMTU>()
            .Where(row => row.WorkOrderOperationActualMaterial_Id == id)
            .ToSql();

        var inspectionSql = db.Queryable<WorkOrderOperationInspectionRequirement>()
            .Where(row => row.CharacteristicRepresentationNId == "Characteristic-A")
            .ToSql();

        Assert.Contains("[WorkOrderOperationA_137907620] =", sql.Key, StringComparison.Ordinal);
        Assert.Contains("[WorkOrderOperationA_277071946]", sql.Key, StringComparison.Ordinal);
        Assert.Contains("[QuantityValue.Quantity]", sql.Key, StringComparison.Ordinal);
        Assert.Equal(id, Assert.Single(sql.Value).Value);
        Assert.Contains("[CharacteristicRepre_139989535] =", inspectionSql.Key, StringComparison.Ordinal);
        Assert.Contains("[CharacteristicRepr_1198744929]", inspectionSql.Key, StringComparison.Ordinal);

        var odataUrl = ActualMaterialMTU.Queryable().Select(row => row.WorkOrderOperationActualMaterial_Id).ToUrl();
        Assert.Contains(nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial_Id), odataUrl, StringComparison.Ordinal);
        Assert.Throws<NotSupportedException>(() =>
            ActualMaterialMTU.Queryable().Where(row => row.WorkOrderOperationActualMaterial_IsDeleted == 0));
        Assert.DoesNotContain(nameof(ActualMaterialMTU.WorkOrderOperationActualMaterial_IsDeleted),
            JsonSerializer.Serialize(new ActualMaterialMTU { WorkOrderOperationActualMaterial_IsDeleted = 7 }));
    }

    [Theory]
    [InlineData(typeof(StatusType), nameof(StatusType.StateMachineNId), "StateMachineNId.Status")]
    [InlineData(typeof(StatusType), nameof(StatusType.StatusNId), "StatusNId.Status")]
    [InlineData(typeof(QuantityType), nameof(QuantityType.UoMNId), "UoMNId.Quantity")]
    [InlineData(typeof(QuantityType), nameof(QuantityType.QuantityValue), "QuantityValue.Quantity")]
    [InlineData(typeof(global::Opcenter.Sdk.Librarys.BPF_MS.Reading.DesignValueType_Siemens_SimaticIT_MasterData_BPF_MS_MSModel_Types), "Model", "Model.Design")]
    [InlineData(typeof(global::Opcenter.Sdk.Librarys.WI_MS.Reading.WorkInstructionDesignValueType_Siemens_SimaticIT_MasterData_WI_MS_MSModel_Types), "Model", "Model.Design")]
    public void SqlSugarRegistersOwnedColumnNames(Type type, string propertyName, string columnName)
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var entity = db.EntityMaintenance.GetEntityInfo(type);
        var column = Assert.Single(entity.Columns, candidate => candidate.PropertyName == propertyName);

        Assert.Equal(columnName, column.DbColumnName);
        Assert.True(column.IsNullable);
    }

    [Fact]
    public void SqlSugarFiltersWorkOrderOperationsByThePhysicalStatusColumn()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        const string status = "Ready";

        var parameterized = db.Queryable<WorkOrderOperation>()
            .Where("[StatusNId.Status] = @status", new { status })
            .ToSql();
        var expression = db.Queryable<WorkOrderOperation>()
            .Where(_ => SqlFunc.MappingColumn<string>("[StatusNId.Status]") == status)
            .ToSql();

        Assert.Contains("[StatusNId.Status] = @status", parameterized.Key, StringComparison.Ordinal);
        Assert.Equal(status, Assert.Single(parameterized.Value).Value);
        Assert.Contains("[StatusNId.Status] =", expression.Key, StringComparison.Ordinal);
        Assert.DoesNotContain("Ready", expression.Key, StringComparison.Ordinal);
        Assert.Equal(status, Assert.Single(expression.Value).Value);
    }

    [Fact]
    public void SqlSugarReadsWorkOrderValueObjectsFromColumnsOnTheSameTable()
    {
        var services = new ConfigureExternalServices().AddOpcenterMappings();
        using var sqlServer = CreateMappingClient(services);

        var orderSql = sqlServer.Queryable<WorkOrder>().ToSql().Key;
        var operationSql = sqlServer.Queryable<WorkOrderOperation>().ToSql().Key;
        foreach (var column in new[] { "[StateMachineNId.Status]", "[StatusNId.Status]" })
        {
            Assert.Contains(column, orderSql, StringComparison.Ordinal);
            Assert.Contains(column, operationSql, StringComparison.Ordinal);
        }
        Assert.Contains("[UoMNId.Quantity]", orderSql, StringComparison.Ordinal);
        Assert.Contains("[QuantityValue.Quantity]", orderSql, StringComparison.Ordinal);
        Assert.Equal(1, orderSql.Split("[QuantityValue.Quantity]", StringSplitOptions.None).Length - 1);
        Assert.Equal(1, operationSql.Split("[StatusNId.Status]", StringSplitOptions.None).Length - 1);
        Assert.DoesNotContain("JOIN", orderSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("JOIN", operationSql, StringComparison.OrdinalIgnoreCase);

        // Keep the maximum decimal precision covered even when the database contains only whole quantities.
        const decimal quantity = 12345678901234.12345678901234m;
        using var result = new DataTable();
        result.Columns.Add("StateMachineNId.Status", typeof(string));
        result.Columns.Add("StatusNId.Status", typeof(string));
        result.Columns.Add("UoMNId.Quantity", typeof(string));
        result.Columns.Add("QuantityValue.Quantity", typeof(decimal));
        result.Rows.Add("Order", "Released", "kg", quantity);

        var binder = new SqlServerDbBind { Context = sqlServer.Context };
        using var reader = result.CreateDataReader();
        var order = Assert.Single(binder.DataReaderToList<WorkOrder>(typeof(WorkOrder), reader));
        Assert.Equal("Order", order.Status?.StateMachineNId);
        Assert.Equal("Released", order.Status?.StatusNId);
        Assert.Equal("kg", order.Quantity?.UoMNId);
        Assert.Equal(quantity, order.Quantity?.QuantityValue);
    }

    [SqlServerFact]
    public async Task SqlSugarReadsOrderQuantityAndOperationStatusFromSqlServer()
    {
        using var db = CreateTestDatabaseClient();
        using var orders = db.Ado.GetDataTable(
            "SELECT TOP (1) Id, [UoMNId.Quantity], [QuantityValue.Quantity] FROM dbo.WorkOrder_Siemens_S_552758459 "
            + "WHERE IsDeleted = 0 AND [QuantityValue.Quantity] IS NOT NULL ORDER BY Id");
        var sample = Assert.Single(orders.AsEnumerable());
        var orderId = sample.Field<Guid>("Id");
        var order = await db.Queryable<WorkOrder>().Where(o => o.Id == orderId).SingleAsync();
        Assert.Equal(sample.Field<string?>("UoMNId.Quantity"), order.Quantity?.UoMNId);
        Assert.Equal(sample.Field<decimal>("QuantityValue.Quantity"), order.Quantity?.QuantityValue);

        using var operations = db.Ado.GetDataTable(
            "SELECT TOP (1) Id, [StateMachineNId.Status], [StatusNId.Status] FROM dbo.WorkOrderOperation__171792286 "
            + "WHERE IsDeleted = 0 AND [StatusNId.Status] IS NOT NULL ORDER BY Id");
        var expected = Assert.Single(operations.AsEnumerable());
        var operationId = expected.Field<Guid>("Id");
        var operation = await db.Queryable<WorkOrderOperation>().Where(o => o.Id == operationId).SingleAsync();
        Assert.Equal(expected.Field<string?>("StateMachineNId.Status"), operation.Status?.StateMachineNId);
        Assert.Equal(expected.Field<string>("StatusNId.Status"), operation.Status?.StatusNId);
    }

    [Fact]
    public void SqlSugarUsesBothWorkOrderNavigationsWithoutMixingOperationUserFields()
    {
        var services = new ConfigureExternalServices().AddOpcenterMappings();
        using var db = CreateMappingClient(services);
        var workOrder = db.EntityMaintenance.GetEntityInfo<WorkOrder>();
        var operation = db.EntityMaintenance.GetEntityInfo<WorkOrderOperation>();
        var userField = db.EntityMaintenance.GetEntityInfo<WorkOrderUserField>();

        CheckNavigation(workOrder, nameof(WorkOrder.WorkOrderOperations), fromWorkOrder: true);
        CheckNavigation(workOrder, nameof(WorkOrder.UserFields), fromWorkOrder: true);
        CheckNavigation(operation, nameof(WorkOrderOperation.WorkOrder), fromWorkOrder: false);
        CheckNavigation(userField, nameof(WorkOrderUserField.WorkOrder), fromWorkOrder: false);

        var operationFields = operation.Columns.Single(column => column.PropertyName == nameof(WorkOrderOperation.UserFields));
        Assert.True(operationFields.IsIgnore);
        Assert.Equal(NavigateType.Dynamic, operationFields.Navigat.GetNavigateType());
        using var operationKeys = JsonDocument.Parse(operationFields.Navigat.GetName());
        Assert.Equal(nameof(WorkOrderOperationUserField.WorkOrderOperation_IsDeleted),
            operationKeys.RootElement[0].GetProperty("c").GetString());
        Assert.Equal(nameof(WorkOrderOperationUserField.WorkOrderOperation_Id),
            operationKeys.RootElement[1].GetProperty("c").GetString());

        foreach (var entity in new[] { operation, userField })
        {
            var foreignKey = entity.Columns.Single(column => column.PropertyName == nameof(WorkOrderOperation.WorkOrder_Id));
            Assert.Equal("WorkOrder_Id", foreignKey.DbColumnName);
            Assert.True(foreignKey.IsNullable);
            Assert.False(foreignKey.IsIgnore);
        }

        static void CheckNavigation(EntityInfo entity, string property, bool fromWorkOrder)
        {
            var column = entity.Columns.Single(candidate => candidate.PropertyName == property);
            Assert.True(column.IsIgnore);
            Assert.Equal(NavigateType.Dynamic, column.Navigat.GetNavigateType());
            using var keys = JsonDocument.Parse(column.Navigat.GetName());
            var mappedPairs = keys.RootElement.EnumerateArray().Select(pair =>
                (pair.GetProperty("m").GetString()!, pair.GetProperty("c").GetString()!)).ToArray();
            var expected = new[] { (nameof(Entity.IsDeleted), "WorkOrder_IsDeleted"), (nameof(EntityBase.Id), "WorkOrder_Id") };
            Assert.Equal(fromWorkOrder ? expected : expected.Select(pair => (pair.Item2, pair.Item1)).ToArray(), mappedPairs);
        }
    }

    [Fact]
    public void SqlSugarRegistrationPreservesExistingMappingsForOtherTypes()
    {
        var services = new ConfigureExternalServices
        {
            EntityNameService = (type, entity) =>
            {
                if (type == typeof(SampleView))
                {
                    entity.DbTableName = "CustomSampleView";
                }
            }
        };
        Assert.Same(services, services.AddOpcenterMappings());
        using var db = CreateMappingClient(services);

        Assert.Equal("CustomSampleView", db.EntityMaintenance.GetEntityInfo<SampleView>().DbTableName);
    }

    [Fact]
    public void SqlSugarRegistersExistingModelsAcrossFunctionalBlocks()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());

        var material = db.Queryable<Material>().ToSql().Key;
        var configuration = db.Queryable<ConfigurationKey>().ToSql().Key;
        var equipment = db.Queryable<global::Opcenter.Sdk.Librarys.EQU_MS.Entities.EquipmentConfigurationPropertyAttribute>()
            .ToSql().Key;

        Assert.Contains("[dbo].[Material_Siemens_Si_170253665]", material, StringComparison.Ordinal);
        Assert.Contains("[dbo].[ConfigurationKey_S_1328015939]", configuration, StringComparison.Ordinal);
        Assert.Contains("[ConfigurationAppDom_452515054]", configuration, StringComparison.Ordinal);
        Assert.Contains("[EquipmentConfigura_1040664026]", equipment, StringComparison.Ordinal);
    }

    [Fact]
    public void SqlSugarKeepsOwnedColumnNamesDistinctWithinAnEntity()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var material = db.Queryable<global::Opcenter.Sdk.Librarys.CHR_MS.Entities.CharacteristicRepresentationReferencedMaterial>()
            .ToSql().Key;
        var signature = db.Queryable<global::Opcenter.Sdk.Librarys.ES_MS.Entities.SignatureConfiguration>()
            .ToSql().Key;
        var task = db.Queryable<global::Opcenter.Sdk.Librarys.TSK_OP.Entities.Task>().ToSql().Key;

        Assert.Contains("[UoMNId.SampleQuantity]", material, StringComparison.Ordinal);
        Assert.Contains("[UoMNId.LowerTolerance]", material, StringComparison.Ordinal);
        Assert.Contains("[UoMNId.UpperTolerance]", material, StringComparison.Ordinal);
        Assert.Contains("[UoMNId.NominalValue]", material, StringComparison.Ordinal);
        Assert.Contains("[Id.Signer]", signature, StringComparison.Ordinal);
        Assert.Contains("[Id]", signature, StringComparison.Ordinal);
        Assert.Contains("[TaskFlow.TaskFlow]", task, StringComparison.Ordinal);
    }

    [Fact]
    public void SqlSugarRegistersTheVerifiedTemplateQualityAndBatchTables()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var tables = new Dictionary<Type, string>
        {
            [typeof(MasterDataTemplate)] = "MasterDataTemplate_1180080737",
            [typeof(OperationalDataTemplate)] = "OperationalDataTem_1840320327",
            [typeof(CharacteristicSpecification)] = "CharacteristicSpeci_112675600",
            [typeof(CharacteristicRepresentation_ESScenario)] = "CharacteristicRepr_1726957173",
            [typeof(FailureReference)] = "FailureReference_Si_891881769",
            [typeof(RuntimeCharacteristicRepresentationContainer)] = "RuntimeCharacteristi_58800709",
            [typeof(InspectionAcquisitionContext)] = "InspectionAcquisiti_557646680",
            [typeof(InspectionExecutionEngine)] = "InspectionExecutio_1268541852",
            [typeof(TimeBasedInspectionExecutionEngine)] = "TimeBasedInspection_505718701",
            [typeof(PartBasedChrReprContainer)] = "PartBasedChrReprCon_649761839",
            [typeof(CandidateSerial)] = "CandidateSerial_Si_1322327770",
            [typeof(Attachment)] = "Attachment_Siemens__264466462",
            [typeof(QualityAction)] = "QualityAction_Sieme_826740324",
            [typeof(MasterRecipeInfo)] = "MasterRecipeInfo_Si_974395258",
            [typeof(FormulaCategoryInfo)] = "FormulaCategoryInfo_231784524",
            [typeof(FormulaInfo)] = "FormulaInfo_Siemens_155547875"
        };

        foreach (var (type, table) in tables)
        {
            var entity = db.EntityMaintenance.GetEntityInfo(type);
            Assert.Equal("dbo." + table, entity.DbTableName);
            var key = Assert.Single(entity.Columns, column => column.IsPrimarykey);
            Assert.Equal(nameof(EntityBase.Id), key.DbColumnName);
            Assert.False(key.IsIdentity);
        }
    }

    [Fact]
    public void SqlSugarReadsVerifiedScenarioHeadersAndFileReferencesFromPhysicalColumns()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var scenario = db.Queryable<CharacteristicRepresentation_ESScenario>().ToSql().Key;
        var runtime = db.Queryable<RuntimeCharacteristicRepresentation>().ToSql().Key;
        var recipe = db.Queryable<MasterRecipeInfo>().ToSql().Key;
        var formula = db.Queryable<FormulaInfo>().ToSql().Key;
        var attachment = db.Queryable<Attachment>().ToSql().Key;

        foreach (var sql in new[] { scenario, runtime })
        {
            Assert.Contains("[NId.ScenarioConfiguration]", sql, StringComparison.Ordinal);
            Assert.Contains("[ActionLabel_Scenari_445603372]", sql, StringComparison.Ordinal);
        }

        foreach (var sql in new[] { recipe, formula })
        {
            Assert.Contains("[Data]", sql, StringComparison.Ordinal);
            Assert.Contains("[PCellName.Header]", sql, StringComparison.Ordinal);
            Assert.Contains("[Handle.Header]", sql, StringComparison.Ordinal);
            Assert.Contains("[Name.Header]", sql, StringComparison.Ordinal);
            Assert.Contains("[Version.Header]", sql, StringComparison.Ordinal);
        }

        Assert.Contains("[Id.FileAttachment]", attachment, StringComparison.Ordinal);
        Assert.Contains("[Id.IconAttachment]", attachment, StringComparison.Ordinal);
    }

    [Fact]
    public void SqlSugarUsesBothPhysicalKeyComponentsForNewInspectionNavigations()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var sample = db.EntityMaintenance.GetEntityInfo<InspectionSample>();
        var context = db.EntityMaintenance.GetEntityInfo<InspectionAcquisitionContext>();
        var fk = sample.Columns.Single(column => column.PropertyName == nameof(InspectionSample.InspectionAcquisitionContext_Id));
        var deletedFk = sample.Columns.Single(column =>
            column.PropertyName == nameof(InspectionSample.InspectionAcquisitionContext_IsDeleted));

        Assert.Equal("InspectionAcquisit_1042894776", fk.DbColumnName);
        Assert.Equal("InspectionAcquisit_1632630579", deletedFk.DbColumnName);

        var toContext = sample.Columns.Single(column => column.PropertyName == nameof(InspectionSample.InspectionAcquisitionContext));
        var toSamples = context.Columns.Single(column => column.PropertyName == nameof(InspectionAcquisitionContext.InspectionSamples));
        Assert.Equal(NavigateType.Dynamic, toContext.Navigat.GetNavigateType());
        Assert.Equal(NavigateType.Dynamic, toSamples.Navigat.GetNavigateType());

        using var parentKeys = JsonDocument.Parse(toContext.Navigat.GetName());
        using var childKeys = JsonDocument.Parse(toSamples.Navigat.GetName());
        Assert.Equal(deletedFk.PropertyName, parentKeys.RootElement[0].GetProperty("m").GetString());
        Assert.Equal(nameof(Entity.IsDeleted), parentKeys.RootElement[0].GetProperty("c").GetString());
        Assert.Equal(fk.PropertyName, parentKeys.RootElement[1].GetProperty("m").GetString());
        Assert.Equal(nameof(EntityBase.Id), parentKeys.RootElement[1].GetProperty("c").GetString());
        Assert.Equal(deletedFk.PropertyName, childKeys.RootElement[0].GetProperty("c").GetString());
        Assert.Equal(fk.PropertyName, childKeys.RootElement[1].GetProperty("c").GetString());

        var engine = db.Queryable<TimeBasedInspectionExecutionEngine>().ToSql().Key;
        Assert.Contains("[MandatoryInspection_643555723]", engine, StringComparison.Ordinal);
        Assert.Contains("[TimeBasedInspectio_2085175551]", engine, StringComparison.Ordinal);
        Assert.Contains("[TimeBasedInspection_899176184]", engine, StringComparison.Ordinal);
    }

    [SqlServerFact]
    public async Task SqlSugarNullableProjectionKeepsMissingMaterialRevisionFlagDistinctFromFalse()
    {
        using var db = CreateTestDatabaseClient();
        const string sample = "SELECT NId, CAST(Flag AS bit) AS IsCurrent, 0 AS IsDeleted "
            + "FROM (VALUES ('A', NULL), ('B', 0), ('C', 1)) AS flags(NId, Flag)";
        var materials = await db.SqlQueryable<Material>(sample)
            .Where(m => m.IsDeleted == 0)
            .OrderBy(m => m.NId)
            .Select(m => new { m.NId, IsCurrent = (bool?)m.IsCurrent })
            .ToListAsync();

        Assert.Equal(new bool?[] { null, false, true }, materials.Select(m => m.IsCurrent));
    }

    [SqlServerFact]
    public void SqlSugarIncludesMaterialsAndMaterialGroupsUsingBothForeignKeyComponents()
    {
        using var db = CreateTestDatabaseClient();
        const string links = " FROM dbo.[Material-To-Materia_299161986] l "
            + "JOIN dbo.MaterialGroup_Siem_2035655829 g ON g.Id = l.MaterialGroup_Id AND g.IsDeleted = l.MaterialGroup_IsDeleted "
            + "JOIN dbo.Material_Siemens_Si_170253665 m ON m.Id = l.Material_Id AND m.IsDeleted = l.Material_IsDeleted";
        var groupId = Assert.Single(db.Ado.SqlQuery<Guid>("SELECT TOP (1) g.Id" + links
            + " WHERE g.IsDeleted = 0 AND m.IsDeleted = 0 ORDER BY g.Id"));
        var group = db.Queryable<MaterialGroup>().Includes(g => g.Materials).Where(g => g.Id == groupId).Single();
        var expectedMaterials = db.Ado.SqlQuery<Guid>("SELECT DISTINCT m.Id" + links + " WHERE g.Id = @groupId", new { groupId });
        Assert.NotEmpty(expectedMaterials);
        Assert.Equal(expectedMaterials.OrderBy(id => id), group.Materials!.Select(m => m.Id).OrderBy(id => id));

        var materialId = expectedMaterials.First();
        var material = db.Queryable<Material>().Includes(m => m.MaterialGroups).Where(m => m.Id == materialId).Single();
        var expectedGroups = db.Ado.SqlQuery<Guid>("SELECT DISTINCT g.Id" + links + " WHERE m.Id = @materialId", new { materialId });
        Assert.Contains(groupId, expectedGroups);
        Assert.Equal(expectedGroups.OrderBy(id => id), material.MaterialGroups!.Select(g => g.Id).OrderBy(id => id));
    }

    [SqlServerFact]
    public async Task SqlSugarLoadsMaterialFacetsForTheirMatchingParents()
    {
        using var db = CreateTestDatabaseClient();
        const string standard = "Siemens.OpcenterEX.FN.MasterData.MaterialLabeling_MS.MSModel.DataModel.MaterialLabeling";
        using var labels = db.Ado.GetDataTable(
            "SELECT TOP (2) Id, Material_Id, DefaultLabelTempla_1094204880, SampleLabelTemplate_295710669 "
            + "FROM dbo.MaterialFacet_Siem_2004883028 WHERE IsDeleted = 0 AND Material_IsDeleted = 0 "
            + "AND EntityType = @standard ORDER BY Material_Id", new { standard });
        Assert.NotEmpty(labels.Rows);
        var ids = labels.AsEnumerable().Select(r => r.Field<Guid>("Material_Id")).Distinct().ToList();
        Assert.Null(db.Queryable<Material>().Where(m => m.Id == ids[0]).First().Facets);
        var rows = await db.Queryable<Material>().Includes(m => m.Facets).Where(m => ids.Contains(m.Id)).ToListAsync();
        Assert.Equal(ids.Count, rows.Count);
        foreach (var row in rows)
        {
            var parentId = row.Id;
            var expected = db.Ado.SqlQuery<Guid>("SELECT Id FROM dbo.MaterialFacet_Siem_2004883028 "
                + "WHERE Material_Id = @parentId AND Material_IsDeleted = 0 AND IsDeleted = 0", new { parentId });
            Assert.Equal(expected.OrderBy(id => id), row.Facets!.Select(f => f.Id).OrderBy(id => id));
            Assert.All(row.Facets!, facet =>
            {
                Assert.Same(row, facet.Material);
                Assert.Equal(row.Id, facet.Material_Id);
                Assert.Equal(row.IsDeleted, facet.ParentIsDeleted);
                Assert.Equal(0L, facet.IsDeleted);
            });
            Assert.DoesNotContain("Facets", JsonSerializer.Serialize(row));
        }

        foreach (var sample in labels.AsEnumerable())
        {
            var parent = rows.Single(m => m.Id == sample.Field<Guid>("Material_Id"));
            var label = parent.Facets!.OfType<IMaterialLabeling>().Single(f => f.Id == sample.Field<Guid>("Id"));
            Assert.Equal(sample.Field<string?>("DefaultLabelTempla_1094204880"), label.DefaultLabelTemplate);
            Assert.Equal(sample.Field<string?>("SampleLabelTemplate_295710669"), label.SampleLabelTemplate);
        }
    }

    [SqlServerFact]
    public void SqlSugarMaterializesRegisteredAndUnknownSiteFacetsAndSkipsDeletedRows()
    {
        const string custom = "Example.Plant.Material.DataModel.LabelExtension";
        const string unknown = "Other.Plant.Material.DataModel.LabelExtension";
        OpcenterFacets.Register<SiteLabel>(custom, (facet, row) =>
        {
            Assert.Equal(0L, row.Get<long>("IsDeleted"));
            facet.Label = row.Get<string?>("Site.Label");
            facet.Limit = row.Get<decimal?>("SiteLimit");
        });

        // These optional site columns need not exist in the target database.
        using var db = CreateTestDatabaseClient();
        var material = db.Queryable<Material>().Where(m => m.IsDeleted == 0).First();
        const string sql = "SELECT NEWID() AS Id, EntityType, 'test-kind' AS Discriminator, CAST(Deleted AS bigint) AS IsDeleted, "
            + "@id AS Material_Id, CAST(0 AS bigint) AS Material_IsDeleted, 'custom' AS [Site.Label], 2.5 AS SiteLimit "
            + "FROM (VALUES (@custom, 0), (@custom, 1), (@unknown, 0)) AS samples(EntityType, Deleted)";
        using var data = db.Ado.GetDataTable(sql, new { id = material.Id, custom, unknown });
        var binder = new SqlServerDbBind { Context = db.Context };
        using var reader = data.CreateDataReader();
        material.Facets = binder.DataReaderToList<MaterialFacet>(typeof(MaterialFacet), reader);

        Assert.Equal(2, material.Facets.Count);
        var site = Assert.Single(material.Facets.OfType<SiteLabel>());
        Assert.Equal("custom", site.Label);
        Assert.Equal(2.5m, site.Limit);
        Assert.Equal("test-kind", site.Discriminator);
        Assert.Equal(custom, site.EntityType);
        Assert.NotEqual(Guid.Empty, site.Id);
        Assert.Same(material, site.Material);
        var fallback = Assert.IsType<MaterialFacet>(material.Facets.Single(f => f.EntityType == unknown));
        Assert.Equal(material.Id, fallback.Material_Id);
    }

    [Fact]
    public void FacetRegistrationRejectsAmbiguousOrDuplicateTypesAndStaysOutsideOData()
    {
        const string standard = "Siemens.OpcenterEX.FN.MasterData.MaterialLabeling_MS.MSModel.DataModel.MaterialLabeling";
        const string custom = "Example.Plant.Material.DataModel.DuplicateLabel";
        OpcenterFacets.Register<SiteLabel>(custom, (_, _) => { });
        Assert.Throws<InvalidOperationException>(() => OpcenterFacets.Register<SiteLabel>(custom, (_, _) => { }));
        Assert.Throws<InvalidOperationException>(() => OpcenterFacets.Register<SiteLabel>(standard, (_, _) => { }));
        Assert.Throws<ArgumentException>(() => OpcenterFacets.Register<SiteLabel>("LabelExtension", (_, _) => { }));
        Assert.Throws<NotSupportedException>(() => Material.Queryable().Includes(x => x.Facets));
    }

    [SqlServerFact]
    public void SqlSugarResolvesMaterialRequirementFacetsUsingTheShortenedCompositeForeignKey()
    {
        using var db = CreateTestDatabaseClient();
        const string entityType = "Siemens.SimaticIT.UAPI.OperationalData.PICore_OP.OPModel.DataModel."
            + "WorkOrderOperationMaterialRequirementExtended";
        using var samples = db.Ado.GetDataTable(
            "SELECT TOP (1) r.Id, r.[UoMNId.Quantity], r.[QuantityValue.Quantity], f.Id AS FacetId, "
            + "f.Direction_WorkOrder_491702267, f.Tolerance_WorkOrder_336009311 "
            + "FROM dbo.WorkOrderOperation_2072960688 r JOIN dbo.WorkOrderOperation_1711901002 f "
            + "ON r.Id = f.WorkOrderOperation_1198099144 AND r.IsDeleted = f.WorkOrderOperationM_977314239 "
            + "WHERE r.IsDeleted = 0 AND f.IsDeleted = 0 AND f.EntityType = @entityType ORDER BY r.Id", new { entityType });
        var sample = Assert.Single(samples.AsEnumerable());
        var id = sample.Field<Guid>("Id");
        var requirement = db.Queryable<WorkOrderOperationMaterialRequirement>()
            .Includes(s => s.Facets).Where(s => s.Id == id).First();
        var facet = requirement.Facets!.OfType<IWorkOrderOperationMaterialRequirementExtended>()
            .Single(f => f.Id == sample.Field<Guid>("FacetId"));
        Assert.IsType<WorkOrderOperationMaterialRequirementExtended>(facet);
        Assert.Same(requirement, facet.WorkOrderOperationMaterialRequirement);
        Assert.Equal(id, facet.WorkOrderOperationMaterialRequirement_Id);
        Assert.Equal(sample.Field<string?>("Direction_WorkOrder_491702267"), facet.Direction);
        Assert.Equal(sample.Field<decimal?>("Tolerance_WorkOrder_336009311"), facet.Tolerance);
        Assert.Equal(sample.Field<string?>("UoMNId.Quantity"), requirement.Quantity?.UoMNId);
        Assert.Equal(sample.Field<decimal?>("QuantityValue.Quantity"), requirement.Quantity?.QuantityValue);
    }

    private sealed class SiteLabel : MaterialFacet
    {
        public string? Label { get; set; }

        public decimal? Limit { get; set; }
    }

    [SqlServerFact]
    public void SqlSugarIncludesMaterialPropertiesUsingBothForeignKeyComponents()
    {
        using var db = CreateTestDatabaseClient();
        var materialId = Assert.Single(db.Ado.SqlQuery<Guid>(
            "SELECT TOP (1) m.Id FROM dbo.Material_Siemens_Si_170253665 m JOIN dbo.MaterialProperty_S_1277555573 p "
            + "ON p.Material_Id = m.Id AND p.Material_IsDeleted = m.IsDeleted WHERE m.IsDeleted = 0 ORDER BY m.Id"));
        var material = db.Queryable<Material>().Includes(m => m.Properties).Where(m => m.Id == materialId).Single();
        using var expected = db.Ado.GetDataTable("SELECT Id, PropertyValue FROM dbo.MaterialProperty_S_1277555573 "
            + "WHERE Material_Id = @materialId AND Material_IsDeleted = 0", new { materialId });
        var properties = material.Properties!.ToDictionary(p => p.Id);
        Assert.NotEmpty(properties);
        Assert.Equal(expected.Rows.Count, properties.Count);
        foreach (var row in expected.AsEnumerable())
        {
            var property = properties[row.Field<Guid>("Id")];
            Assert.Equal(materialId, property.Material_Id);
            Assert.Equal(material.IsDeleted, property.Material_IsDeleted);
            Assert.Equal(row.Field<string?>("PropertyValue"), property.PropertyValue);
        }
    }

    [SqlServerFact]
    public void SqlSugarIncludesProcessDefinitionsWithTheirSameTableDesign()
    {
        using var db = CreateTestDatabaseClient();
        using var samples = db.Ado.GetDataTable(
            "SELECT TOP (1) l.ProcessContextDefinition_Id, d.Id, d.[Model.Design] "
            + "FROM dbo.[ProcessDefinition-T_814320492] l JOIN dbo.ProcessDefinition__1680138349 d "
            + "ON l.ProcessDefinition_Id = d.Id AND l.ProcessDefinition_IsDeleted = d.IsDeleted "
            + "WHERE l.ProcessContextDefin_156915182 = 0 AND d.IsDeleted = 0 AND d.[Model.Design] IS NOT NULL ORDER BY d.Id");
        var sample = Assert.Single(samples.AsEnumerable());
        var contextId = sample.Field<Guid>("ProcessContextDefinition_Id");
        var definitionId = sample.Field<Guid>("Id");
        var context = db.Queryable<ProcessContextDefinition>()
            .Includes(c => c.ProcessDefinitions).Where(c => c.Id == contextId && c.IsDeleted == 0).Single();
        var included = context.ProcessDefinitions!.Single(d => d.Id == definitionId);
        var direct = db.Queryable<ProcessDefinition>().Where(d => d.Id == definitionId).Single();
        Assert.True(sample.Field<string>("Model.Design") == included.Design?.Model, "Included Design.Model differs from Model.Design.");
        Assert.True(direct.Design?.Model == included.Design?.Model, "Direct and included Design.Model differ.");
    }

    [Fact]
    public void SqlSugarResolvesShortenedAssociationColumnsInBothEquipmentConfigurationDirections()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var toGroups = db.EntityMaintenance.GetEntityInfo<EquipmentConfiguration>()
            .Columns.Single(column => column.PropertyName == nameof(EquipmentConfiguration.EquipmentGroupConfigurations)).Navigat;
        var toConfigurations = db.EntityMaintenance.GetEntityInfo<EquipmentGroupConfiguration>()
            .Columns.Single(column => column.PropertyName == nameof(EquipmentGroupConfiguration.EquipmentConfigurations)).Navigat;

        Assert.Equal(NavigateType.ManyToMany, toGroups.GetNavigateType());
        Assert.Equal(NavigateType.ManyToMany, toConfigurations.GetNavigateType());
        Assert.Equal(toGroups.GetMappingType(), toConfigurations.GetMappingType());
        Assert.Equal(toGroups.GetMappingAId(), toConfigurations.GetMappingBId());
        Assert.Equal(toGroups.GetMappingBId(), toConfigurations.GetMappingAId());

        var link = db.EntityMaintenance.GetEntityInfo(toGroups.GetMappingType());
        Assert.Equal("dbo.EquipmentGroupConf_1916788568", link.DbTableName);
        var groupId = link.Columns.Single(column => column.PropertyName == toGroups.GetMappingBId());
        Assert.Equal("EquipmentGroupConf_1118171532", groupId.DbColumnName);
        Assert.Equal(toGroups.GetWhereSql(), toConfigurations.GetWhereSql());
        Assert.Contains("[related].[Id] = [EquipmentGroupConf_1916788568].[EquipmentGroupConf_1118171532]", toGroups.GetWhereSql());
        Assert.Contains("[related].[IsDeleted] = [EquipmentGroupConf_1916788568].[EquipmentGroupConf_1004021465]", toGroups.GetWhereSql());
        Assert.Contains("[related].[IsDeleted] = [EquipmentGroupConf_1916788568].[EquipmentConfigura_1094855428]", toGroups.GetWhereSql());
    }

    [Fact]
    public void SqlSugarRequiresBothDeletionMarkersForMaterialGroupLinks()
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var toGroups = db.EntityMaintenance.GetEntityInfo<Material>().Columns
            .Single(c => c.PropertyName == nameof(Material.MaterialGroups)).Navigat;
        var toMaterials = db.EntityMaintenance.GetEntityInfo<MaterialGroup>().Columns
            .Single(c => c.PropertyName == nameof(MaterialGroup.Materials)).Navigat;
        Assert.Equal(toGroups.GetWhereSql(), toMaterials.GetWhereSql());
        Assert.Contains("[related].[IsDeleted] = [Material-To-Materia_299161986].[Material_IsDeleted]", toGroups.GetWhereSql());
        Assert.Contains("[related].[IsDeleted] = [Material-To-Materia_299161986].[MaterialGroup_IsDeleted]", toGroups.GetWhereSql());
    }

    [Theory]
    [InlineData(typeof(Material), nameof(Material.Properties),
        nameof(MaterialProperty.Material_Id), nameof(MaterialProperty.Material_IsDeleted))]
    [InlineData(typeof(Material), nameof(Material.Facets), nameof(Facet.ParentId), nameof(Facet.ParentIsDeleted))]
    [InlineData(typeof(WorkOrderOperationMaterialRequirement), nameof(WorkOrderOperationMaterialRequirement.Facets),
        nameof(Facet.ParentId), nameof(Facet.ParentIsDeleted))]
    [InlineData(typeof(WorkProcessElement), nameof(WorkProcessElement.Outgoing),
        nameof(WorkProcessLink.FromElement_Id), nameof(WorkProcessLink.FromElement_IsDeleted))]
    [InlineData(typeof(WorkProcessElement), nameof(WorkProcessElement.Incoming),
        nameof(WorkProcessLink.ToElement_Id), nameof(WorkProcessLink.ToElement_IsDeleted))]
    [InlineData(typeof(MTUOperationMaterial), nameof(MTUOperationMaterial.MTUOperationsSource),
        nameof(MTUOperationTracking.SourceMaterial_Id), nameof(MTUOperationTracking.SourceMaterial_IsDeleted))]
    [InlineData(typeof(MTUOperationMaterial), nameof(MTUOperationMaterial.MTUOperationsDestination),
        nameof(MTUOperationTracking.DestinationMaterial_Id), nameof(MTUOperationTracking.DestinationMaterial_IsDeleted))]
    public void SqlSugarUsesTheConfirmedDirectionOfEachCompositeNavigation(
        Type entityType, string property, string foreignId, string foreignIsDeleted)
    {
        using var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings());
        var navigation = db.EntityMaintenance.GetEntityInfo(entityType).Columns
            .Single(column => column.PropertyName == property).Navigat;

        Assert.Equal(NavigateType.Dynamic, navigation.GetNavigateType());
        using var keys = JsonDocument.Parse(navigation.GetName());
        var childProperties = keys.RootElement.EnumerateArray().ToDictionary(
            key => key.GetProperty("m").GetString()!, key => key.GetProperty("c").GetString());
        Assert.Equal(2, childProperties.Count);
        Assert.Equal(foreignId, childProperties[nameof(EntityBase.Id)]);
        Assert.Equal(foreignIsDeleted, childProperties[nameof(Entity.IsDeleted)]);
    }

    [Fact]
    public void SqlSugarForeignKeyDeletionFlagsStayOutsideODataContracts()
    {
        var flags = typeof(EntityBase).Assembly.GetExportedTypes()
            .Where(typeof(EntityBase).IsAssignableFrom)
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(property => property.Name.EndsWith("_IsDeleted", StringComparison.Ordinal))
            .ToArray();

        Assert.NotEmpty(flags);
        foreach (var flag in flags)
        {
            Assert.NotNull(flag.GetCustomAttribute<System.Text.Json.Serialization.JsonIgnoreAttribute>());

            var publication = Assert.Single(flag.CustomAttributes,
                attribute => attribute.AttributeType.Name == "PublishedInAttribute");
            var apps = Assert.IsAssignableFrom<IEnumerable<CustomAttributeTypedArgument>>(
                Assert.Single(publication.ConstructorArguments).Value);
            Assert.Empty(apps);
        }
    }

    [Fact]
    public void WorkOrderForeignKeyDiscriminatorStaysOutsideTheODataContract()
    {
        Assert.Throws<NotSupportedException>(() => WorkOrderOperation.Queryable().Where(row => row.WorkOrder_IsDeleted == 0));
        Assert.Throws<NotSupportedException>(() => WorkOrderUserField.Queryable().Select(row => row.WorkOrder_IsDeleted));
        Assert.DoesNotContain("WorkOrder_IsDeleted", JsonSerializer.Serialize(new WorkOrderOperation { WorkOrder_IsDeleted = 0 }));
        Assert.DoesNotContain("WorkOrder_IsDeleted", JsonSerializer.Serialize(new WorkOrderUserField { WorkOrder_IsDeleted = 0 }));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("plant-01")]
    public async Task UmcUsesTheConfiguredOpcenterAddressAndAnIndependentSession(string? plantId)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var listener = new TcpListener(IPAddress.Loopback, 0);
        using var listenSocket = listener.Server;
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        OpcenterSdk.Configure($"http://127.0.0.1:{port}", plantId: plantId);
        (string Path, int Status, string Body, string? Cookie)[] responses =
        {
            ("login", 200, "{\"result\":0}", "first"),
            ("login", 200, "{\"result\":0}", "second"),
            ("identity", 200, "{\"result\":0,\"user\":{\"username\":\"plant\\\\reader\",\"fullname\":\"Directory Reader\"}}", null),
            ("identity", 200, "{\"result\":0,\"user\":{\"username\":\"reader2\"}}", null),
            ("users", 200, "{\"result\":0,\"users\":[{\"id\":1073741852,\"name\":\"reader\"}]}", null),
            ("users/1073741852", 200, "{\"result\":0,\"users\":{\"id\":1073741852,\"name\":\"reader\",\"firstname\":\"Directory\"}}", null),
            ("groups", 200, "{\"result\":0,\"groups\":[{\"id\":628,\"name\":\"Operators\"}]}", null),
            ("groups/628", 200, "{\"result\":0,\"group\":{\"id\":628,\"name\":\"Operators\",\"users\":[{\"id\":1073741852,\"name\":\"reader\"}]}}", null),
            ("groups", 200, "{\"result\":48}", null),
            ("groups", 403, "<html>Forbidden</html>", null)
        };
        var server = RespondToUmcRequestsAsync(listener, responses, timeout.Token);

        using var umc = await UmcClient.ConnectAsync(@"plant\reader", "p+&=", timeout.Token);
        using var otherUmc = await UmcClient.ConnectAsync("reader2", "p+&=", timeout.Token);
        Assert.Equal(@"plant\reader", (await umc.GetIdentityAsync(timeout.Token)).UserName);
        Assert.Equal("reader2", (await otherUmc.GetIdentityAsync(timeout.Token)).UserName);

        var reader = Assert.Single(await umc.GetUsersAsync(timeout.Token));
        Assert.Equal(1073741852, reader.Id);
        Assert.Equal("Directory", (await umc.GetUserAsync(reader.Id, timeout.Token)).FirstName);

        var group = Assert.Single(await umc.GetGroupsAsync(timeout.Token));
        Assert.Null(group.Members);
        var details = await umc.GetGroupAsync(group.Id, timeout.Token);
        Assert.Equal(reader.Id, Assert.Single(details.Members!).Id);

        var expired = await Assert.ThrowsAsync<UmcRequestException>(() => umc.GetGroupsAsync(timeout.Token));
        Assert.Equal(HttpStatusCode.OK, expired.StatusCode);
        Assert.Equal(48, expired.ResultCode);
        var forbidden = await Assert.ThrowsAsync<UmcRequestException>(() => umc.GetGroupsAsync(timeout.Token));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Null(forbidden.ResultCode);
        await server;
    }

    [Theory]
    [InlineData(401, 2, "account is locked")]
    [InlineData(200, 3, "account is disabled")]
    [InlineData(401, 4, "user name or password is incorrect")]
    [InlineData(200, 6, "password must be changed")]
    [InlineData(401, 7, "password has expired")]
    [InlineData(401, 39, "account has expired")]
    [InlineData(401, 358, "login token is invalid")]
    [InlineData(401, 359, "does not allow this authentication method")]
    [InlineData(400, 999, "result code 999")]
    [InlineData(502, null, "BadGateway")]
    public async Task UmcLoginFailureReportsTheReturnedReason(int status, int? resultCode, string reason)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var listener = new TcpListener(IPAddress.Loopback, 0);
        using var listenSocket = listener.Server;
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        OpcenterSdk.Configure($"http://127.0.0.1:{port}");
        var body = resultCode.HasValue
            ? $"{{\"operation\":\"loginresult\",\"result\":{resultCode}}}"
            : "<html>Bad Gateway</html>";
        var server = RespondToUmcRequestsAsync(listener,
            new[] { ("login", status, body, (string?)null) }, timeout.Token);

        var error = await Assert.ThrowsAsync<UmcRequestException>(() =>
            UmcClient.ConnectAsync(@"plant\reader", "p+&=", timeout.Token));
        Assert.Equal((HttpStatusCode)status, error.StatusCode);
        Assert.Equal(resultCode, error.ResultCode);
        Assert.Contains(reason, error.Message, StringComparison.Ordinal);
        await server;
    }

    private static async Task RespondToUmcRequestsAsync(
        TcpListener listener,
        IEnumerable<(string Path, int Status, string Body, string? Cookie)> responses,
        CancellationToken cancellationToken)
    {
        const string basePath = "/UMC/slwapi/";
        var requestIndex = 0;
        foreach (var response in responses)
        {
            using var connection = await listener.AcceptTcpClientAsync(cancellationToken);
            using var stream = connection.GetStream();
            using var reader = new StreamReader(stream, Encoding.ASCII, leaveOpen: true);
            var requestLine = await reader.ReadLineAsync().WaitAsync(cancellationToken);
            Assert.Equal($"POST {basePath}{response.Path} HTTP/1.1", requestLine);

            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            while (await reader.ReadLineAsync().WaitAsync(cancellationToken) is { Length: > 0 } header)
            {
                var separator = header.IndexOf(':');
                headers[header[..separator]] = header[(separator + 1)..].Trim();
            }

            Assert.False(headers.ContainsKey("Authorization"));
            if (response.Path == "login")
            {
                Assert.False(headers.ContainsKey("Cookie"));
                Assert.Equal("application/x-www-form-urlencoded", headers["Content-Type"]);
                var buffer = new char[int.Parse(headers["Content-Length"])];
                Assert.Equal(buffer.Length, await reader.ReadBlockAsync(buffer.AsMemory(), cancellationToken));
                var formValues = new string(buffer).Split('&').Select(WebUtility.UrlDecode);
                Assert.Contains(requestIndex == 0 ? @"user=plant\reader" : "user=reader2", formValues);
                Assert.Contains("password=p+&=", formValues);
            }
            else
            {
                Assert.Equal(requestIndex == 3 ? "umc=second" : "umc=first", headers["Cookie"]);
            }

            var cookie = response.Cookie is null ? "" : $"Set-Cookie: umc={response.Cookie}; Path={basePath}; HttpOnly\r\n";
            var mediaType = response.Body.StartsWith('<') ? "text/html" : "application/json";
            var rawResponse = $"HTTP/1.1 {response.Status} UMC\r\nConnection: close\r\nContent-Type: {mediaType}\r\n"
                + $"Content-Length: {Encoding.UTF8.GetByteCount(response.Body)}\r\n{cookie}\r\n{response.Body}";
            await stream.WriteAsync(Encoding.UTF8.GetBytes(rawResponse), cancellationToken);
            requestIndex++;
        }
    }

    private static SqlSugarClient CreateMappingClient(ConfigureExternalServices services, string connectionString = "")
    {
        // Metadata and SQL generation tests do not open a database connection.
        return new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = connectionString,
            DbType = DbType.SqlServer,
            InitKeyType = InitKeyType.Attribute,
            IsAutoCloseConnection = true,
            ConfigureExternalServices = services
        });
    }

    private static JsonElement LoadTestSettings()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
        {
            if (!File.Exists(Path.Combine(directory.FullName, "Opcenter.Sdk.sln")))
            {
                continue;
            }

            var path = Path.Combine(directory.FullName, "appsettings.json");
            if (!File.Exists(path))
            {
                return default;
            }

            using var file = File.OpenRead(path);
            using var settings = JsonDocument.Parse(file, new JsonDocumentOptions
            {
                AllowTrailingCommas = true,
                CommentHandling = JsonCommentHandling.Skip
            });
            return settings.RootElement.Clone();
        }

        return default;
    }

    private abstract class IntegrationFactAttribute : FactAttribute
    {
        protected IntegrationFactAttribute(string section)
        {
            var settings = TestSettings.Value;
            if (settings.ValueKind == JsonValueKind.Undefined || !settings.TryGetProperty(section, out _))
            {
                Skip = $"Configure {section} in appsettings.json beside Opcenter.Sdk.sln to run this integration test.";
            }
        }
    }

    private sealed class SqlServerFactAttribute : IntegrationFactAttribute
    {
        public SqlServerFactAttribute() : base(DatabaseSection) { }
    }

    private sealed class OpcenterFactAttribute : IntegrationFactAttribute
    {
        public OpcenterFactAttribute() : base(OpcenterSection) { }
    }

    private static void ConfigureTestOpcenter()
    {
        var api = TestSettings.Value.GetProperty(OpcenterSection);
        OpcenterSdk.Configure(
            RequiredString(api, "BaseURL"),
            username: RequiredString(api, "UserNId"),
            password: RequiredString(api, "Password"));
    }

    private static string RequiredString(JsonElement section, string name)
    {
        if (!section.TryGetProperty(name, out var property) || property.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(property.GetString()))
        {
            throw new InvalidOperationException($"Specify {name} in appsettings.json.");
        }

        return property.GetString()!;
    }

    private static SqlSugarClient CreateTestDatabaseClient()
    {
        var connection = TestSettings.Value.GetProperty(DatabaseSection).EnumerateArray().Single();
        if (RequiredString(connection, "DbType") != nameof(DbType.SqlServer))
        {
            throw new InvalidOperationException("Configure one SQL Server connection in appsettings.json.");
        }

        var db = CreateMappingClient(new ConfigureExternalServices().AddOpcenterMappings(),
            RequiredString(connection, "ConnectionString"));
        db.Aop.OnLogExecuting = (sql, _) =>
        {
            if (!sql.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Database integration tests only run SELECT queries.");
            }
        };
        return db;
    }

    private static HttpClient Configure(Func<HttpRequestMessage, Task<string>> response)
    {
        var client = new HttpClient(new StubHandler(request =>
        {
            Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
            return response(request);
        }));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test-token");
        OpcenterSdk.Configure("opcenter.test", httpClient: client);
        return client;
    }

    [OpcenterApp(OpcenterApps.Reference)]
    private sealed class SampleView : QueryableEntity<SampleView>
    {
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _response;

        internal StubHandler(Func<HttpRequestMessage, Task<string>> response)
            : this(async (request, _) =>
            {
                var json = await response(request).ConfigureAwait(false);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
            })
        {
        }

        internal StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> response)
        {
            _response = response;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return _response(request, cancellationToken);
        }
    }
}

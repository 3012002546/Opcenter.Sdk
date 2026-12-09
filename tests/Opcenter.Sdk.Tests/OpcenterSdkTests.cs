using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Opcenter.Sdk.ReferenceData.Commands.Configuration;
using Opcenter.Sdk.ReferenceData.Configuration_RF;
using Opcenter.Sdk.ReferenceData.ReadingFunctions.Configuration;
using Xunit;

namespace Opcenter.Sdk.Tests;

public sealed class OpcenterSdkTests
{
    private const string Id = "92a859fb-6cf8-4924-9e08-fccd8421824c";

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

    private static HttpClient Configure(Func<HttpRequestMessage, Task<string>> response)
    {
        var client = new HttpClient(new StubHandler(response));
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
        private readonly Func<HttpRequestMessage, Task<string>> _response;

        internal StubHandler(Func<HttpRequestMessage, Task<string>> response)
        {
            _response = response;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
            var json = await _response(request).ConfigureAwait(false);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }
    }
}

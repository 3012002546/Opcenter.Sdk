using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Opcenter.Sdk.ReferenceData.Commands.Configuration;
using Opcenter.Sdk.ReferenceData.Configuration_RF;
using Xunit;

namespace Opcenter.Sdk.Tests;

public sealed class OpcenterSdkTests
{
    private const string Id = "92a859fb-6cf8-4924-9e08-fccd8421824c";

    [Fact]
    public async Task CommandBindsAnonymousParametersAndReadsTheResponse()
    {
        using var client = Configure(async request =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("/sit-svc/Application/Configuration/odata/AddConfigurationAppDomain", request.RequestUri?.AbsolutePath);
            Assert.NotNull(request.Content);
            using var body = JsonDocument.Parse(await request.Content.ReadAsStringAsync());
            Assert.Equal("IntegrationSettings", body.RootElement.GetProperty("command").GetProperty("NId").GetString());
            return $"{{\"Succeeded\":true,\"ConfigurationAppDomainId\":\"{Id}\"}}";
        });

        var result = await AddConfigurationAppDomain.SendCommand(new { nid = "IntegrationSettings" });

        Assert.True(result.Succeeded);
        Assert.Equal(Guid.Parse(Id), result.ConfigurationAppDomainId);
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

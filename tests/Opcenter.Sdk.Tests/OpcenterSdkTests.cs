using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Opcenter.Sdk.Apps.Configuration.ReadingFunctions;
using Opcenter.Sdk.Apps.Material.Commands;
#if !LEGACY
using System.Data;
using Opcenter.Sdk.Librarys.PICore_OP.Facets;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Opcenter.Sdk.SqlSugar;
using Opcenter.Sdk.Umc;
using global::SqlSugar;
using DbType = global::SqlSugar.DbType;
#endif
using System.Text.Json;
using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using Xunit;

#if LEGACY
namespace Opcenter.Sdk.Tests
{
#else
namespace Opcenter.Sdk.Tests;
#endif

public sealed class OpcenterSdkTests : IDisposable
{
#if !LEGACY
#nullable disable warnings
#endif
    [Fact]
    public void StandardInitModifierResolvesToTheLoadedSdkSetter()
    {
        var modifier = Type.GetType("System.Runtime.CompilerServices.IsExternalInit, Opcenter.Sdk", true);
        var setter = typeof(UpdateMaterial.Request).GetProperty(nameof(UpdateMaterial.Request.Name)).SetMethod;
        Assert.Equal(modifier, Assert.Single(setter.ReturnParameter.GetRequiredCustomModifiers()));
    }

    [Fact]
    public async Task HttpContractsPreserveRoutesAndDoNotRetryCommands()
    {
#if LEGACY
        Assert.Equal(".NETStandard,Version=v2.0", ((System.Runtime.Versioning.TargetFrameworkAttribute)
            Attribute.GetCustomAttribute(typeof(Material).Assembly, typeof(System.Runtime.Versioning.TargetFrameworkAttribute))).FrameworkName);
#endif
        using (var data = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "http.fixture"))))
        using (var client = new HttpClient(new OfflineHandler(data.RootElement)))
        {
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", "bW9jaw==");
            OpcenterSdk.Configure("op.example.com", "Line 1", client, "mock", "mock");
            var id = data.RootElement.GetProperty("id").GetGuid();
            var term = data.RootElement.GetProperty("filter").GetString();
            var query = Material.Queryable().Where(m => m.Name.Contains(term)).Includes(m => m.Facets);
            Assert.Empty(Assert.Single(await query.ToListAsync()).Facets);
            Assert.Equal("nId", Assert.Throws<ArgumentNullException>(() => new CreateMaterial.Request(null, "01")).ParamName);
            await Assert.ThrowsAnyAsync<ArgumentException>(() => UpdateMaterial.SendCommand(new { Name = "sample" }));
            var result = await UpdateMaterial.SendCommand(new { id, Name = "sample" });
            Assert.False(result.Succeeded);
            Assert.Equal(42, result.Error.ErrorCode);
            var keys = await GetConfigurationKeyList.QueryAsync(new GetConfigurationKeyList.Request(id), "$top=1");
            Assert.False(Assert.Single(keys.Value).IsProtected);
            var error = await Assert.ThrowsAsync<OpcenterRequestException>(() => UpdateMaterial.SendCommand(new { id, Name = "sample" }));
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, error.StatusCode);
            Assert.Equal("denied", error.ErrorCode);
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => query.ToListAsync(new CancellationToken(true)));
        }
    }

    [Fact]
    public async Task PagedProjectionRefreshesOnceAndKeepsTheQueryOnTheSameHost()
    {
        var handler = new SequenceHandler(
            Json("{\"access_token\":\"first\"}"), new HttpResponseMessage(HttpStatusCode.Unauthorized),
            Json("{\"access_token\":\"second\"}"),
            Json("{\"value\":[{\"NId\":\"A\"}],\"@odata.nextLink\":\"?page=2\"}"),
            Json("{\"value\":[{\"NId\":\"B\"}]}"),
            Json("{\"value\":[],\"@odata.nextLink\":\"https://other.invalid/next\"}"));
        using (var client = new HttpClient(handler))
        {
            OpcenterSdk.Configure("op.example.com", "Line 1", client, "mock", "mock");
            var query = Material.Queryable().OrderBy(m => m.Id);
            var rows = await query.ToListAsync(m => new { m.NId });
            Assert.Equal("A", rows[0].NId);
            Assert.Equal("B", rows[1].NId);
            Assert.Equal("Bearer second", handler.Authorization);
            Assert.Equal("?page=2", handler.Uri.Query);
            await Assert.ThrowsAsync<JsonException>(() => query.ToListAsync());
            Assert.Equal(6, handler.Count);
        }
    }

    [Fact]
    public async Task ExpandedFacetsAndCommandEventsSurviveBufferedJsonReads()
    {
        const string type = "Siemens.OpcenterEX.FN.MasterData.MaterialLabeling_MS.MSModel.DataModel.MaterialLabeling";
        var handler = new SequenceHandler(
            Json("{\"value\":[{\"Facets\":[{\"EntityType\":\"" + type + "\",\"SampleLabelTemplate\":\"sample\"}]}]}"),
            Json("{\"Succeeded\":true}"));
        using (var client = new HttpClient(handler))
        {
            OpcenterSdk.Configure("op.example.com", httpClient: client);
            var item = Assert.Single(await Material.Queryable().Includes(m => m.Facets).ToListAsync());
            var facet = Assert.IsType<Librarys.MaterialLabeling_MS.Facets.MaterialLabeling>(Assert.Single(item.Facets));
            Assert.Equal("sample", facet.SampleLabelTemplate);
            ODataRequestCompletedEventArgs completed = null;
            EventHandler<ODataRequestCompletedEventArgs> capture = (_, e) => completed = e;
            OpcenterSdk.RequestCompleted += capture;
            try
            {
                Assert.True((await UpdateMaterial.SendCommand(new { Id = Guid.NewGuid(), Name = "sample" })).Succeeded);
                Assert.DoesNotContain("sample", new ODataLogRedactor("Name").RedactBody(completed.Request.RequestBody));
                Assert.Contains("sample", completed.Request.RequestBody);
                Assert.Contains("Succeeded", completed.ResponseBody);
            }
            finally
            {
                OpcenterSdk.RequestCompleted -= capture;
            }
        }
    }

    [Fact]
    public async Task EmptyHttpErrorsPreserveStatusForAuthenticationAndQueries()
    {
        using (var client = new HttpClient(new SequenceHandler(
            new HttpResponseMessage(HttpStatusCode.Forbidden), new HttpResponseMessage(HttpStatusCode.NotFound))))
        {
            OpcenterSdk.Configure("op.example.com", httpClient: client, username: "mock", password: "mock");
            var auth = await Assert.ThrowsAsync<HttpRequestException>(() => Material.Queryable().ToListAsync());
#if LEGACY
            Assert.Equal(HttpStatusCode.Forbidden, auth.Data["StatusCode"]);
#else
            Assert.Equal(HttpStatusCode.Forbidden, auth.StatusCode);
#endif
            OpcenterSdk.Configure("op.example.com", httpClient: client);
            var error = await Assert.ThrowsAsync<OpcenterRequestException>(() => Material.Queryable().ToListAsync());
            Assert.Equal(HttpStatusCode.NotFound, error.StatusCode);
        }
    }

    [Fact]
    public async Task EmptySuccessfulResponsesCannotBeMistakenForValidResults()
    {
        var handler = new SequenceHandler(new HttpResponseMessage(), new HttpResponseMessage(), new HttpResponseMessage());
        using (var client = new HttpClient(handler))
        {
            OpcenterSdk.Configure("op.example.com", httpClient: client, username: "mock", password: "mock");
            await Assert.ThrowsAnyAsync<JsonException>(() => Material.Queryable().ToListAsync());
            OpcenterSdk.Configure("op.example.com", httpClient: client);
            await Assert.ThrowsAnyAsync<JsonException>(() => Material.Queryable().ToListAsync());
            await Assert.ThrowsAnyAsync<JsonException>(() => UpdateMaterial.SendCommand(new { Id = Guid.NewGuid() }));
            Assert.Equal(3, handler.Count);
        }
    }

    private const string Schema = @"<edmx:Edmx Version='4.0' xmlns:edmx='http://docs.oasis-open.org/odata/ns/edmx'>
  <edmx:DataServices>
    <Schema Namespace='Example' Alias='E' xmlns='http://docs.oasis-open.org/odata/ns/edm'>
      <EntityType Name='Root' Abstract='true'>
        <Key><PropertyRef Name='Id'/></Key>
        <Property Name='Id' Type='Edm.Guid' Nullable='false'/>
      </EntityType>
      <EntityType Name='Part' BaseType='E.Root'>
        <Property Name='Code' Type='Edm.String' MaxLength='40'/>
        <Property Name='Weight' Type='Edm.Decimal' Precision='12' Scale='3'/>
        <Property Name='Detail' Type='E.Detail'/>
        <NavigationProperty Name='Children' Type='Collection(E.Part)'/>
      </EntityType>
      <EnumType Name='State'><Member Name='Ready' Value='2'/></EnumType>
      <ComplexType Name='Detail'><Property Name='Status' Type='E.State'/></ComplexType>
      <Function Name='Find'><Parameter Name='Code' Type='Edm.String'/><ReturnType Type='Collection(E.Part)'/></Function>
      <Action Name='Approve'><Parameter Name='Id' Type='Edm.Guid'/></Action>
      <EntityContainer Name='App'><EntitySet Name='Parts' EntityType='E.Part'/></EntityContainer>
    </Schema>
  </edmx:DataServices>
</edmx:Edmx>";

    [Fact]
    public async Task MetadataPreservesAliasesInheritedKeysAndTypedDeclarationsAfterTokenRefresh()
    {
        var handler = new SequenceHandler(Json("{\"access_token\":\"first\"}"),
            new HttpResponseMessage(HttpStatusCode.Unauthorized), Json("{\"access_token\":\"second\"}"), Json(Schema));
        using (var client = new HttpClient(handler))
        {
            OpcenterSdk.Configure("op.invalid", "Line 1", client, "mock", "mock");
            var metadata = await OpcenterSdk.GetMetadataAsync("PartsApp");
            Assert.Equal(4, handler.Count);
            Assert.Equal("Bearer second", handler.Authorization);
            Assert.Equal("/sit-svc/Line%201/Application/PartsApp/odata/$metadata", handler.Uri.AbsolutePath);
            var part = metadata.GetEntity("Parts");
            Assert.NotNull(part);
            Assert.Null(metadata.GetEntity("Part"));
            Assert.Equal("Example.Root", part.BaseType);
            Assert.Equal("Id", Assert.Single(part.Keys));
            Assert.False(part.Properties.Single(p => p.Name == "Id").Nullable);
            Assert.Equal(40, part.Properties.Single(p => p.Name == "Code").MaxLength);
            var weight = part.Properties.Single(p => p.Name == "Weight");
            Assert.Equal(12, weight.Precision);
            Assert.Equal(3, weight.Scale);
            Assert.Equal("Collection(Example.Part)", Assert.Single(part.NavigationProperties).Type);
            Assert.Equal("Example.Detail", Assert.Single(metadata.ComplexTypes).Name);
            Assert.Equal(2L, Assert.Single(metadata.EnumTypes).Members["Ready"]);
            Assert.Equal("Collection(Example.Part)", Assert.Single(metadata.Functions).ReturnType);
            Assert.Equal("Id", Assert.Single(Assert.Single(metadata.Actions).Parameters).Name);
        }
    }

    [Fact]
    public async Task ProbeChecksOnlyOnePageAndNeverDisclosesRowsOrCredentials()
    {
        var handler = new SequenceHandler(Json("{\"access_token\":\"token-secret\"}"), Json(Schema),
            Json("{\"value\":[{\"Code\":\"private-row\"}],\"@odata.nextLink\":\"next\"}"), Json(Schema));
        using (var client = new HttpClient(handler))
        {
            OpcenterSdk.Configure("op.invalid", null, client, "tester", "secret");
            var result = await OpcenterSdk.CheckConnectionAsync("PartsApp", "Parts");
            Assert.True(result.Succeeded);
            Assert.True(result.Authentication.Succeeded);
            Assert.Equal(1, result.Metadata.EntityCount);
            Assert.Equal(1, result.Query.ReturnedCount);
            Assert.DoesNotContain("secret", JsonSerializer.Serialize(result));
            Assert.DoesNotContain("private-row", JsonSerializer.Serialize(result));
            Assert.Equal("/sit-svc/Application/PartsApp/odata/Parts?$top=1", handler.Uri.PathAndQuery);
            Assert.Equal(3, handler.Count);
            var unknown = await OpcenterSdk.CheckConnectionAsync("PartsApp", "Absent");
            Assert.False(unknown.Succeeded);
            Assert.Equal(OpcenterErrorCategory.NotFound, unknown.Failure.Category);
            Assert.Equal(4, handler.Count);
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.GetMetadataAsync("../PartsApp"));
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.CheckConnectionAsync("PartsApp", "Parts?x"));
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                OpcenterSdk.CheckConnectionAsync("PartsApp", cancellationToken: new CancellationToken(true)));
            Assert.Equal(4, handler.Count);
        }
    }

    [Theory]
    [InlineData("<html>login</html>")]
    [InlineData("<!DOCTYPE doc [<!ENTITY x 'private'>]><doc>&x;</doc>")]
    [InlineData("<Edmx/>")]
    [InlineData("<broken")]
    public async Task SuccessfulHttpStatusWithInvalidMetadataCannotPassProbe(string xml)
    {
        using (var client = new HttpClient(new SequenceHandler(Json(xml))))
        {
            OpcenterSdk.Configure("op.invalid", httpClient: client);
            var result = await OpcenterSdk.CheckConnectionAsync("PartsApp");
            Assert.False(result.Succeeded);
            Assert.False(result.Metadata.Succeeded);
            Assert.Null(result.Query);
            Assert.Equal(OpcenterErrorCategory.InvalidResponse, result.Failure.Category);
        }
    }

    [Fact]
    public async Task ProbeDistinguishesOAuthRejectionFromEntityPermissionAndInvalidRows()
    {
        var handler = new SequenceHandler(new HttpResponseMessage(HttpStatusCode.BadRequest), Json(Schema),
            new HttpResponseMessage(HttpStatusCode.Forbidden), Json(Schema), Json("{}"));
        using (var client = new HttpClient(handler))
        {
            OpcenterSdk.Configure("op.invalid", null, client, "tester", "mock");
            var auth = await OpcenterSdk.CheckConnectionAsync("PartsApp");
            Assert.Equal(OpcenterErrorCategory.Authentication, auth.Failure.Category);
            Assert.False(auth.Authentication.Succeeded);
            Assert.Null(auth.Metadata);
            OpcenterSdk.Configure("op.invalid", httpClient: client);
            var query = await OpcenterSdk.CheckConnectionAsync("PartsApp", "Parts");
            Assert.Equal(OpcenterErrorCategory.Forbidden, query.Failure.Category);
            Assert.Equal(403, query.Failure.HttpStatusCode);
            Assert.False(query.Query.Succeeded);
            Assert.Equal(OpcenterErrorCategory.InvalidResponse,
                (await OpcenterSdk.CheckConnectionAsync("PartsApp", "Parts")).Failure.Category);
            Assert.False(OpcenterFailure.FromException(new TimeoutException()).Retryable);
            Assert.True(OpcenterFailure.FromException(new TimeoutException(), readOnly: true).Retryable);
        }
    }

    private const string DiscoveryEdm = @"<edmx:Edmx Version='4.0' xmlns:edmx='http://docs.oasis-open.org/odata/ns/edmx'>
  <edmx:DataServices>
    <Schema Namespace='Demo' Alias='D' xmlns='http://docs.oasis-open.org/odata/ns/edm'>
      <EntityType Name='Item'>
        <Key><PropertyRef Name='Id'/></Key>
        <Property Name='Id' Type='Edm.Guid' Nullable='false'/>
        <Property Name='Code' Type='Edm.String' MaxLength='40'/>
        <NavigationProperty Name='Parts' Type='Collection(D.Item)'/>
      </EntityType>
      <ComplexType Name='Line'><Property Name='Key' Type='Edm.String' MaxLength='6' Nullable='false'/></ComplexType>
      <ComplexType Name='Input'>
        <Property Name='Lines' Type='Collection(D.Line)'/>
        <Property Name='Active' Type='Edm.Boolean' Nullable='false'/>
        <Property Name='Count' Type='Edm.Int32'/>
        <Property Name='Note' Type='Edm.String'/>
        <Property Name='ActiveFlag0' Type='Edm.Boolean'/>
      </ComplexType>
      <ComplexType Name='Filter'><Property Name='Text' Type='Edm.String' Nullable='false'/></ComplexType>
      <Function Name='Find'><Parameter Name='function' Type='D.Filter'/><ReturnType Type='Collection(D.Item)'/></Function>
      <Action Name='Internal'><Parameter Name='command' Type='D.Input'/></Action>
      <EntityContainer Name='App'>
        <EntitySet Name='Items' EntityType='D.Item'/>
        <ActionImport Name='PostItems' Action='D.Internal'/>
        <FunctionImport Name='FindItems' Function='D.Find'/>
      </EntityContainer>
    </Schema>
  </edmx:DataServices>
</edmx:Edmx>";

    private const string DiscoveryApi = @"{
        'openapi':'3.0.3','info':{'title':'example','version':'1'},
        'components':{'schemas':{'Line':{'type':'object','properties':{'Key':{'type':'string','maxLength':6}},
            'required':['Key']}}},
        'paths':{'/Shop/odata/PostItems':{'post':{
            'summary':'sample',
            'requestBody':{'content':{'application/json':{'schema':{
                'properties':{'command':{'type':'object','properties':{
                    'Active':{'type':'boolean'},'Count':{'type':'integer'},'Note':{'type':'string'},
                    'Lines':{'type':'array','items':{'$ref':'#/components/schemas/Line'}}
                }}},'required':['Active','Lines']
            }}}},
            'responses':{'200':{'content':{'application/json':{'schema':{
                'properties':{'Succeeded':{'type':'boolean'}}
            }}}}}
        }}}
    }";

    private sealed class DiscoveryServer : HttpMessageHandler
    {
        internal string Edm = DiscoveryEdm;
        internal string Api = DiscoveryApi.Replace('\'', '"');
        internal string Solution;
        internal string CommandResponse = "{\"Succeeded\":true,\"Id\":42}";
        internal int Reads, Writes;
        internal HttpStatusCode Status = HttpStatusCode.OK;
        internal HttpStatusCode ApiStatus = HttpStatusCode.OK;
        internal string Body, Last, Query;
        internal bool Timeout;
        internal bool Pause;
        internal TaskCompletionSource<bool> Resume = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Last = request.RequestUri.AbsolutePath;
            if (request.Method == HttpMethod.Post)
            {
                Interlocked.Increment(ref Writes);
                Body = await request.Content.ReadAsStringAsync();
                if (Timeout) throw new TaskCanceledException();
                var result = Json(CommandResponse);
                result.StatusCode = Status;
                return result;
            }

            Interlocked.Increment(ref Reads);
            if (Pause) await Resume.Task;
            if (Last.Contains("/Broken/")) return new HttpResponseMessage(HttpStatusCode.Forbidden);
            if (Last.EndsWith("/$metadata")) return Json(Edm);
            if (Last.EndsWith("/$openapi"))
            {
                if (ApiStatus != HttpStatusCode.OK) return new HttpResponseMessage(ApiStatus);
                return Json(Last.EndsWith("/Application/$openapi") && Solution != null ? Solution : Api);
            }
            var query = request.RequestUri.Query;
            if (query.Contains("skiptoken")) return Json("{\"value\":[{\"Code\":\"B\"}]}");
            Query = Uri.UnescapeDataString(query);
            return Json("{\"@odata.count\":2,\"@odata.nextLink\":\"?$skiptoken=two\",\"value\":[{\"Code\":\"A\",\"Optional\":null,\"Parts\":[],\"Info\":{\"N\":1}}]}");
        }
    }

    [Fact]
    public async Task DiscoveryAllLoadsTheSummaryOnceAndReportsPartialFailuresWithoutDiscardingGoodApps()
    {
        var server = new DiscoveryServer();
        server.Solution = server.Api.Replace("\"paths\":{", "\"paths\":{\"/Broken/odata/Run\":{\"post\":{}},");
        using (var http = new HttpClient(server))
        {
            OpcenterSdk.Configure("demo.invalid", "Plant 1", http);
            var report = await OpcenterSdk.InitializeAsync();
            Assert.Equal(3, server.Reads);
            Assert.Equal(2, report.Apps.Count);
            Assert.Equal("Broken", Assert.Single(report.Issues).App);
            Assert.NotNull(report.GetCommand("Broken", "Run").Issue);
            Assert.Null(report.GetCommand("Shop", "PostItems").Issue);
            server.Solution = server.Api;
            await OpcenterSdk.RefreshAsync();
            Assert.Single(OpcenterSdk.Catalog.Apps);
            Assert.Equal(5, server.Reads);
            await OpcenterSdk.DiscoverAllAsync();
            Assert.Equal(5, server.Reads);
            server.ApiStatus = HttpStatusCode.ServiceUnavailable;
            var failed = await OpcenterSdk.RefreshAsync();
            Assert.Null(Assert.Single(failed.Issues).App);
            Assert.Empty(failed.Apps);
            Assert.Single(OpcenterSdk.Catalog.Apps);
            OpcenterSdk.Configure("demo.invalid", "Plant 2", http);
            Assert.Empty(OpcenterSdk.Catalog.Apps);
        }
    }

    [Fact]
    public async Task DynamicCallsKeepIdentityAndReadOnlyAppsSeparateFromTheSolutionInventory()
    {
        var handler = new DiscoveryServer { ApiStatus = HttpStatusCode.NotFound };
        using (var http = new HttpClient(handler))
        {
            OpcenterSdk.Configure("demo.invalid", httpClient: http);
            var record = await OpcenterSdk.Queryable("Shop", "Items").FirstOrDefaultAsync();
            Assert.Equal("A", record.Get<string>("Code"));
            Assert.Equal(3, handler.Reads);
            Assert.Equal("Shop", Assert.Single(OpcenterSdk.Catalog.Apps).Key);
            Assert.Equal(ContractStatus.Unverifiable,
                (await OpcenterSdk.CheckContractAsync("Shop", "PostItems", "known")).Status);
            OpcenterSdk.Configure("demo.invalid", httpClient: http, username: "second", password: "mock");
            Assert.Empty(OpcenterSdk.Catalog.Apps);
            Assert.Equal(5, handler.Reads);
            Assert.Equal(0, handler.Writes);
        }
    }

    [Fact]
    public async Task DiscoveryScopesIsolateAppsRefreshAndClearWithoutBackgroundRequests()
    {
        var handler = new DiscoveryServer();
        using (var http = new HttpClient(handler))
        {
            OpcenterSdk.Configure(o => { o.ServerAddress = "demo.invalid"; o.HttpClient = http; });
            Assert.Empty(OpcenterSdk.Catalog.Apps);
            Assert.Equal(0, handler.Reads);
            var all = await OpcenterSdk.InitializeAsync();
            Assert.Empty(all.Issues);
            Assert.Single(all.Apps);
            Assert.Equal(2, handler.Reads);
            Assert.Equal("Demo.Internal", all.GetCommand("Shop", "PostItems").Operations.Single().Name);
            Assert.Equal("FindItems", Assert.Single(all.ReadingFunctions).Name);
            Assert.Null(all.Commands.Single().Issue);
            Assert.Equal(3, all.CompareWithBuiltIn().Count());
            await OpcenterSdk.RefreshAsync();
            Assert.Equal(4, handler.Reads);
            OpcenterSdk.Configure(o =>
            {
                o.ServerAddress = "demo.invalid";
                o.HttpClient = http;
                o.LoadMode = AppLoadMode.Specified;
                o.Apps = new[] { "Shop", "Shop", "Broken" };
            });
            Assert.Empty(OpcenterSdk.Catalog.Apps);
            var specified = await OpcenterSdk.InitializeAsync();
            Assert.Equal(2, specified.Apps.Count);
            Assert.Equal(2, specified.Issues.Count);
            Assert.All(specified.Issues, issue => Assert.Equal(OpcenterErrorCategory.Forbidden, issue.Failure.Category));
            Assert.Single(OpcenterSdk.Catalog.Apps);
            Assert.Equal(8, handler.Reads);
            var refresh = await OpcenterSdk.RefreshAsync();
            Assert.Equal(2, refresh.Apps.Count);
            Assert.Equal(12, handler.Reads);
            await OpcenterSdk.LoadAppAsync("Shop");
            OpcenterSdk.ClearCache("Shop");
            Assert.Empty(OpcenterSdk.Catalog.Apps);
            Assert.Equal(12, handler.Reads);
            OpcenterSdk.Configure(o =>
            {
                o.ServerAddress = "demo.invalid";
                o.HttpClient = http;
                o.LoadMode = AppLoadMode.OnDemand;
            });
            await OpcenterSdk.InitializeAsync();
            await OpcenterSdk.RefreshAsync();
            Assert.Equal(12, handler.Reads);
            handler.Pause = true;
            var requests = Enumerable.Range(0, 6).Select(i => OpcenterSdk.LoadAppAsync("Shop")).ToArray();
            handler.Resume.SetResult(true);
            await Task.WhenAll(requests);
            Assert.Equal(14, handler.Reads);
            await OpcenterSdk.RefreshAsync();
            Assert.Equal(16, handler.Reads);
            OpcenterSdk.ClearCache();
            Assert.Empty(OpcenterSdk.Catalog.Apps);
            Assert.Equal(16, handler.Reads);
            OpcenterSdk.Configure(o =>
            {
                o.ServerAddress = "demo.invalid";
                o.HttpClient = http;
                o.CacheDuration = TimeSpan.Zero;
            });
            await OpcenterSdk.LoadAppAsync("Shop");
            await OpcenterSdk.LoadAppAsync("Shop");
            Assert.Equal(20, handler.Reads);
        }
    }

    [Fact]
    public async Task DiscoveryVersionsFollowOnlyReferencedTypesAndNeverValidateWithStaleDocuments()
    {
        var server = new DiscoveryServer();
        using (var client = new HttpClient(server))
        {
            OpcenterSdk.Configure("demo.invalid", httpClient: client);
            var first = await OpcenterSdk.DiscoverAsync("Shop");
            var expected = first.GetCommand("Shop", "PostItems").ContractVersion;
            server.Edm = server.Edm.Replace("MaxLength='40'", "MaxLength='20'");
            server.Api = server.Api.Replace("sample", "updated").Replace("\"Active\",\"Lines\"", "\"Lines\",\"Active\"")
                .Replace("\"type\":\"string\",\"maxLength\":6", "\"maxLength\":6,\"type\":\"string\"");
            var check = await OpcenterSdk.CheckContractAsync("Shop", "PostItems", expected);
            Assert.Equal(ContractStatus.Unchanged, check.Status);
            var second = OpcenterSdk.Catalog;
            Assert.NotEqual(first.CatalogVersion, second.CatalogVersion);
            Assert.DoesNotContain(first.Compare(second), d => d.Kind == ContractKind.Command);
            server.Edm = server.Edm.Replace("MaxLength='6'", "MaxLength='7'");
            Assert.Equal(ContractStatus.Changed, (await OpcenterSdk.CheckContractAsync("Shop", "PostItems", expected)).Status);
            Assert.Contains(second.Compare(OpcenterSdk.Catalog), d => d.Path == "Demo.Line.Key");
            var current = OpcenterSdk.Catalog.GetCommand("Shop", "PostItems").ContractVersion;
            server.Api = server.Api.Replace("\"maxLength\":6", "\"maxLength\":5");
            Assert.Equal(ContractStatus.Changed, (await OpcenterSdk.CheckContractAsync("Shop", "PostItems", current)).Status);
            Assert.Equal(ContractStatus.Missing, (await OpcenterSdk.CheckContractAsync("Shop", "Deleted", current)).Status);
            server.ApiStatus = HttpStatusCode.ServiceUnavailable;
            var cached = OpcenterSdk.Catalog.CatalogVersion;
            Assert.Equal(ContractStatus.Unverifiable, (await OpcenterSdk.CheckContractAsync("Shop", "PostItems", current)).Status);
            Assert.Equal(cached, OpcenterSdk.Catalog.CatalogVersion);
            await Assert.ThrowsAsync<InvalidDataException>(() => OpcenterSdk.CallCommandAsync(
                "Shop", "PostItems", new { Active = true, Lines = new object[0] }));
            Assert.Equal(0, server.Writes);
        }
    }

    [Fact]
    public async Task DynamicQueryValidatesFieldsProjectsAndFollowsSameCollectionPages()
    {
        var server = new DiscoveryServer();
        using (var client = new HttpClient(server))
        {
            OpcenterSdk.Configure("demo.invalid", httpClient: client);
            var rows = await OpcenterSdk.Queryable("Shop", "Items").Where("Code", "O'Brien")
                .Includes("Parts").Select(item => new { Code = item.Get<string>("Code") }).Take(2).ToListAsync();
            Assert.Equal(new[] { "A", "B" }, rows.Select(r => r.Code));
            Assert.Contains("$filter=Code eq 'O''Brien'", server.Query);
            Assert.Contains("$expand=Parts", server.Query);
            Assert.Contains("$select=Code", server.Query);
            var row = await OpcenterSdk.Queryable("Shop", "Items").FirstOrDefaultAsync();
            Assert.True(row.Contains("Optional"));
            Assert.Null(row.Get<string>("Optional"));
            Assert.Throws<JsonException>(() => row.Get<int>("Optional"));
            Assert.False(row.TryGet<int>("Missing", out _));
            Assert.Empty(row.GetList("Parts"));
            Assert.Equal(1, row.GetObject("Info").Get<int>("N"));
            var reads = server.Reads;
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.Queryable("Shop", "Items").Select("Unknown").ToListAsync());
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.Queryable("Shop", "Items").Includes("Code").ToListAsync());
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.LoadAppAsync("../Shop"));
            Assert.Equal(reads, server.Reads);
            var page = await OpcenterSdk.CallReadingFunctionAsync("Shop", "FindItems",
                new System.Collections.Generic.Dictionary<string, object> { { "Text", "x" } });
            Assert.Equal(2L, page.Count);
            Assert.Equal("A", page.Value.Single().Get<string>("Code"));
            Assert.EndsWith("/FindItems(function=@x)", server.Last);
            Assert.Contains("@x={\"Text\":\"x\"}", server.Query);
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.CallReadingFunctionAsync("Shop", "FindItems", new { Text = "x" }, "@x=other"));
        }
    }

    [Fact]
    public async Task DynamicPredicatesPreserveGroupsEscapingAndOrderingThroughProjection()
    {
        var server = new DiscoveryServer();
        server.Edm = server.Edm.Replace("<NavigationProperty Name='Parts'",
            "<Property Name='Active' Type='Edm.Boolean'/><Property Name='Count' Type='Edm.Int32'/>" +
            "<NavigationProperty Name='Parts'");
        using (var client = new HttpClient(server))
        {
            OpcenterSdk.Configure("demo.invalid", httpClient: client);
            var keyword = "O'Brien & Co";
            var codes = new[] { "A", "B's", "A" };
            var rows = await OpcenterSdk.Queryable("Shop", "Items")
                .Where(s => (s.Get<string>("Code").Contains(keyword) || s.Get<string>("Code").StartsWith("A"))
                         && s.Get<bool?>("Active") == true)
                .WhereIF(false, s => s.Get<string>("Ignored") == "skip")
                .WhereIF(codes.Length > 0, s => codes.Contains(s.Get<string>("Code")))
                .Where(s => s.Get<int?>("Count") >= 2 && s.Get<int?>("Count") < 10)
                .OrderByDescending(s => s.Get<int?>("Count"))
                .Select(s => new { Name = s.Get<string>("Code") })
                .Take(2).ToListAsync();

            Assert.Equal(new[] { "A", "B" }, rows.Select(r => r.Name));
            Assert.Contains("$filter=(((contains(Code,'O''Brien & Co') or startswith(Code,'A')) and Active eq true))" +
                " and ((Code eq 'A' or Code eq 'B''s')) and ((Count ge 2 and Count lt 10))", server.Query);
            Assert.Contains("$orderby=Count desc", server.Query);
            Assert.Contains("$select=Code", server.Query);
            Assert.DoesNotContain("Ignored", server.Query);

            await OpcenterSdk.Queryable("Shop", "Items")
                .Where("Code", "A").Where("Code ne 'B'")
                .Where(s => s.Get<bool?>("Active") != null && !s.Get<string>("Code").EndsWith("Z"))
                .OrderByDescending(s => s.Get<Guid>("Id")).OrderBy(s => s.Get<string>("Code"))
                .FirstOrDefaultAsync();
            Assert.Contains("$filter=(Code eq 'A') and (Code ne 'B') and ((Active ne null and not (endswith(Code,'Z'))))", server.Query);
            Assert.Contains("$orderby=Code", server.Query);
            Assert.DoesNotContain("desc", server.Query);
        }
    }

    [Fact]
    public async Task DynamicPredicatesRejectUnknownFieldsAndInvalidTypesBeforeReadingRows()
    {
        var server = new DiscoveryServer();
        using (var client = new HttpClient(server))
        {
            OpcenterSdk.Configure("demo.invalid", httpClient: client);
            await OpcenterSdk.DiscoverAsync("Shop");
            var reads = server.Reads;
            var field = "Code";
            var query = OpcenterSdk.Queryable("Shop", "Items");
            Assert.Throws<NotSupportedException>(() => query.Where(s => s.Get<string>(field) == "A"));
            Assert.Throws<NotSupportedException>(() => query.OrderBy(s => s.Get<string>("Code").ToLower()));
            Assert.Throws<NotSupportedException>(() => query.Where(s => s.Get<int>("Missing") > 1 && s.Contains("Code")));
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.Queryable("Shop", "Items")
                .Where(s => s.Get<string>("Missing") == "A").Select(s => s.Get<string>("Code")).ToListAsync());
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.Queryable("Shop", "Items")
                .OrderBy(s => s.Get<string>("Missing")).FirstOrDefaultAsync());
            var error = await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.Queryable("Shop", "Items")
                .Where(s => s.Get<int>("Code") == 42).ToListAsync());
            Assert.Contains("Shop/Items/Code", error.Message);
            await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.Queryable("Shop", "Items")
                .OrderByDescending(s => s.Get<string>("Id")).ToListAsync());
            Assert.Equal(reads, server.Reads);

            var none = new string[0];
            await query.Where(s => none.Contains(s.Get<string>("Code"))).FirstOrDefaultAsync();
            Assert.Contains("$filter=false", server.Query);
        }
    }

    [Fact]
    public async Task DynamicCommandValidatesNestedValuesAndSendsTheExactInputOnlyOnce()
    {
        var server = new DiscoveryServer();
        using (var client = new HttpClient(server))
        {
            OpcenterSdk.Configure("demo.invalid", httpClient: client);
            var good = new { Active = false, Count = 0, Note = (string)null, Lines = new[] { new { Key = "a" } } };
            var bad = new object[]
            {
                new { Active = false },
                new { Lines = new object[0] },
                new { Active = "false", Lines = new object[0] },
                new { Active = false, Lines = new object[0], ActiveFlag0 = true },
                new { Active = false, Lines = new object[0], Extra = 1 },
                new { Active = false, Lines = (string)null },
                new { Active = false, Lines = new[] { new { Key = "toolong" } } },
                new { Active = false, Lines = new[] { new { Wrong = 1 } } }
            };
            foreach (var args in bad)
                await Assert.ThrowsAsync<ArgumentException>(() => OpcenterSdk.CallCommandAsync("Shop", "PostItems", args));
            Assert.Equal(0, server.Writes);
            var result = await OpcenterSdk.CallCommandAsync("Shop", "PostItems", good);
            Assert.True(result.Succeeded);
            Assert.Equal(42, result.Get<int>("Id"));
            Assert.EndsWith("/Shop/odata/PostItems", server.Last);
            Assert.Equal("{\"command\":" + JsonSerializer.Serialize(good) + "}", server.Body);
            server.Status = HttpStatusCode.Unauthorized;
            await Assert.ThrowsAsync<OpcenterRequestException>(() => OpcenterSdk.CallCommandAsync("Shop", "PostItems", good));
            Assert.Equal(2, server.Writes);
            server.Timeout = true;
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => OpcenterSdk.CallCommandAsync("Shop", "PostItems", good));
            Assert.Equal(3, server.Writes);
        }
    }

    [Fact]
    public async Task DynamicCommandDistinguishesBusinessErrorsAndInvalidResponses()
    {
        var server = new DiscoveryServer
        {
            CommandResponse = "{\"Succeeded\":false,\"Error\":{\"ErrorCode\":7},\"Extra\":\"detail\"}"
        };
        using (var http = new HttpClient(server))
        {
            OpcenterSdk.Configure("demo.invalid", httpClient: http);
            var input = new { Active = false, Lines = new object[0] };
            var result = await OpcenterSdk.CallCommandAsync("Shop", "PostItems", input);
            Assert.False(result.Succeeded);
            Assert.Equal(7, result.Error.ErrorCode);
            Assert.Equal("detail", result.Get<string>("Extra"));
            Assert.DoesNotContain("Flag0", server.Body);
            server.CommandResponse = "{}";
            await Assert.ThrowsAsync<JsonException>(() => OpcenterSdk.CallCommandAsync("Shop", "PostItems", input));
            Assert.Equal(2, server.Writes);
            server.Api = server.Api.Replace("\"Active\":{\"type\":\"boolean\"},", "");
            var invalid = await OpcenterSdk.RefreshAsync("Shop");
            Assert.Contains("Active", invalid.GetCommand("Shop", "PostItems").Issue);
            await Assert.ThrowsAsync<InvalidDataException>(() => OpcenterSdk.CallCommandAsync("Shop", "PostItems", input));
            Assert.Equal(2, server.Writes);
        }
    }

    [Fact]
    public async Task DiscoveryRejectsMissingOrAmbiguousSourcesAndSupportsOfflineInspection()
    {
        var handler = new DiscoveryServer();
        using (var xml = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(handler.Edm)))
        using (var json = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(handler.Api)))
        {
            var model = OpcenterMetadataParser.Parse("Shop", xml);
            var api = OpcenterOpenApi.Parse(json);
            var original = model.Actions.Single();
            var offline = OpcenterCatalog.Create(model, api);
            Assert.Equal("PostItems", Assert.Single(original.Imports));
            Assert.Equal(2, offline.Commands.Single().Required.Count);
        }
        using (var client = new HttpClient(handler))
        {
            OpcenterSdk.Configure("demo.invalid", httpClient: client);
            handler.Api = handler.Api.Replace("#/components/schemas/Line", "https://outside.invalid/input");
            var app = await OpcenterSdk.DiscoverAsync("Shop");
            Assert.NotNull(app.Commands.Single().Issue);
            await Assert.ThrowsAsync<InvalidDataException>(() => OpcenterSdk.CallCommandAsync("Shop", "PostItems", new { }));
            handler.Api = DiscoveryApi.Replace('\'', '"');
            handler.Edm = handler.Edm.Replace("<ActionImport", "<ActionImport Name='PostItems' Action='D.Internal'/><ActionImport");
            var check = await OpcenterSdk.CheckContractAsync("Shop", "PostItems", "v");
            Assert.Equal(ContractStatus.Unverifiable, check.Status);
            Assert.Equal(0, handler.Writes);
        }
    }

    private static HttpResponseMessage Json(string json)
        => new HttpResponseMessage { Content = new StringContent(json) };

    private sealed class SequenceHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage[] _responses;

        internal SequenceHandler(params HttpResponseMessage[] responses) => _responses = responses;

        internal int Count { get; private set; }

        internal Uri Uri { get; private set; }

        internal string Authorization { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Uri = request.RequestUri;
            Authorization = request.Headers.Authorization?.ToString();
            return Task.FromResult(_responses[Count++]);
        }
    }

    private sealed class OfflineHandler : HttpMessageHandler
    {
        private readonly JsonElement _data;
        private int _attempt;

        internal OfflineHandler(JsonElement data) => _data = data;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            var index = _attempt++;
            var path = request.RequestUri.PathAndQuery;
            if (index == 0)
            {
                Assert.Equal(HttpMethod.Post, request.Method);
                Assert.Equal("Basic", request.Headers.Authorization.Scheme);
                Assert.Equal("/sit-auth/OAuth/Token", path);
                return new HttpResponseMessage { Content = new StringContent("{\"access_token\":\"offline\"}") };
            }
            Assert.Equal("Bearer offline", request.Headers.Authorization.ToString());
            var route = new[] { "", "query", "command", "function", "command" }[index];
            Assert.Equal(_data.GetProperty(route).GetString(), path);
            Assert.Equal(route == "command" ? HttpMethod.Post : HttpMethod.Get, request.Method);
            if (route == "command")
            {
                // Reflection order varies by host and by previously accessed properties.
                using (var actual = JsonDocument.Parse(await request.Content.ReadAsStringAsync()))
                {
                    Assert.Equal("command", Assert.Single(actual.RootElement.EnumerateObject()).Name);
                    var expected = _data.GetProperty("body").GetProperty("command");
                    var command = actual.RootElement.GetProperty("command");
                    Assert.Equal(expected.EnumerateObject().OrderBy(p => p.Name).Select(p => (p.Name, p.Value.GetRawText())),
                        command.EnumerateObject().OrderBy(p => p.Name).Select(p => (p.Name, p.Value.GetRawText())));
                }
            }
            var key = new[] { "", "rows", "failure", "keys", "error" }[index];
            return new HttpResponseMessage(index == 4 ? System.Net.HttpStatusCode.Unauthorized : System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(_data.GetProperty(key).GetRawText())
            };
        }
    }

#if !LEGACY
#nullable restore warnings
    private const string OpcenterSection = "OPCenterAPI";
    private const string DatabaseSection = "DBConnectConfigs";
    private static readonly Lazy<JsonElement> TestSettings = new(LoadTestSettings);

    [IntegrationFact(OpcenterSection)]
    public async Task OData()
    {
        var api = TestSettings.Value.GetProperty(OpcenterSection);
        OpcenterSdk.Configure(RequiredString(api, "BaseURL"),
            username: RequiredString(api, "UserNId"), password: RequiredString(api, "Password"));

        var material1 = await Material.Queryable().Where(m => m.IsCurrent == true).ToListAsync();
        var material2 = Material.Queryable().Includes(s => s.Facets)
            .Where(s => s.Name != null && s.Name.Contains("HRB2000")).ToUrl(true);
        Assert.Contains("$expand=Facets", material2);
        var wo1 = await WorkOrder.Queryable().Where(m => m.Quantity!.QuantityValue > 0).ToListAsync();

        var wo2 = await WorkOrder.Queryable().Includes(s => s.WorkOrderOperations).Where(m => m.Status!.StatusNId == "Initial").Take(10).ToListAsync();

        var page = await Material.Queryable().OrderBy(m => m.Id).Select(m => m.Id).ToPageListAsync(1, 1);
        Assert.True(page.Succeeded);
        Assert.True(page.Count > 0);
        var sample = Assert.Single(page.Value!);
        Assert.NotEqual(Guid.Empty, sample.Id);

        var query = Material.Queryable().Where(m => m.Id == sample.Id);
        Assert.True(await query.AnyAsync());
        Assert.Equal(1L, await query.CountAsync());
        var projected = Assert.Single(await query.ToListAsync(m => new { m.Id, m.IsCurrent }));
        var material = await query.Includes(m => m.Properties, m => m.Facets).FirstOrDefaultAsync();

        Assert.NotNull(material);
        Assert.Equal(sample.Id, material.Id);
        Assert.Equal(material.Id, projected.Id);
        Assert.Equal(material.IsCurrent, projected.IsCurrent);
        Assert.NotNull(material.Properties);
        Assert.All(material.Properties, p => Assert.Equal(material.Id, p.Material_Id));
        Assert.NotNull(material.Facets);
        Assert.All(material.Facets, facet =>
        {
            Assert.Same(material, facet.Material);
            Assert.Equal(material.Id, facet.Material_Id);
        });
        Assert.DoesNotContain("\"Facets\"", JsonSerializer.Serialize(material));
    }

    [IntegrationFact(DatabaseSection)]
    public async Task SqlSugar()
    {
        using var db = CreateTestDatabaseClient();

        var mats = await db.Queryable<Material>().Includes(w => w.Facets).Where(w => w.Name != null && w.Name.Contains("HRB2000") && w.IsDeleted == 0).ToListAsync();
        var matgs = await db.Queryable<MaterialGroup>().Includes(w => w.Materials).Where(s => s.IsDeleted == 0).Take(1).ToListAsync();

        var wo1 = await db.Queryable<WorkOrder>().Where(m => SqlFunc.MappingColumn<decimal>("[QuantityValue.Quantity]") > 0m).ToListAsync();
        var wo2 = await db.Queryable<WorkOrder>().Includes(s => s.WorkOrderOperations).Where(m => SqlFunc.MappingColumn<string>("[StatusNId.Status]") == "Initial").Take(10).ToListAsync();

        const string flags = "SELECT NId, CAST(Flag AS bit) AS IsCurrent "
            + "FROM (VALUES ('A', NULL), ('B', 0), ('C', 1)) AS flags(NId, Flag)";
        var revisions = db.Ado.SqlQuery<Material>(flags + " ORDER BY NId");
        Assert.Equal(new bool?[] { null, false, true }, revisions.Select(m => m.IsCurrent));

        using var orders = db.Ado.GetDataTable(
            "SELECT TOP (1) w.Id, w.[QuantityValue.Quantity], w.[UoMNId.Quantity], o.Id AS OperationId "
            + "FROM dbo.WorkOrder_Siemens_S_552758459 w JOIN dbo.WorkOrderOperation__171792286 o "
            + "ON o.WorkOrder_Id = w.Id AND o.WorkOrder_IsDeleted = w.IsDeleted "
            + "WHERE w.IsDeleted = 0 AND o.IsDeleted = 0 AND w.[QuantityValue.Quantity] IS NOT NULL ORDER BY w.Id, o.Id");
        var sample = Assert.Single(orders.AsEnumerable());
        var orderId = sample.Field<Guid>("Id");
        var order = await db.Queryable<WorkOrder>().Includes(w => w.WorkOrderOperations)
            .Where(w => w.Id == orderId && w.IsDeleted == 0).SingleAsync();
        Assert.Equal(sample.Field<decimal>("QuantityValue.Quantity"), order.Quantity?.QuantityValue);
        Assert.Equal(sample.Field<string?>("UoMNId.Quantity"), order.Quantity?.UoMNId);
        Assert.Contains(order.WorkOrderOperations!, o => o.Id == sample.Field<Guid>("OperationId"));

        var property = await db.Queryable<MaterialProperty>()
            .Where(p => p.IsDeleted == 0 && p.Material_IsDeleted == 0 && p.Material_Id != null)
            .OrderBy(p => p.Id).Select(p => new { p.Id, p.Material_Id }).FirstAsync();
        Assert.NotNull(property);
        var material = await db.Queryable<Material>().Includes(m => m.Properties)
            .Where(m => m.Id == property.Material_Id && m.IsDeleted == 0).SingleAsync();
        Assert.Contains(material.Properties!, p => p.Id == property.Id);
        Assert.All(material.Properties!, p =>
        {
            Assert.Equal(material.Id, p.Material_Id);
            Assert.Equal(material.IsDeleted, p.Material_IsDeleted);
        });

        const string entityType = "Siemens.SimaticIT.UAPI.OperationalData.PICore_OP.OPModel.DataModel."
            + "WorkOrderOperationMaterialRequirementExtended";
        using var facets = db.Ado.GetDataTable(
            "SELECT TOP (1) r.Id, f.Id AS FacetId, f.Direction_WorkOrder_491702267 AS Direction "
            + "FROM dbo.WorkOrderOperation_2072960688 r JOIN dbo.WorkOrderOperation_1711901002 f "
            + "ON r.Id = f.WorkOrderOperation_1198099144 AND r.IsDeleted = f.WorkOrderOperationM_977314239 "
            + "WHERE r.IsDeleted = 0 AND f.IsDeleted = 0 AND f.EntityType = @entityType ORDER BY r.Id, f.Id", new { entityType });
        var extension = Assert.Single(facets.AsEnumerable());
        var id = extension.Field<Guid>("Id");
        var requirement = await db.Queryable<WorkOrderOperationMaterialRequirement>().Includes(r => r.Facets)
            .Where(r => r.Id == id && r.IsDeleted == 0).SingleAsync();
        var facet = requirement.Facets!.OfType<IWorkOrderOperationMaterialRequirementExtended>()
            .Single(f => f.Id == extension.Field<Guid>("FacetId"));
        Assert.Same(requirement, facet.WorkOrderOperationMaterialRequirement);
        Assert.Equal(extension.Field<string?>("Direction"), facet.Direction);
        Assert.All(requirement.Facets!, f => Assert.Equal(0L, f.IsDeleted));
    }

    [IntegrationFact(OpcenterSection)]
    public async Task UMC()
    {
        var api = TestSettings.Value.GetProperty(OpcenterSection);
        OpcenterSdk.Configure(RequiredString(api, "BaseURL"));
        using var umc = await UmcClient.ConnectAsync(RequiredString(api, "UserNId"), RequiredString(api, "Password"));
        var identity = await umc.GetIdentityAsync();
        Assert.False(string.IsNullOrWhiteSpace(identity.UserName));

        var users = await umc.GetUsersAsync();
        var user = users.First(u => u.Id > 0);
        Assert.Equal(user.Id, (await umc.GetUserAsync(user.Id)).Id);

        var groups = await umc.GetGroupsAsync();
        var group = groups.First(g => g.Id > 0);
        Assert.Equal(group.Id, (await umc.GetGroupAsync(group.Id)).Id);
    }

    void IDisposable.Dispose()
    {
        // Do not leave the live endpoint or credentials configured after a test.
        OpcenterSdk.Configure("opcenter.test");
    }

    private sealed class IntegrationFactAttribute : FactAttribute
    {
        public IntegrationFactAttribute(string section)
        {
            var settings = TestSettings.Value;
            if (settings.ValueKind == JsonValueKind.Undefined || !settings.TryGetProperty(section, out _))
            {
                Skip = $"Configure {section} in appsettings.json beside Opcenter.Sdk.sln to run this integration test.";
            }
        }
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

        var db = new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = RequiredString(connection, "ConnectionString"),
            DbType = DbType.SqlServer,
            InitKeyType = InitKeyType.Attribute,
            IsAutoCloseConnection = true,
            ConfigureExternalServices = new ConfigureExternalServices().AddOpcenterMappings()
        });
        db.Aop.OnLogExecuting = (sql, _) =>
        {
            if (!sql.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Database integration tests only run SELECT queries.");
            }
        };
        return db;
    }
#else
    void IDisposable.Dispose() => OpcenterSdk.Configure("opcenter.test");
}
#endif
}

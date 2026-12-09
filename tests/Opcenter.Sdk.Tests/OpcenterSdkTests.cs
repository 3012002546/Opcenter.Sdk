using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Opcenter.Sdk.Apps.Configuration.Commands;
using Opcenter.Sdk.Apps.Configuration.ReadingFunctions;
using Opcenter.Sdk.Librarys.ATN_MS.Entities;
using Opcenter.Sdk.Librarys.Configuration_RF.Entities;
using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Opcenter.Sdk.Librarys.UDM_RF;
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

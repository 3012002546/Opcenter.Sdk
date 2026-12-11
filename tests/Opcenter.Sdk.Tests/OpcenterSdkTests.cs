using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Opcenter.Sdk.Apps.Configuration.Commands;
using Opcenter.Sdk.Apps.Configuration.ReadingFunctions;
using Opcenter.Sdk.Librarys.ATN_MS.Entities;
using Opcenter.Sdk.Librarys.CHR_MS.Entities;
using Opcenter.Sdk.Librarys.CHR_OP.Entities;
using Opcenter.Sdk.Librarys.Configuration_RF.Entities;
using Opcenter.Sdk.Librarys.DEF_MS.Entities;
using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using Opcenter.Sdk.Librarys.PICore_OP.Entities;
using Opcenter.Sdk.Librarys.Read_Chn.Entities;
using Opcenter.Sdk.Librarys.UDM_MS.Entities;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Opcenter.Sdk.Librarys.UDM_RF;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;
using Opcenter.Sdk.SqlSugar;
using Opcenter.Sdk.Umc;
using global::SqlSugar;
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
    public async Task SqlSugarReadsWorkOrderValueObjectsFromColumnsOnTheSameTable()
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

        using var db = new SqlSugarClient(new ConnectionConfig
        {
            DbType = DbType.Sqlite,
            ConnectionString = "Data Source=:memory:",
            ConfigureExternalServices = services
        });
        db.Ado.Open();
        db.Ado.ExecuteCommand("ATTACH DATABASE ':memory:' AS dbo");
        db.Ado.ExecuteCommand(
            "CREATE TABLE dbo.WorkOrderOperation__171792286 ([StateMachineNId.Status] TEXT, [StatusNId.Status] TEXT)");
        db.Ado.ExecuteCommand("INSERT INTO dbo.WorkOrderOperation__171792286 VALUES (NULL, 'Ready')");

        var operation = await db.Queryable<WorkOrderOperation>()
            .Where("[StatusNId.Status] = @status", new { status = "Ready" })
            .Select("[StateMachineNId.Status], [StatusNId.Status]")
            .SingleAsync();

        // SQL Server provides Decimal for decimal(28,14). SQLite provides Double for NUMERIC values.
        const decimal quantity = 12345678901234.12345678901234m;
        using var result = new System.Data.DataTable();
        result.Columns.Add("StateMachineNId.Status", typeof(string));
        result.Columns.Add("StatusNId.Status", typeof(string));
        result.Columns.Add("UoMNId.Quantity", typeof(string));
        result.Columns.Add("QuantityValue.Quantity", typeof(decimal));
        result.Rows.Add("Order", "Released", "kg", quantity);

        var binder = new SqlServerDbBind { Context = sqlServer.Context };
        var order = Assert.Single(binder.DataReaderToList<WorkOrder>(typeof(WorkOrder), result.CreateDataReader()));

        Assert.NotNull(order.Status);
        Assert.Equal("Order", order.Status.StateMachineNId);
        Assert.Equal("Released", order.Status.StatusNId);
        Assert.NotNull(order.Quantity);
        Assert.Equal("kg", order.Quantity.UoMNId);
        Assert.Equal(quantity, order.Quantity.QuantityValue);
        Assert.NotNull(operation.Status);
        Assert.Null(operation.Status.StateMachineNId);
        Assert.Equal("Ready", operation.Status.StatusNId);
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

    private static SqlSugarClient CreateMappingClient(ConfigureExternalServices services)
    {
        return new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = "Server=localhost;Database=EXPR;Integrated Security=true",
            DbType = DbType.SqlServer,
            InitKeyType = InitKeyType.Attribute,
            ConfigureExternalServices = services
        });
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

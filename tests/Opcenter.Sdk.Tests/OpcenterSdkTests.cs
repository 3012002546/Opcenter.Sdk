using System.Data;
using System.Text.Json;
using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using Opcenter.Sdk.Librarys.PICore_OP.Facets;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Opcenter.Sdk.SqlSugar;
using Opcenter.Sdk.Umc;
using global::SqlSugar;
using Xunit;
using DbType = global::SqlSugar.DbType;

namespace Opcenter.Sdk.Tests;

public sealed class OpcenterSdkTests : IDisposable
{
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
}

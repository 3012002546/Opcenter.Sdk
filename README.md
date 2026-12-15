# Opcenter.Sdk

.NET 6 类库，提供 ReferenceData、MasterData 和 OperationalData 的强类型 OData 查询、Command 和 Reading Function。

**项目事实：** [实体清单](tests/Opcenter.Sdk.Tests/OP2307.EntitySets.txt)每行对应一个查询入口，依次列出实体的完整 CLR 类型名、SDK 查询属性和 OP2307 发布的 `App/EntitySet`。例如，`Apps.PICoreApp.Materials` 查询 `PICore/MAT_Material`，返回 `Opcenter.Sdk.Librarys.MAT_MS.Entities.Material`。

| 域 | 功能块实体类型 | App 查询入口 |
|---|---:|---:|
| ReferenceData | 22 | 22 |
| MasterData | 134 | 272 |
| OperationalData | 113 | 201 |

三个域共用 269 个可查询实体类型，提供 495 个 App 查询入口和 1,322 个公开 Command。Reading Function 按发布 App 和函数名去重后有 116 个；同一函数可出现在多个域的统计中。各域明细见 [ReferenceData](docs/ReferenceData.md)、[MasterData](docs/MasterData.md) 和 [OperationalData](docs/OperationalData.md)。

## 项目结构

| 要找的内容 | 源码位置 | C# 入口或命名空间 |
|---|---|---|
| 某个 App 发布的实体集合 | `Apps/<App>/<App>App.cs` | `Apps.<App>App.<集合>` |
| 某个 App 发布的命令 | `Apps/<App>/Commands/` | `Opcenter.Sdk.Apps.<App>.Commands` |
| 某个 App 发布的读取函数 | `Apps/<App>/ReadingFunctions/` | `Opcenter.Sdk.Apps.<App>.ReadingFunctions` |
| 功能块实体与导航 | `Librarys/<功能块>/Entities/` | `Opcenter.Sdk.Librarys.<功能块>.Entities` |
| App 自有契约 | `Apps/<App>/Contracts/` | `Opcenter.Sdk.Apps.<App>.Contracts` |
| 功能块与平台的参数、返回值和枚举 | `Librarys/<来源>/` | `Opcenter.Sdk.Librarys.<来源>`，存在不同契约时细分 `Reading`、`Contracts` |

实体按来源功能块定义。同一来源的实体可以从多个 App 查询，每个入口使用该 App 在 OP2307 中实际发布的 EntitySet 名称。下面两个查询都返回同一个 `Material` 类型。

```csharp
using Apps = Opcenter.Sdk.Apps;
using Opcenter.Sdk.Librarys.MAT_MS.Entities;

List<Material> materials = await Apps.MaterialApp.Materials.Queryable().ToListAsync();
List<Material> piMaterials = await Apps.PICoreApp.Materials.Queryable().ToListAsync();
```

这两行分别请求 `Material/odata/Material` 和 `PICore/odata/MAT_Material`。同一实体只需登记一次 ORM 类型。仅部分 App 发布的属性通过 `PublishedIn` 标记，强类型查询引用未发布的成员时会在发送前报错。原始 OData 字符串和字典按调用方选择的 App 契约传入。工单与工序的导航示例见[工单查询入口](docs/OperationalData.md#工单查询入口)。

命令、读取函数和 App 自有契约使用与目录对应的命名空间。例如，物料命令使用 `using Opcenter.Sdk.Apps.Material.Commands;`。直接使用 `Commands/Base` 或 `Commands/Parameters` 中的类型时，还需导入所属 App 的 `.Commands.Base` 或 `.Commands.Parameters`。

工单实体使用 `using Opcenter.Sdk.Librarys.UDM_OP.Entities;`，数量参数契约使用 `using Opcenter.Sdk.Librarys.UDM_RF.Contracts;`。升级 SDK 后，调用方需更新引用并重新编译，同时核对反射配置中的类型全名和 ORM 扫描的命名空间。查询 PICore 发布的工单使用 `Apps.PICoreApp.WorkOrders.Queryable()`。

## SQL Server 查询

`Opcenter.Sdk.SqlSugar` 为核心 SDK 的实体提供 SQL Server 读取映射，依赖同版本的 `Opcenter.Sdk` 和 `SqlSugarCore 5.1.4.167`。配置包含两个 SDK 包的 NuGet 源后，在调用项目目录执行以下命令。使用源码时，也可以直接引用 `Opcenter.Sdk.SqlSugar/Opcenter.Sdk.SqlSugar.csproj`。

```powershell
dotnet add package Opcenter.Sdk.SqlSugar --version 0.1.0-alpha.6
```

两个 SDK 项目共用 [Directory.Build.props](Directory.Build.props) 中的 `OpcenterSdkPackageVersion`。上面的命令安装已发布的版本。使用本地尚未发布的改动时，请通过项目引用验证。

创建 SqlSugar 客户端前，在连接配置的 `ConfigureExternalServices` 上调用 `AddOpcenterMappings()`。已有 SqlSugar 回调时，沿用同一个 `ConfigureExternalServices` 实例追加注册。下面使用应用配置提供的 `connectionString`，按工单编号查询未逻辑删除的工单，并加载工序导航。

```csharp
using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using Opcenter.Sdk.SqlSugar;
using SqlSugar;

using var db = new SqlSugarClient(new ConnectionConfig
{
    ConnectionString = connectionString,
    DbType = DbType.SqlServer,
    InitKeyType = InitKeyType.Attribute,
    IsAutoCloseConnection = true,
    ConfigureExternalServices = new ConfigureExternalServices().AddOpcenterMappings()
});

var workOrderNId = "WO-001";
var orders = await db.Queryable<WorkOrder>()
    .Where(order => order.NId == workOrderNId && order.IsDeleted == 0)
    .Includes(order => order.WorkOrderOperations)
    .ToListAsync();
```

需要少数列时，用 `Select(order => new { order.Id, order.NId })` 投影到匿名对象或独立 DTO。SQL Server 查询使用数据库连接和读取权限，OP 业务写入继续通过对应的 Command。已注册的实体、物理表、导航和同表值对象见[实体映射清单](docs/Entity.SqlSugar.md)。

部分数据库列允许 `NULL`，对应的 SDK 属性使用非可空类型。直接读取实体时，`Material.IsCurrent` 的空值可能表现为 `false`。需要区分未设置、否和是时，在执行查询前投影为 `bool?`。读取完整实体后再转换已经无法恢复空值。

```csharp
using Opcenter.Sdk.Librarys.MAT_MS.Entities;

var materials = await db.Queryable<Material>()
    .Where(m => m.IsDeleted == 0)
    .Select(m => new { m.NId, IsCurrent = (bool?)m.IsCurrent })
    .ToListAsync();
```

### 加载 Facets

此功能在当前源码中，已发布的 `0.1.0-alpha.6` 尚未包含。沿用上面的 SqlSugar 客户端，同一个根实体的扩展统一从 `Facets` 读取。下面用工序 ID 和物料编号定位需求，查询返回后再用 LINQ 的 `OfType<T>()` 选取 PICore 扩展。

```csharp
using System.Linq;
using Opcenter.Sdk.Librarys.PICore_OP.Facets;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;

var requirement = db.Queryable<WorkOrderOperationMaterialRequirement>()
    .Includes(s => s.Facets)
    .Where(s => s.IsDeleted == 0 && s.WorkOrderOperation_Id == operationId
        && s.MaterialNId == materialNId)
    .First();

var extended = requirement?.Facets?.OfType<IWorkOrderOperationMaterialRequirementExtended>()
    .FirstOrDefault();
var direction = extended?.Direction;
```

也可以用具体类 `WorkOrderOperationMaterialRequirementExtended` 筛选。未加载导航或没有匹配扩展时，上例的 `extended` 为 `null`。同一类型有多条记录时可用 `ToList()` 取全部。SDK 按根实体的 `Id` 和 `IsDeleted` 匹配，排除已删除的扩展。根实体的删除条件仍由调用方指定。

### 注册现场 Facet 扩展

在现场项目中继承对应的根实体 Facet 基类。以下示例为物料需求增加批号，类定义放在现场项目自己的文件中。

```csharp
using Opcenter.Sdk.Librarys.UDM_OP.Entities;

public sealed class SiteRequirementSupplement : WorkOrderOperationMaterialRequirementFacet
{
    public string? LotNo { get; set; }
}
```

应用启动时，在首次查询前注册一次。把 `entityType` 换成现场扩展表中区分大小写的完整 `EntityType`，并按现场列定义核对批号的物理列名。可先从加载的 `Facets` 查看未注册项的 `EntityType`。

```csharp
using Opcenter.Sdk.SqlSugar;

OpcenterFacets.Register<SiteRequirementSupplement>(entityType, static (facet, row) =>
{
    facet.LotNo = row.Get<string?>("LotNo_WorkOrderOpe_1462218972");
});
```

之后用 `requirement?.Facets?.OfType<SiteRequirementSupplement>().FirstOrDefault()` 读取。同一进程中的客户端共享注册，在同一根实体下重复注册同一个 `EntityType` 会报错。未注册的扩展保留为该根实体的 Facet 基类，仍能读取公共字段。回调只在读取当前行时有效，可空列使用可空类型，数量可用 `row.GetQuantity(单位列名, 数值列名)` 读取。

支持范围见 [Facet 表与标准扩展](docs/Entity.SqlSugar.md#facet-表与标准扩展)。该导航用于 SqlSugar 读取，不会自动添加到 OData 或 JSON 中。`Quantity`、`Design` 等同表值对象仍然直接读取，无需 `Includes`。

## 配置 OP 地址

应用启动时调用 `OpcenterSdk.Configure`，一次设置 OP 服务器地址和获取令牌用的账号密码。地址可以是 IP 或域名，省略协议时默认使用 HTTPS。SDK 根据可选的 `plantId` 生成 Application 路径。

```csharp
using Opcenter.Sdk;

OpcenterSdk.Configure("192.0.2.10", username: username, password: password);
```

Command POST 和 OData GET 发送前检查令牌，并随请求发送 `Authorization: Bearer`。缓存缺失或即将过期时，SDK 复用 `Configure` 的服务器地址向 `/sit-auth/OAuth/Token` 重新取令牌。有效期优先使用服务端的 `expires_in`，缺省时按 500 秒计算。收到 HTTP 401 后，下一次调用会获取新令牌。

Token 请求的表单包含 `grant_type=password`、`scope=global`、`username` 和 `password`。SDK 优先使用传入 `HttpClient` 上的 Basic 请求头，其次使用 `OPCENTER_OAUTH_CLIENT_ID` 和 `OPCENTER_OAUTH_CLIENT_SECRET`。默认使用 `Configure` 的用户名、密码，将 `用户名:密码` 的 UTF-8 字节进行 Base64 编码后放入 Basic 请求头。已配置独立 OAuth 客户端的流程见 OP2307《Development and Configuration Guide》§4.6.1。

已有统一认证处理的应用可通过 `httpClient` 传入已配置认证的客户端。

## 查询 UMC 目录

`UmcClient` 随 `Opcenter.Sdk` 提供，只读访问 UMC 目录。应用启动时调用一次 `OpcenterSdk.Configure`。UMC 使用该地址的协议、主机和端口，服务路径固定为 `/UMC/slwapi/`。省略协议时默认使用 HTTPS。使用反向代理时，将该路径发布在同一对外地址下。

`ConnectAsync` 使用调用方提供的 UMC 凭据建立 Cookie 会话。后续查询复用同一个 `UmcClient`，用完后由 `using` 释放客户端。OP 的 Bearer Token 用于 OData 和 Command。读取目录的账号应具备 `UM_VIEW` 权限，例如分配 UMC Viewer 角色。示例使用显式 HTTP 地址。现场若把会话 Cookie 标记为 `Secure`，应使用 HTTPS 地址。

```csharp
using System.Linq;
using Opcenter.Sdk;
using Opcenter.Sdk.Umc;

OpcenterSdk.Configure("http://opcenter.example:8080");
using var umc = await UmcClient.ConnectAsync(username, password, cancellationToken);
var identity = await umc.GetIdentityAsync(cancellationToken);
var users = await umc.GetUsersAsync(cancellationToken);
var groups = await umc.GetGroupsAsync(cancellationToken);

var selectedUser = users.FirstOrDefault(user => user.Name == identity.UserName);
if (selectedUser is not null)
{
    var userDetails = await umc.GetUserAsync(selectedUser.Id, cancellationToken);
}

var selectedGroup = groups.FirstOrDefault(group => group.Name == "Operators");
if (selectedGroup is not null)
{
    var groupDetails = await umc.GetGroupAsync(selectedGroup.Id, cancellationToken);
    var members = groupDetails.Members;
}
```

`username`、`password` 和 `cancellationToken` 由调用方提供。把 `Operators` 换成现场的目标组名。用户详情和组详情使用 UMC 列表返回的数字 `Id`。组列表提供组的基本信息，成员从组详情的 `Members` 读取。`Members` 为 `null` 表示响应未提供成员数据，空集合表示返回了空的成员列表。

`UmcRequestException` 保留 HTTP `StatusCode` 和服务返回的 `ResultCode`。登录失败时，`Message` 包含手册定义的原因，例如账号锁定（`2`）、账号禁用（`3`）、用户名或密码错误（`4`）、必须修改密码（`6`）、密码过期（`7`）或账号过期（`39`）。目录权限不足可检查 `336` 或 `338`。会话过期（`48`）后，重新调用 `ConnectAsync` 建立会话。

**项目事实：** 请求与响应依据 OP2307.0001 安装介质中的 UMC 2.9 SP3《UMC Service Layer API Developer Manual》“Common Response Information”“Authentication”“Users”“Groups”“UMC APIs Error Codes”。组详情路径与随附 UMC Web UI 的 `get_group` 调用一致。**当前证据限制：** SDK 的请求和 Cookie 行为通过本地 HTTP 测试确认，目标部署仍需联调。

## OData 查询

`QueryableEntity<TEntity>` 继承 `EntityBase`，查询目标也须继承 `EntityBase` 并声明所属 App。`ConfigurationKey` 通过 `Entity<ConfigurationKey>` 保留完整的实体系统字段，仍可直接用 `ConfigurationKey.Queryable()`。所有调用共用 `OpcenterSdk.Configure` 设置的连接和 Token。

SDK 的 22 个 ReferenceData 实体均采用这个模式。`Configuration_RF` 使用 `Configuration`，`UDM_RF` 使用 `Reference`，`ProductionContext_RF` 使用 `PICore`。App 与实体名称已和相应的 OP2307 App 读取模型核对。

**项目事实：** `Opcenter.Sdk.Librarys.MAT_MS.Entities` 中的 `Material`、`MaterialGroup`、`MaterialProperty`、`MaterialTemplate`、`MaterialTemplateProperty` 默认查询 `Material` App。字段及导航关系依据 OP2307 的 *MAT_MS Reference Guide*、*Material App Reference Guide* 的 `Entities` 和 `OP2307_Code_19of21` 的 `DataModel/ReadingModel`。属性类型枚举依据 *UDM_RF Reference Guide* 的 `SupportedTypes`。

```csharp
using Opcenter.Sdk.Librarys.Configuration_RF.Entities;

var byString = ConfigurationKey.GetRemoteEntities("$filter=contains(NId,'UNNeededWI')");

var options = new Dictionary<string, string>
{
    ["filter"] = "contains(NId,'UNNeededWI')"
};
var byDictionary = ConfigurationKey.GetRemoteEntities(options);
var byDictionaryAsync = await ConfigurationKey.GetRemoteEntitiesAsync(options, cancellationToken);

var query = ConfigurationKey.Queryable().Where(key => key.NId.Contains("UNNeededWI"));
var byExpression = query.ToList();
var byExpressionAsync = await query.ToListAsync(cancellationToken);
var queryString = query.ToUrl();
var requestUrl = query.ToUrl(absolute: true);
```

原始字符串可以直接使用 `$filter`、`$select`、`$top` 等选项，调用方负责对选项值进行必要的 URL 编码。字典的键可省略 `$`，值由 SDK 编码。`ToUrl()` 返回已编码的查询字符串，可以直接传给 `GetRemoteEntities`。`ToUrl(absolute: true)` 使用 `OpcenterSdk.Configure` 中的地址和工厂配置，返回含 App、EntitySet 和查询参数的完整请求地址。生成地址时无需向服务器发送请求。

```csharp
var keyIds = new[] { "UNNeededWI", "TaskPromptBaseUrl" };
var page = await ConfigurationKey.Queryable()
    .Where(key => keyIds.Contains(key.NId) && !string.IsNullOrWhiteSpace(key.Val))
    .OrderBy(key => key.NId).ThenBy(key => key.Id)
    .Select(key => new { key.Id, key.NId, key.Val })
    .Includes(key => key.ConfigurationAppDomain)
    .Skip(20).Take(20)
    .IncludeCount()
    .ToPageAsync(cancellationToken);
```

- 连续 `Where` 使用 `and`，`WhereIF` 仅在条件为真时追加筛选。`Where` 支持比较、逻辑运算、导航路径、可空属性及常用字符串函数。数组和 `List<T>` 的 `Contains` 转译为 `eq/or`，空集合转译为 `false`。字符串函数和日期部件按 OData 服务的规则执行。
- `Includes` 选择要通过 `$expand` 加载的导航属性。可以多次调用或一次传入多个导航属性。
- `OrderBy` 和 `ThenBy` 及其降序方法支持按字符串长度和日期部件排序。例如 `OrderBy(x => x.Name!.Length).ThenByDescending(x => x.CreatedOn.Year)` 生成 `$orderby=length(Name),year(CreatedOn) desc`，函数支持情况取决于目标服务。
- `Select` 只选择服务端返回的字段，结果仍是原实体类型。`Select(x => x.ConcurrencyToken!.Value)` 对应 `$select=ConcurrencyToken`。投影字符串长度、日期部件或集合的 `Count` 会在发送前抛出 `NotSupportedException`。
- `Skip`、`Take` 生成服务端分页选项，筛选和排序按 OData 的求值顺序执行。
- `ToList` 与 `ToListAsync` 沿同一实体集的 `@odata.nextLink` 读取后续页。`ToPage` 与 `ToPageAsync` 返回当前页及 `Count`、`NextLink`，`FirstOrDefault` 与 `FirstOrDefaultAsync` 请求最多一条。
- 复杂集合量词 `Any/All`、枚举字面量和聚合需要核对目标 App 的元数据及服务能力。现场支持的查询可通过原始字符串或字典传入。无法转换的表达式抛出 `NotSupportedException`。

动态条件可先用 `ODataPredicateBuilder<TEntity>` 组合，再把 `ToExpression()` 返回的表达式传给 `Where`。从空构建器开始时，第一个启用的条件成为起点，后续 `And` 和 `Or` 按调用顺序组合。可以把另一个构建器生成的表达式作为子条件传入，以保留分组。

```csharp
using Opcenter.Sdk;
using Opcenter.Sdk.Librarys.Configuration_RF.Entities;

var predicate = new ODataPredicateBuilder<ConfigurationKey>()
    .Or(key => key.NId == "UNNeededWI")
    .Or(key => key.NId == "TaskPromptBaseUrl")
    .ToExpression();

var result = await ConfigurationKey.Queryable()
    .Where(predicate)
    .Where(key => !key.IsFrozen)
    .WhereIF(runtimeOnly, key => key.Category == "Runtime")
    .Includes(key => key.ConfigurationAppDomain)
    .ToListAsync(cancellationToken);
```

目标部署的 EntitySet 暴露、查询选项和读取权限以各 App 的 `$metadata` 及现场配置为准。查询选项与表达式语法可参阅 [OData 4.0 URL Conventions](https://docs.oasis-open.org/odata/odata/v4.0/os/part2-url-conventions/odata-v4.0-os-part2-url-conventions.html)。

### OP 视图模型

`EntityBase` 只定义 `Guid Id`。使用 GUID 键的视图可以直接继承 `EntityBase`，然后通过 `QueryableEntity<TView>` 查询。视图类名和 App 声明对应实际发布的 EntitySet。

```csharp
[OpcenterApp(OpcenterApps.Reference)]
public class PublishedView : EntityBase
{
}
```

```csharp
var rows = await QueryableEntity<PublishedView>.Queryable()
    .Where(view => view.Id == viewId)
    .ToListAsync();
```

视图也可以直接继承 `QueryableEntity<TView>`，通过 `TView.Queryable()` 发起查询。

## 调用 Reading Function

Reading Function 通过 GET 调用，复用实体查询的连接、Token 和 `OpcenterReadResult<T>` 响应。函数参数由 `Request` 提供，SDK 将其编码到 `@x`，`query` 单独接收 `$top`、`$filter` 等 OData 查询选项。

```csharp
using Opcenter.Sdk.Apps.Configuration.ReadingFunctions;

var page = await GetConfigurationKeyList.QueryAsync(
    new GetConfigurationKeyList.Request(domainId),
    query: "$top=20",
    cancellationToken: cancellationToken);

if (page.Succeeded)
{
    foreach (var key in page.Value)
    {
        Console.WriteLine(key.Val);
    }
}
```

也可以直接传入匿名对象。属性名按 OP 字段名匹配，忽略大小写。缺少必填参数、出现未知属性或重复属性会在发送前报错。

```csharp
var page = await GetConfigurationKeyList.QueryAsync(
    new { ConfigurationAppDomain_Id = domainId },
    query: "$top=20");
```

第二个参数也支持查询选项字典和针对返回记录的筛选表达式。字典值由 SDK 编码，表达式会转换成 OData `$filter`。无需查询选项时可以省略第二个参数，或传入 `query: null`。

```csharp
var parameters = new { ConfigurationAppDomain_Id = domainId };

var byOptions = await GetConfigurationKeyList.QueryAsync(parameters, new Dictionary<string, string>
{
    ["filter"] = "contains(NId,'UNNeededWI')",
    ["top"] = "20"
});

var byPredicate = await GetConfigurationKeyList.QueryAsync(
    parameters,
    key => key.NId!.Contains("UNNeededWI"));
```

| App | Reading Function | Request 参数 |
|---|---|---|
| `Configuration` | `GetConfigurationKeyList` | `configurationAppDomainId` |
| `Configuration` | `GetConfigurationKeyMultiValueList` | `configurationKeyId` |
| `Reference` | `GetUoMsWithDimension` | `uoMId` 可选 |
| `PICore` | `RF_GetStatusTransitionsVisible` | `sourceStatusNId`、`stateMachineNId` |

`QueryAsync` 返回当前页。`Count` 和 `NextLink` 在服务端提供时可用。目标部署的函数暴露和执行权限以对应 App 的服务层配置为准。

## 调用 Command

`AddConfigurationAppDomain` 直接继承 `AppCommandBase`，在类上用 `[OpcenterApp(OpcenterApps.Configuration)]` 声明所属 App。其余 Configuration 命令通过 `ConfigurationCommandBase` 共用该声明。Reference 命令共用 `ReferenceCommandBase`，Search 和 PICore 的命令在类上直接声明 App。共用基类使用 App 声明和具体命令类名生成 OData 端点。

同步和异步调用均可直接使用 Command 类，SDK 使用启动时配置的连接。

```csharp
using Opcenter.Sdk.Apps.Configuration.Commands;

var param = new { NId = "IntegrationSettings", Name = "Integration settings" };
var rst = AddConfigurationAppDomain.CallCommand(param);

// 异步调用时可替换为
// var rst = await AddConfigurationAppDomain.SendCommand(param);
```

也可以创建实例，绑定本次调用的参数。

```csharp
using Opcenter.Sdk.Apps.Configuration.Commands;

var param = new { NId = "IntegrationSettings", Name = "Integration settings" };
var command = new AddConfigurationAppDomain(param);

// 同步用 command.CallCommand()。
var result = await command.SendCommand();
if (result.Succeeded)
{
    Console.WriteLine(result.ConfigurationAppDomainId);
}
else
{
    Console.WriteLine(result.Error?.ErrorMessage);
}
```

`CallCommand` 和 `SendCommand` 均支持匿名对象、继承 `EntityBase` 的 OP 实体和强类型请求。匿名对象和实体的顶层属性按名称匹配，忽略大小写。实体只发送命令定义中的字段，匿名对象包含未知字段时会报错。缺少构造函数要求的顶层参数，或对应属性为 `null`，会在发送前抛出 `ArgumentException`。强类型请求通过 `InvokeAsync` 直接调用时也会检查必填值。

```csharp
using Opcenter.Sdk.Apps.Configuration.Commands;
using Opcenter.Sdk.Librarys.Configuration_RF.Entities;

var domain = new ConfigurationAppDomain { NId = "IntegrationSettings", Name = "Integration settings" };
var result = await AddConfigurationAppDomain.SendCommand(domain);
```

实例上的 `CallCommand` 和 `SendCommand` 都使用构造时绑定的请求作为默认值，也可以为当次调用传入新参数。需要取消时可以使用命名参数 `cancellationToken`。

Reference、Search 和 PICore 的 Command 也支持相同的调用方式。显式请求类型使用 `命令名.Request`，例如：

```csharp
using Opcenter.Sdk.Apps.Reference.Commands;

var result = await CreateBaseUoM.SendCommand(new CreateBaseUoM.Request("KG", dimensionId));
```

通过命令类的 `.Endpoint` 访问端点，例如 `CreateBaseUoM.Endpoint`。有专用输出的命令可用 `命令名.Response`，其余命令使用 `CommandResponse`。

## 使用强类型端点

端点可交给 `OpcenterSdk.InvokeAsync`，使用同一份应用配置。SDK 向 `{App}/odata/{Command}` 发送 POST，并将请求对象写入 JSON 的 `command` 属性。

```csharp
var result = await OpcenterSdk.InvokeAsync(
    AddConfigurationAppDomain.Endpoint,
    new AddConfigurationAppDomain.Request("IntegrationSettings"),
    cancellationToken);
```

- **项目事实：** `InvokeAsync` 保留 OP 的 `Succeeded` 和 `Error`。有专用输出的 Command 提供对应的响应类型。HTTP 非成功状态抛出 `HttpRequestException`。可选空值从请求体省略，SDK 对每次调用发出一次 POST。
- **项目事实：** `OpcenterRequest<T>` 提供 Command 的 `command` 请求包装。响应共同继承 `OpcenterResponse`。`CommandResponse` 保留执行诊断，`OpcenterReadResult<T>` 表示 OData 集合、分页和读取错误。
- **项目事实：** `Search.Response` 提供关联后续搜索结果的 `RequestId`。
- **当前证据限制：** ReferenceData 的 79 个 Command 来自 OP2307 App 公开清单。SDK 测试使用模拟 HTTP 响应，实际可用接口与调用权限以目标工厂的 `$openapi` 和现场授权为准。

自定义 App 的公开 Command 可使用 `new CommandEndpoint<TRequest, TResponse>(app, name)` 定义端点，再通过同一个 `InvokeAsync` 调用。请求和响应类型按该 App 的 `$openapi` 定义。

## 记录 OData 请求日志

在应用启动时订阅 `OpcenterSdk.RequestSending` 和 `OpcenterSdk.RequestCompleted`。事件保留原始地址和正文。下面使用本地源码提供的 `ODataLogRedactor` 脱敏，再交给调用项目已有的 `ILogger`。已发布的 `0.1.0-alpha.6` 包尚未包含此工具。

```csharp
using Microsoft.Extensions.Logging;
using Opcenter.Sdk;

var redactor = new ODataLogRedactor("UserName", "Val");

OpcenterSdk.RequestSending += (_, request) =>
{
    logger.LogInformation(
        "OData 发送 {RequestId} {Method} {Url} 请求体 {RequestBody}",
        request.RequestId, request.Method, ODataLogRedactor.RedactUrl(request.RequestUri),
        redactor.RedactBody(request.RequestBody));
};

OpcenterSdk.RequestCompleted += (_, outcome) =>
{
    var request = outcome.Request;
    logger.LogInformation(
        "OData 完成 {RequestId} {Method} {Url} 状态码 {StatusCode} 耗时 {ElapsedMs} 毫秒 异常 {ExceptionType} 请求体 {RequestBody} 响应体 {ResponseBody}",
        request.RequestId, request.Method, ODataLogRedactor.RedactUrl(request.RequestUri), (int?)outcome.StatusCode,
        outcome.Elapsed.TotalMilliseconds, outcome.Exception?.GetType().Name,
        redactor.RedactBody(request.RequestBody), redactor.RedactBody(outcome.ResponseBody));
};
```

事件覆盖实体查询、Reading Function 和 Command 的同步及异步调用。自动翻页时每页独立记录，同一次 HTTP 请求的两个事件共用 `RequestId`。GET 的参数在 URL 中，`RequestBody` 为 `null`。Command 请求体包含实际发送的 `command` 包装。

`RequestCompleted` 在反序列化和 HTTP 状态检查前触发，所以能记录 HTTP 错误响应。传输失败或取消时可通过 `Exception` 查看原异常，未获得响应时状态码和响应体为 `null`。耗时包含发送和接收响应体，排除 Token 获取、反序列化和日志回调。Token 和 UMC 请求不会触发这两个事件。

事件回调同步执行，不同请求的回调可能并发。订阅方抛出的同步异常不会影响接口结果或其他订阅方。事件不含认证头。

`RedactUrl` 只保留协议、主机、端口和路径，移除查询参数。`RedactBody` 按字段名忽略大小写，递归遮盖 JSON 对象和数组中的 `Password`、`RDnLPassword`、证书、令牌等字段。构造参数可追加现场字段。非 JSON 正文和顶层标量统一输出 `***`。脱敏仅作用于返回的日志文本，无法识别自由文本中夹带的敏感信息。现场无法确定正文内容时，建议只记录路径、状态码、耗时和请求编号。

## 运行测试

从解决方案目录运行 `dotnet test Opcenter.Sdk.sln --configuration Release`。所有 xUnit 用例集中在 [OpcenterSdkTests.cs](tests/Opcenter.Sdk.Tests/OpcenterSdkTests.cs)，涵盖 Command、Reading Function 和 OData 查询。路由测试逐项读取 [OP2307 实体清单](tests/Opcenter.Sdk.Tests/OP2307.EntitySets.txt)，用模拟 HTTP 请求核对 App 路径和返回的实体类型。

### OP 和 SQL Server 集成测试

在 `Opcenter.Sdk.sln` 同级目录创建 `appsettings.json`。按需填写 `OPCenterAPI`、`DBConnectConfigs` 中的一项或两项。以下示例使用虚构的 OP 地址和 Windows 数据库身份验证。

```json
{
  "OPCenterAPI": {
    "BaseURL": "https://opcenter.example",
    "UserNId": "DOMAIN\\test-user",
    "Password": "YOUR_PASSWORD"
  },
  "DBConnectConfigs": [
    {
      "DbType": "SqlServer",
      "ConnectionString": "Server=YOUR_SERVER;Database=YOUR_TEST_DATABASE;Integrated Security=true"
    }
  ]
}
```

- `[OpcenterFact]` 用例调用 `ConfigureTestOpcenter()`，由 SDK 自动获取 Token。测试从 Material App 读取一条物料 ID，再按 ID 查询并展开 `Properties`，核对属性归属。请使用有物料读取权限的测试账号。`BaseURL` 填写服务器地址和可选端口，现场使用 HTTP 时显式写 `http://`。SDK 会拼接认证和应用路径。
- `[SqlServerFact]` 用例通过 `CreateTestDatabaseClient()` 读取单个 SQL Server 连接并调用 `AddOpcenterMappings()`。测试只执行查询，核对工单、物料、流程定义及 Facets。空值和示例扩展等边界样本用 `SELECT` 构造，无需在库中建表或插入记录。

缺少文件时，xUnit 跳过两组集成测试。只配置一项时，另一组跳过。提供配置后，连接失败或缺少所需样本会导致对应用例失败。根目录的 `appsettings.json` 已由 Git 忽略，测试直接读取本地文件，不复制到构建输出目录。

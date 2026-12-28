# Opcenter.Sdk

Opcenter 客户端 SDK，提供 ReferenceData、MasterData 和 OperationalData 的 OData 查询、Command 和 Reading Function。.NET 核心库还支持 UMC 目录查询，可选的 SqlSugar 包提供 SQL Server 读取映射。

## 从哪里开始

**项目事实：** [核心包 0.1.0-alpha.8](https://github.com/3012002546/Opcenter.Sdk/releases/tag/v0.1.0-alpha.8) 同时支持 `net6.0` 和 `netstandard2.0`，提供 [OData 元数据、连接检测](#检查连接和读取-odata-元数据)和[异常分类](#odata-请求异常)。SqlSugar 映射包面向 `net6.0`。原生 JS 通过独立脚本生成。

| 需求 | 入口 |
| --- | --- |
| 查看现场 OData 元数据 | [列出集合与字段](#列出实体集合并查看字段)、[核对字段后查询](#先核对字段再查询数据)、[查看操作声明](#查看-reading-function-和-command-的声明)、[离线解析 EDMX](#离线解析已保存的元数据) |
| 直接调试 OP 接口 | 双击本地 `js/dist/OpcenterSdkDemo.html`，导入配置或填入 Token。认证后按需选择业务接口，确认执行 Command 可能写入现场 |
| 在浏览器页面接入 JS | 引用 `js/dist/opcenter.sdk.js` 或 `opcenter.sdk.min.js`，任选一个。编辑器类型提示使用 `opcenter.sdk.d.ts`。参见[构建与使用](docs/跨平台SDK实施计划.md#契约生成与浏览器使用) |
| 仅在 JS 中添加接口 | 调用 [`client.registerApp`](docs/跨平台SDK实施计划.md#在浏览器运行时注册)，或在调试台的“接口扩展”导入 [JSON 示例](js/demo/site.example.json)。无需重建 SDK |
| .NET 服务与 Xamarin | [配置 OP 地址](#配置-op-地址)、[连接检测与元数据](#检查连接和读取-odata-元数据)、[查询](#odata-查询)、[读取函数](#调用-reading-function)、[命令](#调用-command)、[旧语法与真机验证范围](docs/跨平台SDK实施计划.md#双目标与旧调用方) |
| 维护内置契约 | [C# 和 JS 共用的接口定义](docs/跨平台SDK实施计划.md#向-c-和-js-同时添加内置接口) |

### 生成浏览器 SDK

在 SDK 仓库根目录打开 PowerShell，执行 [Build-Js.ps1](Build-Js.ps1)。需要能构建并运行 .NET 6 的 SDK 和运行时，以及 Node.js 和 npm。执行浏览器测试还需要 Chrome。

```powershell
.\Build-Js.ps1
```

加 `-Test` 可在生成后执行类型检查与本机浏览器测试。已缓存全部 NuGet 和 npm 依赖时，可用 `.\Build-Js.ps1 -Offline -Test` 离线生成并验证。脚本使用 `npm ci` 按锁文件重建 `js/node_modules`，不执行现场集成测试。

`js/dist/` 是本地生成目录，Git 不跟踪其中的文件。输出包括普通脚本、压缩脚本、类型声明和单文件调试台。调试台已内嵌 SDK，使用时无需 Node.js。

## 安装 0.1.0-alpha.8

从 [GitHub Release v0.1.0-alpha.8](https://github.com/3012002546/Opcenter.Sdk/releases/tag/v0.1.0-alpha.8) 下载所需的 NuGet 包，放入同一目录。

|下载|适用场景|
|---|---|
|[Opcenter.Sdk.0.1.0-alpha.8.nupkg](https://github.com/3012002546/Opcenter.Sdk/releases/download/v0.1.0-alpha.8/Opcenter.Sdk.0.1.0-alpha.8.nupkg)|.NET 客户端或 [Opcenter.Mcp](https://github.com/3012002546/Opcenter.Mcp)，需要还原 `Microsoft.OData.Edm 7.23.2`|
|[Opcenter.Sdk.SqlSugar.0.1.0-alpha.8.nupkg](https://github.com/3012002546/Opcenter.Sdk/releases/download/v0.1.0-alpha.8/Opcenter.Sdk.SqlSugar.0.1.0-alpha.8.nupkg)|需要 SQL Server 映射时，与同版本核心包一起下载|

也可在 SDK 仓库根目录从源码打包。只使用核心包时可跳过第二条命令。

```powershell
dotnet pack Opcenter.Sdk.csproj -c Release -o ./artifacts
dotnet pack Opcenter.Sdk.SqlSugar/Opcenter.Sdk.SqlSugar.csproj -c Release -o ./artifacts
```

将下载目录或生成的 `artifacts` 目录添加为本地 NuGet 源，同时保留可还原依赖的源。以下安装命令在调用项目目录执行。

只使用 OData、Command、Reading Function 或 UMC 时，安装核心包。

```powershell
dotnet add package Opcenter.Sdk --version 0.1.0-alpha.8
```

使用 SQL Server 映射时，准备两个包并安装 `Opcenter.Sdk.SqlSugar`。它会引入核心包，还需保留可还原 `SqlSugarCore 5.1.4.167` 的 NuGet 源。已有项目直接引用了两个 SDK 包时，先升级核心包，再升级映射包。

```powershell
dotnet add package Opcenter.Sdk.SqlSugar --version 0.1.0-alpha.8
```

**升级注意**　`0.1.0-alpha.7` 将 121 个实体的 205 个值类型属性改为可空，影响 OData 和 SqlSugar 调用方。请按[属性清单](docs/Entity.SqlSugar.md#值类型属性的空值处理)检查条件判断、DTO 和赋值，处理空值后重新编译。例如，只查当前版本的物料时使用 `m.IsCurrent == true`。

## 实体与查询入口

**项目事实：** [测试项目](tests/Opcenter.Sdk.Tests)中的 `*.EntitySets.txt` 清单每行对应一个查询入口，依次列出实体的完整 CLR 类型名、SDK 查询属性和对应的 `App/EntitySet`。例如，`Apps.PICoreApp.Materials` 查询 `PICore/MAT_Material`，返回 `Opcenter.Sdk.Librarys.MAT_MS.Entities.Material`。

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

实体按来源功能块定义。同一来源的实体可以从多个 App 查询，每个入口使用对应 App 的 EntitySet 发布名。下面两个查询都返回同一个 `Material` 类型。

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

`Opcenter.Sdk.SqlSugar` 为核心 SDK 的实体提供 SQL Server 读取映射。使用源码时，可以直接引用 `Opcenter.Sdk.SqlSugar/Opcenter.Sdk.SqlSugar.csproj`。两个 SDK 项目共用 [Directory.Build.props](Directory.Build.props) 中的 `OpcenterSdkPackageVersion`。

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

`Material.IsCurrent` 在完整实体和投影中都能保留 `null`、`false`、`true` 三种取值。查未设置的记录用 `m.IsCurrent == null`。OData 使用相同的实体类型，未选择的字段也可能为 `null`。

```csharp
using Opcenter.Sdk.Librarys.MAT_MS.Entities;

var materials = await db.Queryable<Material>()
    .Where(m => m.IsDeleted == 0)
    .Select(m => new { m.NId, m.IsCurrent })
    .ToListAsync();
```

### 加载 Facets

沿用上面的 SqlSugar 客户端，同一个根实体的扩展统一从 `Facets` 读取。下面用工序 ID 和物料编号定位需求，查询返回后再用 LINQ 的 `OfType<T>()` 选取 PICore 扩展。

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

SQL Server 支持范围见 [Facet 表与标准扩展](docs/Entity.SqlSugar.md#facet-表与标准扩展)。`OpcenterFacets.Register` 只配置数据库行读取。OData 可通过 [展开 Facets](#odata-展开-facets) 读取已发布的导航。普通 JSON 序列化和 Command 请求仍忽略实体的 `Facets`。`Quantity`、`Design` 等同表值对象直接读取，无需 `Includes`。

## 配置 OP 地址

应用启动时调用 `OpcenterSdk.Configure`，一次设置 OP 服务器地址和获取令牌用的账号密码。地址可以是 IP 或域名，省略协议时默认使用 HTTPS。SDK 根据可选的 `plantId` 生成 Application 路径。

```csharp
using Opcenter.Sdk;

OpcenterSdk.Configure("192.0.2.10", username: username, password: password);
```

Command POST 和 OData GET 发送前检查令牌，并随请求发送 `Authorization: Bearer`。缓存缺失或即将过期时，SDK 复用 `Configure` 的服务器地址向 `/sit-auth/OAuth/Token` 重新取令牌。有效期优先使用服务端的 `expires_in`，缺省时按 500 秒计算。使用 SDK 管理的令牌收到 HTTP 401 时，实体查询和 Reading Function 的 GET 会重新取令牌并重试当前页一次。Command 只使旧令牌失效，不自动重发。由调用方自行管理认证时，SDK 不重试。

Token 请求的表单包含 `grant_type=password`、`scope=global`、`username` 和 `password`。SDK 优先使用传入 `HttpClient` 上的 Basic 请求头，其次使用 `OPCENTER_OAUTH_CLIENT_ID` 和 `OPCENTER_OAUTH_CLIENT_SECRET`。默认使用 `Configure` 的用户名、密码，将 `用户名:密码` 的 UTF-8 字节进行 Base64 编码后放入 Basic 请求头。独立 OAuth 客户端的配置流程请参阅部署版本对应的《Development and Configuration Guide》。

已有统一认证处理的应用可通过 `httpClient` 传入已配置认证的客户端。

## 检查连接和读取 OData 元数据

**项目事实：** 从 `0.1.0-alpha.8` 起，`OpcenterSdk` 和 `OpcenterODataClient` 都提供 `GetMetadataAsync` 和 `CheckConnectionAsync`。在线示例先按[配置 OP 地址](#配置-op-地址)完成一次初始化。只想查看模型时，直接调用 `GetMetadataAsync` 即可。

### 列出实体集合并查看字段

例如，项目要从 `PICore` 查询物料，先确认集合的发布名和可用字段。下面的 .NET 6 示例只请求一次 `PICore/odata/$metadata`，后续遍历和查找都在内存中完成，不读取物料记录。

```csharp
using System;
using System.Linq;
using Opcenter.Sdk;

const string app = "PICore";
const string entitySet = "MAT_Material";
var model = await OpcenterSdk.GetMetadataAsync(app);

foreach (var set in model.EntitySets.OrderBy(s => s.Name))
    Console.WriteLine($"{set.Name} -> {set.EntityType.Name}");

var entity = model.GetEntity(entitySet);
if (entity == null)
{
    Console.WriteLine($"{app} 的元数据中没有 {entitySet}，请核对上面列出的集合名。");
    return;
}

Console.WriteLine($"类型 {entity.Name}，基类 {entity.BaseType ?? "无"}");
Console.WriteLine($"主键 {string.Join(", ", entity.Keys)}");
foreach (var p in entity.Properties)
{
    Console.WriteLine($"{p.Name} {p.Type} Nullable={p.Nullable} " +
        $"MaxLength={p.MaxLength} Precision={p.Precision} Scale={p.Scale}");
}

foreach (var nav in entity.NavigationProperties)
    Console.WriteLine($"导航 {nav.Name} -> {nav.Type}");
```

`GetEntity` 按区分大小写的 **EntitySet 发布名** 查找，找不到时返回 `null`。同一个物料类型在不同 App 下的[查询入口](#实体与查询入口)可以使用不同的发布名。接入二开 App 时，先替换 `app`，再从 `model.EntitySets` 中选择现场发布的名称，无需预先定义 C# 实体。

| App | 获取元数据 | 查找物料集合 |
|---|---|---|
| Material | `await OpcenterSdk.GetMetadataAsync("Material")` | `model.GetEntity("Material")` |
| PICore | `await OpcenterSdk.GetMetadataAsync("PICore")` | `model.GetEntity("MAT_Material")` |

`Properties` 包含继承字段，导航属性单独列在 `NavigationProperties`。长度、精度或小数位数为空时，表示未取得对应的具体约束。需要查看完整类型定义时，可遍历 `model.EntityTypes`、`model.ComplexTypes` 和 `model.EnumTypes`。

### 先核对字段再查询数据

接上例，确认当前 App 同时声明了 `Id` 和 `NId` 后，再发出一次业务查询。检查失败时列出缺失字段并停止，避免直接拼出无效的 `$select`。

```csharp
var select = new[] { "Id", "NId" };
var missing = select.Except(entity.Properties.Select(p => p.Name), StringComparer.Ordinal).ToArray();
if (missing.Length > 0)
{
    Console.WriteLine($"缺少字段 {string.Join(", ", missing)}");
    return;
}

var page = await OpcenterSdk.QueryAsync<System.Text.Json.JsonElement>(
    app, entitySet, $"$select={string.Join(",", select)}&$top=5");
if (page.Succeeded)
    Console.WriteLine($"本页读取 {page.Value.Count} 条记录");
else
    Console.WriteLine("查询失败，请核对 OP 返回的业务错误。");
```

### 查看 Reading Function 和 Command 的声明

以下代码复用第一段的 `model`，只打印 OData Function 和 Action 的名称、绑定方式、参数及返回类型，不执行操作。

```csharp
void PrintOperation(string kind, OperationMetadata op)
{
    var argsText = string.Join(", ", op.Parameters.Select(p => $"{p.Name} {p.Type}"));
    Console.WriteLine($"{kind} {op.Name}({argsText}) -> {op.ReturnType ?? "void"} IsBound={op.IsBound}");
}

foreach (var op in model.Functions)
    PrintOperation("Function", op);
foreach (var op in model.Actions)
    PrintOperation("Action", op);
```

**当前证据限制：** 现场的 `$metadata` 可能只声明部分操作。未列出某个名称时，仍需核对部署的服务接口。已列出的操作也要经过 OP 权限和业务校验。实际调用见[读取函数](#调用-reading-function)和[命令](#调用-command)。

### 离线解析已保存的元数据

已有现场导出的 OData V4 EDMX 文件时，可直接解析，无需配置连接。示例中的 `PICore` 用于标识文件所属 App，流由调用方关闭。

```csharp
using System;
using System.IO;
using Opcenter.Sdk;

using var stream = File.OpenRead("PICore.edmx");
var model = OpcenterMetadataParser.Parse("PICore", stream);
Console.WriteLine($"{model.App} 共声明 {model.EntitySets.Count} 个实体集合");
```

SDK 使用 `Microsoft.OData.Edm 7.23.2` 解析元数据，禁用 DTD 和外部实体。缺少实体容器、收到 HTML 登录页或 XML 格式错误时会抛出 `InvalidDataException`。

### 检查连接并试读一条记录

```csharp
using System;
using Opcenter.Sdk;

var check = await OpcenterSdk.CheckConnectionAsync("Material", "Material");
if (!check.Succeeded)
{
    Console.WriteLine($"{check.Failure?.Category} {check.Failure?.Suggestion}");
    return;
}

Console.WriteLine($"实体集合数 {check.Metadata?.EntityCount}，试读行数 {check.Query?.ReturnedCount}");
```

只调用 `CheckConnectionAsync("Material")` 时，SDK 检查令牌获取并实时读取元数据。传入第二个参数后再按集合名执行一次 `$top=1`，不跟随续页，报告只包含条数和诊断信息。空集合也能通过试读。令牌可以复用，调用方自行认证时 `Authentication` 为空。调用方取消检测时仍抛出取消异常。

检测结果不包含模型。随后调用 `GetMetadataAsync` 会再次请求元数据。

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

**项目事实：** 请求与响应依据 UMC 2.9 SP3《UMC Service Layer API Developer Manual》“Common Response Information”“Authentication”“Users”“Groups”“UMC APIs Error Codes”。组详情路径与随附 UMC Web UI 的 `get_group` 调用一致。可通过下方的 [UMC 集成测试](#运行测试)验证目标部署的登录和目录查询。

## OData 查询

`QueryableEntity<TEntity>` 继承 `EntityBase`，查询目标也须继承 `EntityBase` 并声明所属 App。`ConfigurationKey` 通过 `Entity<ConfigurationKey>` 保留完整的实体系统字段，仍可直接用 `ConfigurationKey.Queryable()`。所有调用共用 `OpcenterSdk.Configure` 设置的连接和 Token。

SDK 的 22 个 ReferenceData 实体均采用这个模式。`Configuration_RF` 使用 `Configuration`，`UDM_RF` 使用 `Reference`，`ProductionContext_RF` 使用 `PICore`。App 与实体名称已和对应 App 的读取模型核对。

**项目事实：** `Opcenter.Sdk.Librarys.MAT_MS.Entities` 中的 `Material`、`MaterialGroup`、`MaterialProperty`、`MaterialTemplate`、`MaterialTemplateProperty` 默认查询 `Material` App。字段及导航关系依据 *MAT_MS Reference Guide*、*Material App Reference Guide* 的 `Entities` 和发布模型中的 `DataModel/ReadingModel`。属性类型枚举依据 *UDM_RF Reference Guide* 的 `SupportedTypes`。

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

下面按物料编号和 ID 排序，分别查询是否有记录、记录总数、第一页和前 20 条记录的指定字段。

```csharp
using Opcenter.Sdk.Librarys.MAT_MS.Entities;

var query = Material.Queryable().Where(m => m.IsCurrent == true)
    .OrderBy(m => m.NId).ThenBy(m => m.Id);
var exists = await query.AnyAsync();
var count = await query.CountAsync();
var page = await query.ToPageListAsync(1, 20);
var keys = await query.Take(20).ToListAsync(m => new { m.Id, m.NId });
```

- `AnyAsync()` 只请求首条记录的 ID。`CountAsync()` 请求 `$count=true&$top=0`，返回考虑现有 `Skip` 和 `Take` 后的条数，服务未提供有效计数时抛出 `JsonException`。
- `ToPageListAsync(pageIndex, pageSize)` 从第 1 页开始，在已有查询范围内分页。服务端拆页时自动跟随同一实体集的续页链接，直到达到本页上限或没有后续记录。`Value` 为本页数据，`Count` 为服务返回的筛选总数（未分页，可能为空）。需要原始 `NextLink` 时使用 `ToPageAsync()`。建议使用包含唯一键的稳定排序。
- `ToListAsync(m => new MaterialDto { Id = m.Id, Name = m.Name })` 支持属性、匿名对象和 DTO 的直接字段投影。SDK 在服务端用 `$select` 选字段，随后在本地构造结果。计算表达式请在取回字段后执行。原有 `Select(...).ToListAsync()` 仍返回实体。
- `await foreach (var row in query.AsAsyncEnumerable(cancellationToken))` 按服务端页面逐批读取，提前退出可避免请求后续页。可用 `Take` 限制总条数。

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

### OData 展开 Facets

在支持 `Facets` 导航的 App 中，`Includes(m => m.Facets)` 会生成 `$expand=Facets`。

```csharp
using Opcenter.Sdk.Librarys.MAT_MS.Entities;
using Opcenter.Sdk.Librarys.PIMaterial_MS.Facets;

var query = Material.Queryable()
    .Includes(m => m.Facets)
    .Where(m => m.Name != null && m.Name.Contains("HRB2000"));

var url = query.ToUrl(true);
var materials = await query.ToListAsync();
var properties = materials.FirstOrDefault()?.Facets?
    .OfType<IProcessAdditionalProperties>().FirstOrDefault();
```

`ToUrl(true)` 只生成地址。需要一起读取物料属性时，使用 `Includes(m => m.Properties, m => m.Facets)`。未展开时 `Facets` 为 `null`，服务返回空数组时为空列表。SDK 按完整 `EntityType` 和根实体类型识别标准扩展；未知类型保留为对应的 Facet 基类，只读取公共字段。

**项目事实：** 依据现场各 App 的 `$metadata` 中的 `Facets` 导航，当前开放 26 个根实体的 80 个查询入口。物料支持 Material、PICore、PIOrder、UDM 和 WorkInstruction。各实体的 `Facets` 属性用 `PublishedIn` 列出已核对的 App。未确认的入口仍会在构造查询时提示不支持。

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

部分更新建议显式列出要提交的字段。实体中的可空字段为 `null` 时省略，显式赋值的 `false` 和 `0` 会保留。若实体的非可空值类型属性恰为默认值，且同名命令参数是可选的可空值类型，SDK 无法判断调用者是否主动赋值，会在发送前抛出 `ArgumentException`。请改用匿名对象或强类型请求明确取舍。实体同名字段无法转换时，异常包含参数路径。例如 `AutomationNodeTypeParameter.ParameterValues` 是字符串，更新命令要求字符串列表，请按命令定义显式传入列表。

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

- **项目事实：** `InvokeAsync` 保留 OP 的 `Succeeded` 和 `Error`。有专用输出的 Command 提供对应的响应类型。可选空值从请求体省略，SDK 对每次调用发出一次 POST。
- **项目事实：** `OpcenterRequest<T>` 提供 Command 的 `command` 请求包装。响应共同继承 `OpcenterResponse`。`CommandResponse` 保留执行诊断，`OpcenterReadResult<T>` 表示 OData 集合、分页和读取错误。
- **项目事实：** `Search.Response` 提供关联后续搜索结果的 `RequestId`。
- **当前证据限制：** ReferenceData 的 79 个 Command 来自各 App 的公开命令清单。集成测试不执行 Command，实际可用接口与调用权限以目标工厂的 `$openapi` 和现场授权为准。

自定义 App 的公开 Command 可使用 `new CommandEndpoint<TRequest, TResponse>(app, name)` 定义端点，再通过同一个 `InvokeAsync` 调用。请求和响应类型按该 App 的 `$openapi` 定义。

## OData 请求异常

实体查询、Reading Function 和 Command 的 HTTP 非成功响应或传输层 `HttpRequestException` 会抛出其派生类 `OpcenterRequestException`。可通过 `RequestId` 关联事件，读取 `StatusCode`、`ErrorCode`、`ErrorMessage`，传输异常保留在 `InnerException`。原始 `RequestUri` 和 `ResponseBody` 可能包含机密数据，日志应先脱敏。HTTP 成功但 Command 的 `Succeeded` 为 `false` 时仍返回业务结果。取消、获取令牌失败和 UMC 请求保留各自的异常处理。

使用 `OpcenterRequestException.Category` 读取错误分类。调用 `OpcenterFailure.FromException(ex, readOnly: true)` 可得到适合向工具返回的分类、HTTP 状态、请求标识和处理建议，不复制原始异常消息、地址或响应正文。只在只读请求中传入 `readOnly: true`。`Retryable` 仅是重试建议。SDK 对使用内置认证的 GET 收到 401 后最多刷新并重试一次，Command 不自动重发。

## 记录 OData 请求日志

在应用启动时订阅 `OpcenterSdk.RequestSending` 和 `OpcenterSdk.RequestCompleted`。事件默认保留原始地址和正文。下面使用 `ODataLogRedactor` 脱敏，再交给调用项目已有的 `ILogger`。

```csharp
using Microsoft.Extensions.Logging;
using Opcenter.Sdk;

var redactor = new ODataLogRedactor("UserName");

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

事件覆盖实体查询、Reading Function 和 Command 的同步及异步调用。自动翻页和 401 重试时每次 HTTP 请求独立记录，同一次请求的两个事件共用 `RequestId`。GET 的参数在 URL 中，`RequestBody` 为 `null`。Command 请求体包含实际发送的 `command` 包装。

应用启动时可设置 `OpcenterSdk.MaxEventBodyBytes = 0` 关闭事件正文，或设置为 `65536` 分别限制请求和响应的捕获大小。超限正文整体省略，事件中的对应字段为 `null`。默认值为 `int.MaxValue`。此限制仅控制事件，不改变发送内容、反序列化或异常中的原始错误正文。

`RequestCompleted` 在反序列化和抛出 HTTP 状态异常前触发，所以能记录 HTTP 错误响应。传输失败或取消时，`Exception` 与调用方捕获的异常一致。未获得响应时状态码和响应体为 `null`。耗时包含发送和接收响应体，排除 Token 获取、反序列化和日志回调。Token 和 UMC 请求不会触发这两个事件。

事件回调同步执行，不同请求的回调可能并发。订阅方抛出的同步异常不会影响接口结果或其他订阅方。事件不含认证头。

`RedactUrl` 只保留协议、主机、端口和路径，移除查询参数。`RedactBody` 按字段名忽略大小写，递归遮盖 JSON 对象和数组中的 `Password`、`RDnLPassword`、`Content`、`Data`、`Val`、证书、令牌等字段。构造参数可追加现场字段。非 JSON 正文和顶层标量统一输出 `***`。脱敏仅作用于返回的日志文本，无法识别自由文本中夹带的敏感信息。现场无法确定正文内容时，建议只记录路径、状态码、耗时和请求编号。

## 运行测试

快速验证新接口可仅运行内存 HTTP 用例，覆盖元数据解析、401 刷新、试读、错误分类和脱敏，无需现场凭据。

```powershell
dotnet test tests/Opcenter.Sdk.Tests/Opcenter.Sdk.Tests.csproj -c Release --filter "FullyQualifiedName~Metadata|FullyQualifiedName~Probe"
```

**项目事实：** [兼容测试项目](tests/Legacy/Legacy.csproj)只编译离线用例，使用 C# 7.3 调用 `netstandard2.0` 目标程序集。默认宿主是 .NET 6，在具备 .NET Framework 4.7.2 目标包的 Windows 上可用第二条命令同时测试两种宿主。

```powershell
dotnet test tests/Legacy/Legacy.csproj -c Release
dotnet test tests/Legacy/Legacy.csproj -c Release -p:TestNetFramework=true
```

**通用规则：** 全量回归使用不含真实配置的隔离副本。运行现场测试前应检查本地方法体，尤其是 `OData()` 中是否有写入命令。

### 发布版集成测试

发布标签 `v0.1.0-alpha.8` 中的 [OpcenterSdkTests.cs](https://github.com/3012002546/Opcenter.Sdk/blob/v0.1.0-alpha.8/tests/Opcenter.Sdk.Tests/OpcenterSdkTests.cs) 包含三个只读集成测试。运行前请确认本地测试没有加入写入命令。从解决方案目录运行 `dotnet test Opcenter.Sdk.sln --configuration Release`。单独运行时可加 `--filter "FullyQualifiedName=Opcenter.Sdk.Tests.OpcenterSdkTests.UMC"`，将末尾的 `UMC` 换成相应的方法名。

在 `Opcenter.Sdk.sln` 同级目录创建 `appsettings.json`，按需填写以下配置节。示例使用虚构的 OP 地址和 Windows 数据库身份验证。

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

| 测试方法 | 配置节 | 验证内容 |
|---|---|---|
| `OData` | `OPCenterAPI` | 自动获取 Token，查询物料与工单，核对分页、存在性、计数、可空字段投影、`$expand=Facets` 地址以及 `Properties` 和 `Facets` 的物料归属。 |
| `SqlSugar` | `DBConnectConfigs` | 使用单个 SQL Server 连接，只执行 `SELECT`。构造三种可空布尔值，读取带数量和工序的工单、带属性的物料及带 PICore 标准扩展的工序物料需求，核对导航、数量与 Facet 字段。 |
| `UMC` | `OPCenterAPI` | 使用同一地址和账号建立独立的 Cookie 会话，读取当前身份、用户及组列表，分别核对一条用户和组的详情。 |

`BaseURL` 填写服务器地址和可选端口，省略协议时默认使用 HTTPS。运行 OData 和 UMC 两项测试的账号需要物料读取权限和 UMC 目录查看权限（`UM_VIEW`）。

缺少配置文件时，xUnit 跳过全部三项。缺少某个配置节时，只跳过依赖该节的测试。配置存在但无效、连接失败、权限不足或缺少所需样本时，对应测试失败。根目录的 `appsettings.json` 已由 Git 忽略，测试直接读取本地文件，不复制到构建输出目录。

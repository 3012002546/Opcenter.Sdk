# Opcenter.Sdk

.NET 6 类库，提供 ReferenceData、MasterData 和 OperationalData 的强类型 OData 查询、Command 和 Reading Function。

| App | SDK 查询实体数 | SDK 已封装 Command 数量 |
|---|---:|---:|
| `Configuration` | 3 | 10 |
| `Reference` | 17 | 67 |
| `Search` | 0 | 1 |
| `PICore` | 2 | 1 |
| `Material` | 5 | 36 |

完整 App 覆盖和调用示例见 [MasterData 接口索引](MasterData/README.md) 和 [OperationalData 接口索引](OperationalData/README.md)。

`ReferenceData`、`MasterData` 和 `OperationalData` 都使用 `Commands/<App>`、`Entitys/<功能块>`、`ReadingFunctions/<App>`。命名空间对应目录层级，例如 `Opcenter.Sdk.ReferenceData.Entitys.Configuration_RF`。

## 配置 OP 地址

应用启动时调用 `OpcenterSdk.Configure`，一次设置 OP 服务器地址和获取令牌用的账号密码。地址可以是 IP 或域名，省略协议时默认使用 HTTPS。SDK 根据可选的 `plantId` 生成 Application 路径。

```csharp
using Opcenter.Sdk;

OpcenterSdk.Configure("192.0.2.10", username: username, password: password);
```

Command POST 和 OData GET 发送前检查令牌，并随请求发送 `Authorization: Bearer`。缓存缺失或即将过期时，SDK 复用 `Configure` 的服务器地址向 `/OAuth/Token` 重新取令牌。有效期优先使用服务端的 `expires_in`，缺省时按 10 分钟计算。收到 HTTP 401 后，下一次调用会获取新令牌。

OP 授权服务器需要 OAuth 客户端 Basic 认证时，可在部署环境提供 `OPCENTER_OAUTH_CLIENT_ID` 和 `OPCENTER_OAUTH_CLIENT_SECRET`，也可以使用传入的 `HttpClient` 提供 Basic 请求头。

已有统一认证处理的应用可通过 `httpClient` 传入已配置认证的客户端。

## OData 查询

`QueryableEntity<TEntity>` 继承 `EntityBase`，查询目标也须继承 `EntityBase` 并声明所属 App。`ConfigurationKey` 通过 `Entity<ConfigurationKey>` 保留完整的实体系统字段，仍可直接用 `ConfigurationKey.Queryable()`。所有调用共用 `OpcenterSdk.Configure` 设置的连接和 Token。

SDK 的 22 个 ReferenceData 实体均采用这个模式。`Configuration_RF` 使用 `Configuration`，`UDM_RF` 使用 `Reference`，`ProductionContext_RF` 使用 `PICore`。App 与实体名称已和相应的 OP2307 App 读取模型核对。

**项目事实：** `MasterData.Entitys.MAT_MS` 中的 `Material`、`MaterialGroup`、`MaterialProperty`、`MaterialTemplate`、`MaterialTemplateProperty` 均使用 `Material` App。字段及导航关系依据 OP2307 的 *MAT_MS Reference Guide*、*Material App Reference Guide* 的 `Entities` 和 `OP2307_Code_19of21` 的 `DataModel/ReadingModel`。属性类型枚举依据 *UDM_RF Reference Guide* 的 `SupportedTypes`。

```csharp
using Opcenter.Sdk.ReferenceData.Entitys.Configuration_RF;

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
```

原始字符串可以直接使用 `$filter`、`$select`、`$top` 等选项，调用方负责对选项值进行必要的 URL 编码。字典的键可省略 `$`，值由 SDK 编码。`ToUrl()` 返回已编码的查询字符串，可以直接传给 `GetRemoteEntities`。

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
- `Select` 只选择服务端返回的字段，结果仍是原实体类型。`Skip`、`Take` 生成服务端分页选项，筛选和排序按 OData 的求值顺序执行。
- `ToList` 与 `ToListAsync` 沿同一实体集的 `@odata.nextLink` 读取后续页。`ToPage` 与 `ToPageAsync` 返回当前页及 `Count`、`NextLink`，`FirstOrDefault` 与 `FirstOrDefaultAsync` 请求最多一条。
- 复杂集合量词 `Any/All`、枚举字面量和聚合需要核对目标 App 的元数据及服务能力。现场支持的查询可通过原始字符串或字典传入。无法转换的表达式抛出 `NotSupportedException`。

动态条件可先用 `ODataPredicateBuilder<TEntity>` 组合，再把 `ToExpression()` 返回的表达式传给 `Where`。从空构建器开始时，第一个启用的条件成为起点，后续 `And` 和 `Or` 按调用顺序组合。可以把另一个构建器生成的表达式作为子条件传入，以保留分组。

```csharp
using Opcenter.Sdk;
using Opcenter.Sdk.ReferenceData.Entitys.Configuration_RF;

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
using Opcenter.Sdk.ReferenceData.ReadingFunctions.Configuration;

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
using Opcenter.Sdk.ReferenceData.Commands.Configuration;

var param = new { NId = "IntegrationSettings", Name = "Integration settings" };
var rst = AddConfigurationAppDomain.CallCommand(param);

// 异步调用时可替换为
// var rst = await AddConfigurationAppDomain.SendCommand(param);
```

也可以创建实例，绑定本次调用的参数。

```csharp
using Opcenter.Sdk.ReferenceData.Commands.Configuration;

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

`CallCommand` 和 `SendCommand` 均支持匿名对象、继承 `EntityBase` 的 OP 实体和 `命令名.Request`。匿名对象和实体的顶层属性按名称匹配，忽略大小写。实体只发送命令定义中的字段，匿名对象包含未知字段时会报错。缺少必填参数会在发送前报错。

```csharp
using Opcenter.Sdk.ReferenceData.Commands.Configuration;
using Opcenter.Sdk.ReferenceData.Entitys.Configuration_RF;

var domain = new ConfigurationAppDomain { NId = "IntegrationSettings", Name = "Integration settings" };
var result = await AddConfigurationAppDomain.SendCommand(domain);
```

实例上的 `CallCommand` 和 `SendCommand` 都使用构造时绑定的请求作为默认值，也可以为当次调用传入新参数。需要取消时可以使用命名参数 `cancellationToken`。

Reference、Search 和 PICore 的 Command 也支持相同的调用方式。显式请求类型使用 `命令名.Request`，例如：

```csharp
using Opcenter.Sdk.ReferenceData.Commands.Reference;

var result = await CreateBaseUoM.SendCommand(new CreateBaseUoM.Request("KG", dimensionId));
```

之前使用 `ReferenceCommands`、`SearchCommands` 或 `PICoreCommands` 访问端点的调用方，改用对应命令的 `.Endpoint`。有专用输出的命令可用 `命令名.Response`，其余命令使用 `CommandResponse`。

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
- **当前证据限制：** 79 个入口来自 OP2307 App 公开清单，HTTP 契约通过模拟响应验证。实际可用接口与调用权限以目标工厂的 `$openapi` 和现场授权为准。

自定义 App 的公开 Command 可使用 `new CommandEndpoint<TRequest, TResponse>(app, name)` 定义端点，再通过同一个 `InvokeAsync` 调用。请求和响应类型按该 App 的 `$openapi` 定义。

## 运行测试

从解决方案目录运行 `dotnet test Opcenter.Sdk.sln --configuration Release`。xUnit 项目使用模拟 HTTP 响应验证 Command 调用与 OData 查询。

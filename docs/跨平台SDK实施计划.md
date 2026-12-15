# Opcenter.Sdk 跨平台实施计划

**项目事实：** 2026-12-15 确认的目标是让外部服务、Xamarin 应用和独立浏览器页面调用 OP 接口。基线为 [0.1.0-alpha.7](https://github.com/3012002546/Opcenter.Sdk/commit/49ecbb2f01dc7293c2fe340a7b2c471c5a3cff68) 和现有 OP2307 契约。保留 .NET 6 调用方式。本次只实现核心 SDK，SqlSugar 项目、目标框架、映射和依赖版本保持原样。

| 交付方向 | 使用方式 | 验收重点 |
|---|---|---|
| .NET Standard 2.0 | 现有 `Opcenter.Sdk` 同时面向 `net6.0` 和 `netstandard2.0`，外部服务及 Xamarin 共享模型和接口 | 两个目标独立编译，旧语法消费测试，Xamarin Release 下验证 AOT 和裁剪 |
| 浏览器原生 JavaScript | 普通 HTML 通过 `<script>` 引用，调用方无需安装 npm、前端框架或 OP 平台组件 | 独立浏览器加载、认证接入、查询与命令契约一致、类型提示可用 |

不改造 OP 内部 Handler 或 AngularJS 页面，不依赖 `backendService`。本次兼容的是客户端运行环境。其他 OP 服务版本需要核对目标 App 的元数据、接口定义和认证方式。

## 共用契约与行为

**项目事实：** 基线包含 269 个实体类型、495 个 App 查询入口、1,322 个 Command 和 116 个 Reading Function。根级 Facets 开放 26 个实体的 80 个查询入口。以[实体清单](../tests/Opcenter.Sdk.Tests/OP2307.EntitySets.txt)、[App 契约](../Apps)、[实体模型](../Librarys)和[标准 Facet 类型](../Models/StandardFacetTypes.cs)为依据。数量用于发现差异，逐项核对名称和路由。

**项目事实：** .NET 契约是内置接口的来源。两个客户端使用同一份[脱敏 HTTP 样本](../tests/http.fixture)比对请求和响应。纯 JS 业务扩展可[直接在浏览器注册](#在浏览器运行时注册)，不影响内置接口基线。

| 场景 | 需要一致的行为 |
|---|---|
| 路由和认证 | 服务器地址、可选 PlantId、App 和 EntitySet 正确拼接。令牌按连接和身份隔离。同一身份并发刷新时合并请求 |
| OData | 支持筛选、排序、投影、展开、分页、计数及仅生成 URL。区分字段省略、显式空值和空集合。只跟随同源、同实体集且未访问过的续页链接 |
| Facets | 按根实体和完整 EntityType 识别标准扩展，未知类型保留公共信息。未展开与空数组分别处理。嵌套路径未验证时明确提示限制 |
| Command | 按 App 和命令名定位，保留请求包装、参数大小写和必填校验。区分 HTTP 失败与 `Succeeded=false`。禁止自动重发 |
| Reading Function | 按现有 GET 契约编码 `@x`，避免参数别名冲突，分别处理函数参数和 OData 选项 |
| 异常和日志 | 保留请求编号、状态码和业务错误。记录日志时脱敏，请求内容不受影响。禁止在包、示例或测试样本中保存真实凭据 |

**通用规则：** 写入经 OP 授权的业务入口执行。超时后不能假定命令未执行。现场只读验证，不创建测试物料或执行其他写入。Command 的请求和失败路径只在内存或本机回环服务上验证。

## 第一阶段 · .NET Standard 2.0 与 Xamarin

### 1. 先建立可重复的双目标构建

- [x] 在[核心项目](../Opcenter.Sdk.csproj)设置 `net6.0;netstandard2.0`，保留现有包 ID、命名空间和 .NET 6 API。明确 SDK 编译语言版本，排除 JS、生成工具和测试目录的默认编译项。
- [x] 先取得两个目标的真实编译诊断。仅为兼容目标引入必要依赖，记录实际锁定版本、传递依赖、选型理由及对 Xamarin 应用体积和程序集加载的影响。
- [x] 集中处理空参数检查、`IsExternalInit`、可空分析特性、字符串重载、范围索引、数值检查及缓冲区差异。批量修改契约时验证参数名、属性名和构造函数未发生非预期变化。

**项目事实：** 先前的内存编译探测中，主要诊断集中在 `IsExternalInit` 和 `ArgumentNullException.ThrowIfNull`。使用 C# 7.3 语法消费现有程序集时，查询链和匿名参数可以编译，给 `UpdateMaterial.Request.Name` 的 `init` 属性赋值会触发 CS8370。SDK 自身编译成功后仍要验证调用方代码。

### 2. 适配通信、序列化和移动端

- [x] 检查[令牌提供程序](../Authentication/OpcenterTokenProvider.cs)、[HTTP 客户端](../OpcenterODataClient.cs)和 [UMC](../Umc/UmcClient.cs)。适配 HTTP Handler、带取消参数的内容读取、异常状态码和 JSON 序列化，保留外部注入 HttpClient 的使用方式及 UMC 独立 Cookie 会话。
- [x] 用旧语法消费程序实际引用 `netstandard2.0` 输出，覆盖 OData、Command 必填和可选参数、Reading Function、异步取消及错误读取。验证旧编译器可以表达完整请求，并给出可运行的调用示例。
- [ ] 在 Xamarin Release 上检查表达式投影、反射参数绑定、序列化构造函数和 Facet 类型解析。根据 AOT 和裁剪实测结果补充兼容处理，记录平台、工具链、链接设置及真机或模拟器结果。

**当前证据限制：** 目标 Xamarin.Android、Xamarin.iOS 版本和实际裁剪配置尚未确认。参考[微软兼容性表](https://learn.microsoft.com/en-us/dotnet/standard/net-standard)。缺少移动工具链时先完成双目标与消费测试，单列待真机验证项，继续实施 JS。

## 第二阶段 · 共享契约生成

- [x] 从已构建的核心程序集提取 App 路由、公开字段、JSON 名称、可空性、枚举、导航、发布范围、Command 参数与响应、Reading Function 和 Facets。生成过程离线运行，不读取现场配置。
- [x] 按 App 区分重名实体和命令，保留默认入口。将 CLR 名称、OP 网络字段名和 JS 访问名分开校验。输出顺序固定，连续生成两次内容一致。
- [x] 对照基线逐项检查缺失、重复、错误路由和字段类型变化。JS 运行时元数据和 `.d.ts` 使用同一来源。生成工具不进入核心包。

## 第三阶段 · 原生 JavaScript

**项目事实：** [原生 JS 源码](../js)提供全局 `OpcenterSdk` 和独立客户端。直接调试请打开本地 `js/dist/OpcenterSdkDemo.html`。生成方式、认证和调用示例见[契约生成与浏览器使用](#契约生成与浏览器使用)。

- [x] 使用浏览器原生 HTTP 能力，支持调用方提供令牌或异步令牌回调、取消和超时。刷新策略明确时，GET 遇到 401 最多重试一次。不得在 JS 中内置服务账号、密码或客户端密钥。
- [x] 先打通 Material 默认入口、PICore 入口及根级 Facets，再覆盖筛选、转义、排序、投影、分批读取、计数和分页。禁止通过执行字符串代码解析查询表达式。
- [x] 完成 Command 和 Reading Function 的参数处理、请求事件、响应与错误解析。验证布尔值、空值、GUID、带时区日期、Decimal 和超出安全整数范围的 Int64，防止解析后静默丢失精度。
- [x] 在真实浏览器中用独立 HTML 和模拟接口验证普通脚本、压缩脚本及类型声明。检查同源与跨域条件、过期令牌、业务失败及命令不重复发送。

**当前证据限制：** 目标浏览器版本、OP 的 [CORS 配置](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS)和 UMC Cookie 策略待核实。浏览器 UMC 仅在认证和会话条件验证后标记支持。分别报告模拟通过与现场通过的范围。

## 验收与交付记录

| 检查项 | 通过条件 | 当前状态 |
|---|---|---|
| .NET 双目标 | 核心库两个目标及解决方案 Release 构建成功，现有 .NET 6 API 和项目引用可用 | Release 通过 |
| 外部消费 | 旧语法消费程序明确加载兼容程序集，模拟查询与命令测试有断言 | C# 7.3 模拟通过 |
| Xamarin | 对实际目标平台的 Release、AOT、裁剪和网络场景记录实测结果 | 待环境验证 |
| 契约一致性 | 逐项比对入口和参数，重复生成无差异，未意外引入 SqlSugar 依赖 | 基线与双目标一致 |
| 原生 JS | 独立 HTML 直接加载，模拟请求与 .NET 的预期路由、载荷和业务结果一致 | 普通版和压缩版各 69 项通过，调试台回环测试通过 |
| 现场范围 | 单独列出可验证的 OP 只读查询、浏览器跨域、UMC 会话及未覆盖项 | 待环境验证 |

维护时在本文件更新状态、验证结果与剩余限制。源码构建、测试与正式发包分开进行。

## 2026-12-15 实施与复核

**项目事实：** 核心 SDK、测试、独立工具和浏览器源码已完成本轮验证。包版本仍为 `0.1.0-alpha.7`，未执行打包或发布。测试在仅含源码、项目文件、清单与脱敏样本的隔离目录运行，不读取或复制现场配置。

### 双目标与旧调用方

**项目事实：** [核心项目](../Opcenter.Sdk.csproj)用 C# 10 编译。初次 Release 构建的 .NET 6 通过，兼容目标报告 4,358 个错误，其中 4,357 个来自 `IsExternalInit`，另一个来自 `MemberNotNullWhen`。通过[条件编译适配](../Compatibility/NetStandard.cs)消除这些错误后，剩余 24 个错误涉及 HTTP、字符串、数值、范围索引与缓冲区等 API。最终在 Windows、.NET SDK 11.0.101、.NET 6.0.36 运行时完成以下检查。

| 验证 | 实测结果 |
|---|---|
| 隔离副本 `dotnet build Opcenter.Sdk.sln -c Release` | 核心双目标、原有 SqlSugar 与测试项目通过，0 警告、0 错误 |
| 隔离副本 `dotnet test Opcenter.Sdk.sln -c Release --no-build` | .NET 6 宿主加载 `net6.0`，6 通过，0 失败。OData、SqlSugar 和 UMC 现场用例共 3 项跳过 |
| `dotnet test tests/Legacy/Legacy.csproj -c Release` | C# 7.3，.NET 6 宿主强制选择 `netstandard2.0`，6 通过，0 失败 |
| 上一条命令加 `-p:TestNetFramework=true` | 除上述 .NET 6 宿主外，增加面向 .NET Framework 4.7.2 编译的测试宿主。本机实际运行 .NET Framework 4.8.10008，加载 `netstandard2.0`，另 6 通过，0 失败 |

**项目事实：** [兼容测试项目](../tests/Legacy/Legacy.csproj)与主测试项目共用[同一测试类](../tests/Opcenter.Sdk.Tests/OpcenterSdkTests.cs)，仅编译离线测试并断言所加载目标为 `.NETStandard,Version=v2.0`。三组均验证 OAuth、401 刷新、分页与越界续页拒绝、表达式投影、Facets、命令事件与脱敏、业务拒绝、命令不重发、Reading Function、空响应及取消。C# 7.3 无法直接赋值给 `init` 属性，可以通过匿名参数 `UpdateMaterial.SendCommand(new { id, Name = "sample" })` 传入必填与可选字段。

**项目事实：** 本次复现并修复两处跨运行时差异。

| 触发条件 | 修复与验证 |
| --- | --- |
| 旧宿主的 HTTP 响应没有 Content | 原先 401、404 在读取响应时抛空引用异常，导致刷新或错误处理失效。[统一空响应处理](../OpcenterSdk.cs)为 OData、认证和 UMC 补齐空内容，错误保留状态码，成功但缺少 JSON 的响应仍报错 |
| 业务库按 Standard 编译后，宿主加载 .NET 6 SDK | `UpdateMaterial.Request.Name` 的 `init` 设置器曾抛 `MissingMethodException`。在 [.NET 6 目标](../Compatibility/NetStandard.cs)中把 Standard 引用的 `IsExternalInit` 转发到运行时类型。固定原调用方程序集，仅替换 SDK DLL 后，同一赋值成功。回归测试还直接核对设置器要求的类型标识 |

**项目事实：** 在隔离副本中，使用两个目标各自的编译引用执行 APICompat，从 Standard 到 .NET 6 未发现公开 API 破坏性变更。另用本机回环服务与虚构账号实测默认 HTTP 处理器，.NET 6 和 .NET Framework 各完成 7 个请求，覆盖 OAuth、Material、读取函数、Command、拒绝 302 跳转及 UMC 登录与 Cookie 会话。回环验证是本次独立实验，不包含在上表的单元测试计数内。不同宿主或反射访问顺序可能改变 JSON 对象的字段顺序，命令测试按名称和值核对完整字段集合。

**项目事实：** 依据隔离还原的核心 `project.assets.json`，`net6.0` 无新增包。仅 `netstandard2.0` 引用 `System.Net.Http.Json 8.0.1` 和 `System.Text.Json 8.0.6`，用于复用现有 HTTP JSON 扩展、枚举、可空和自定义转换器。还原解析到以下依赖。

| 用途 | 解析版本 |
|---|---|
| 目标框架 | NETStandard.Library 2.0.3、Microsoft.NETCore.Platforms 1.1.0 |
| 异步接口、任务 | Microsoft.Bcl.AsyncInterfaces 8.0.0、System.Threading.Tasks.Extensions 4.5.4 |
| 编码、内存与向量 | System.Text.Encodings.Web 8.0.0、System.Memory 4.5.5、System.Buffers 4.5.1、System.Numerics.Vectors 4.4.0、System.Runtime.CompilerServices.Unsafe 6.0.0 |

**项目事实：** 首次在 .NET 6 测试宿主强制加载兼容程序集时缺少 `Microsoft.Bcl.AsyncInterfaces`。已在该宿主显式补齐依赖。兼容目标默认采用 `HttpClientHandler` 且禁止重定向，UMC 每次连接创建独立 Handler。内容读取在 HTTP 响应或事件请求体已缓冲后检查取消，网络发送和 JSON 解析继续传递取消令牌。兼容目标的 OData 与 UMC 异常提供 `StatusCode`，无 HTTP 响应的传输异常没有状态码。令牌 HTTP 异常通过 `Data["StatusCode"]` 保留状态。.NET 6 仍用 `SocketsHttpHandler` 和原生状态码。

**当前证据限制：** 已验证的是现代编译器的 C# 7.3 语言模式。未取得目标 Xamarin 工程、旧版编译器、设备或对应 Release 配置。本机存在现代 .NET 移动工作负载，不能据此确认 Xamarin 可用。新增程序集可能增加部署体积或发生绑定冲突，需在实际 Android/iOS 工程核对加载版本、安装包体积、链接器保留规则、AOT 下的 `selector.Compile()`、反射构造、JSON 与 Facet 类型解析，并复测取消、TLS 和 UMC Cookie。未测得体积增量。

### 契约生成与浏览器使用

**项目事实：** [提取器](../tools/Contracts/Program.cs)读取已构建的核心 DLL，复用参数绑定器的必填集合和标准 Facet 映射。[生成脚本](../js/build.mjs)对照 OP2307 清单逐项比对 CLR 实体、App 入口和网络路由，检查重名与基线摘要，使用相同的元数据生成运行时和类型声明。实际提取 2,751 个模型及枚举定义、269 个默认实体、495 个 App 入口、1,322 个 Command、116 个 Reading Function、32 个标准扩展类型，根级 Facets 覆盖 26 个实体的 80 个入口。修改兼容源码前的 .NET 6 输出、最终 .NET 6 输出和旧语法项目实际加载的兼容 DLL 所生成的完整契约 JSON 一致。比较兼容 DLL 时使用 .NET 8.0.21 加载其 JSON 依赖。SHA-256 为 `9de255dae737385a8a2ae855d41ab997651989f71665aa4ea1f8f0a7d3714358`。升级契约时需先检查 `js/obj/contracts.json` 的字段、构造参数、发布范围和路由差异。

**项目事实：** 从 SDK 仓库根目录执行 [Build-Js.ps1](../Build-Js.ps1)。脚本按自身路径定位项目，构建用于契约提取的 `net6.0` 核心 DLL 和提取器，按锁文件运行 `npm ci`，生成四项浏览器输出。无需配置 OP、数据库或 UMC。脚本不运行 .NET 集成测试。

```powershell
.\Build-Js.ps1
# 已有全部缓存时可改用以下命令，附带类型检查和 Chrome 回环测试
.\Build-Js.ps1 -Offline -Test
```

**项目事实：** 已在 Windows PowerShell 5.1 中从子目录调用离线测试模式，在 PowerShell 7 中以本机缓存验证无参数入口。两次生成的普通版、压缩版、类型声明和调试台逐字节一致。首次还原需备好 NuGet 和 npm 依赖，`-Offline` 不访问远程源。

**项目事实：** 在 Node 24.18.0、TypeScript 5.9.3、Terser 5.44.1 和 Playwright Core 1.56.1 下，连续生成以及在新目录按锁文件离线还原后再生成，`js/dist/` 中的普通脚本、压缩脚本和声明文件逐字节一致。该目录为本地可再生成输出，已由 [JS 忽略规则](../js/.gitignore)排除。部署时任选一个脚本，声明文件供编辑器使用。前述 HTML 示例可直接使用，页面负责提供令牌。多身份场景每个身份单独调用 `createClient`，查询创建时绑定连接。

```js
const client = OpcenterSdk.createClient({
  baseUrl: "https://op.example.com",
  plantId: "Line 1",
  getAccessToken: ({ refresh }) => getTokenFromHost(refresh),
  retryUnauthorized: true
});
const q = client.apps.PICore.sets.Materials.queryable()
  .contains("Name", "O'Brien").includes("Facets").orderBy("Id");
const url = q.toUrl(true);
const page = await q.toPageListAsync(1, 20);
const keys = await client.apps.Configuration.functions.GetConfigurationKeyList
  .queryAsync({ ConfigurationAppDomain_Id: domainId }, { top: 20 });
```

**项目事实：** [运行时](../js/runtime.js)采用原生 Fetch。固定令牌通过 `accessToken` 注入，或由异步回调提供。回调结果按客户端缓存到 401，合并并发获取。显式设置 `retryUnauthorized` 才会在 401 后重试 GET 一次。POST 始终只发一次，业务失败读取 `Succeeded` 和 `Error`，HTTP 失败捕获 `OpcenterSdk.RequestError`。请求事件只暴露请求编号、方法、无查询参数的 URL 和可用的状态码。异常载荷可能含敏感信息。请求选项支持 `signal` 和每次请求的 `timeoutMs`，默认 30 秒。高精度 Decimal 输入和输出用十进制字符串，超出安全范围的 Int64 输入用字符串或 bigint，输出保留字符串。根级扩展以 `$facet` 标识匹配的完整类型名，未知类型为 null 并保留返回字段，嵌套 Facets 查询会明确拒绝。

**项目事实：** [浏览器测试服务](../js/test/browser.mjs) 在 Chrome 158.0.8127.109 下对两个脚本各通过 69 项[浏览器检查](../js/test/checks.js)，另通过严格[类型检查](../js/test/types.ts)。同源读取、跨端口预检允许和拒绝使用真实回环 HTTP，运行时扩展覆盖注册隔离、重名与无效路径拒绝、字段类型、分页、Facets、函数参数和命令不重发。其余鉴权、命令、续页、数值、取消等通过模拟 Fetch 检查。客户端共用[脱敏请求与响应](../tests/http.fixture)。

**项目事实：** 单文件调试台 `js/dist/OpcenterSdkDemo.html` 使用真实接口。[生成器](../js/demo/build.mjs)将 OP2307 契约、SDK 和界面内联在 HTML 中，双击直接打开，初始无网络请求。已有本次构建的 `js/dist/opcenter.sdk.js` 时可从仓库根目录执行 `node js/demo/build.mjs` 单独生成 HTML。

**项目事实：** 连接设置只保留“认证”，完成后停留在当前页，不自动查询 Material 或其他业务接口。手填可信 OP 服务器根地址、可选 PlantId 和 Token（可带 Bearer 前缀），未写协议时默认 HTTPS。手填或导入现有 Token 时仅在内存中建立客户端，状态为“Token 待验证”，首次调用接口由服务端验证。遇到 401 需更换 Token 或重新导入配置认证。断开或刷新会清除连接与调用记录。

**项目事实：** 也可在连接设置中点击“导入 appsettings.json”，选择 SDK 根目录的本地配置文件。页面沿用[集成测试](../tests/Opcenter.Sdk.Tests/OpcenterSdkTests.cs)的 `OPCenterAPI.BaseURL`、`UserNId` 和 `Password`，支持可选的 `PlantId`。选择文件只在本地解析，不上传文件或使用数据库配置。导入后锁定服务器，核对地址再点击“认证”。示例沿用 [.NET 默认认证方式](../Authentication/OpcenterTokenProvider.cs)，只向该服务器的 `/sit-auth/OAuth/Token` 发送一次认证 POST，使用 UTF-8 Basic 及 password 表单。认证结束后释放账号密码，不把认证请求或响应写入页面记录。若配置节已有 `Token`、`AccessToken` 或 `access_token`，优先使用令牌，不进行密码认证。独立 OAuth 客户端场景可手动提供 Token。

**项目事实：** “通用查询”支持按 App 筛选已生成的实体集，查看可用字段和导航属性，按名称及 OData 条件筛选，选择字段、展开导航和根级 Facets、多列排序、分页与查看行详情。“预览 URL”不发送请求。新增 `whereRaw(expression)` 接收未编码的 OData 筛选表达式，按查询参数编码，表达式语义由 OP 校验。

**项目事实：** Reading Function 与 Command 均可按 App 选择接口，按参数说明填入 JSON 对象。读取函数通过 GET 调用。Command 先按契约校验，显示目标地址和脱敏请求体，点击“确认执行”会向所选真实 OP 提交一次命令，可能更改业务数据。返回修改或关闭对话框不会提交。[页面传输层](../js/demo/demo.js)限定目标、方法、路径和已确认的请求体，拒绝重定向，命令不自动重发。执行权限及业务状态由 OP 校验。请求取消或结果不明时，先核实现场执行状态。

**项目事实：** [独立文件测试](../js/test/demo.mjs)直接打开单文件 HTML，检查初始加载不依赖相邻文件或网络。在 Chrome 中离线遍历 495 个实体集、116 个读取函数、1,322 个命令的表单，核对查询路径与必填参数模板。通过虚构配置和本机回环服务验证文件导入、OAuth、Bearer、带及不带 PlantId、跨 App 查询、筛选、展开、分页、读取函数、受保护配置值遮盖、取消和 401。另检查运行时导入和注册、跳转、查询、函数、命令及断开后清除扩展。回环服务收到 13 次 GET、18 次 OPTIONS 预检、1 次 OAuth 认证 POST 和 4 次 Command POST。命令覆盖成功、业务拒绝及 401，双击确认只提交一次，取消预览不提交。

**当前证据限制：** 直接打开本地 HTML 时，现场服务可能拒绝浏览器跨域预检。可由现场管理员在可信的同源站点托管此页面。回环结果不代表现场已开通该访问方式。

**当前证据限制：** 未访问现场 OP、数据库或 UMC，未验证现场 OAuth 策略、接口发布范围及权限、CORS、Cookie、目标浏览器版本和移动端行为。浏览器 SDK 接收宿主提供的 Bearer 令牌，调试台也可通过导入配置获取令牌。本轮未向现场发出任何命令。

### 扩展 JS 实体与方法

#### 在浏览器运行时注册

**项目事实：** 使用包含 `registerApp` 的 [JS 运行时](../js/runtime.js) 后，业务页面在创建客户端后即可注册新接口。扩展可以保存在业务项目的 JS 或 JSON 文件中。新增或修改这些定义无需修改 C#、更新 OP2307 基线或重新生成 SDK。下面的 `Site` 为示例，实际名称和参数以目标 OP 已发布接口为准。

```js
const client = OpcenterSdk.createClient({ baseUrl, plantId, accessToken: token });
const item = { Id: "Guid", NId: "String", Name: "String", Qty: "Decimal" };
const input = { NId: { type: "String", required: true } };
const site = client.registerApp({
  app: "Site",
  sets: { Items: { name: "SiteItem", fields: item } },
  functions: { FindItem: { input, output: item } },
  commands: { RegisterItem: { input: { ...input, Name: "String" }, output: { Id: "Guid" } } }
});

// 注册与生成 URL 均不发送请求。
const query = site.sets.Items.queryable().where("NId", "eq", "A1");
const url = query.toUrl(true);

// 需要时再调用。Command 可能更改现场数据。
// const page = await query.orderBy("Id").toPageListAsync(1, 10);
// const rows = await site.functions.FindItem.queryAsync({ NId: "A1" }, { top: 10 });
// const result = await site.commands.RegisterItem.sendCommand({ NId: "A1", Name: "示例" });
```

**项目事实：** 注册结果也可从 `client.apps.Site` 访问。重复调用可给同名 App 追加接口。注册只作用于该客户端，换客户端需再次注册。使用全局 `OpcenterSdk.configure` 的页面可调用 `OpcenterSdk.registerApp`，其定义随全局对象保留。TypeScript 用户可使用返回值获得字段和必填输入提示，见[类型测试](../js/test/types.ts)。运行时扩展不会改写静态 `Apps` 声明。

| 定义 | 用途 |
| --- | --- |
| `app` | OP App 名称。只提交需要的 `sets`、`functions`、`commands` 分组，至少一个入口 |
| `sets.Items` | `Items` 是 JS 入口，`name` 为发布的实体集名，省略时使用入口名。示例查询路径为 `Site/odata/SiteItem` |
| `functions` 和 `commands` | 键为发布的方法名。`input` 定义输入，`output` 定义读取函数的单行或命令响应字段。空参接口可定义为 `{}`，调用时传 `{}`。Command 响应仍须包含布尔值 `Succeeded` |
| 标量字段 | 支持 `String`、`Guid`、`Boolean`、`Int16`、`Int32`、`Int64`、`Decimal`、`DateTimeOffset`、`TimeSpan`、`Base64`、`JsonElement`。Decimal 使用字符串，超出安全范围的 Int64 输入使用字符串或 bigint |
| 字段选项 | `{ type: "Guid", required: true }` 声明必填输入。用 `fields` 代替 `type` 定义嵌套对象。`many: true` 表示数组，`nav: true` 表示允许展开，例如 `Lines: { fields: { No: "Int32" }, many: true, nav: true }` |
| 根级 Facets | 若已发布，可定义 `Facets: { fields: { Qty: "Decimal" }, many: true, nav: true }` 后调用 `.includes("Facets")`。自定义根实体保留字段，未识别的具体类型标记为 `$facet: null` |

**项目事实：** App、入口、路由名和字段名使用字母或下划线开头的 ASCII 标识符，后续允许数字。禁止原型保留名、自定义 URL、重名入口或重复实体路径。注册时复制已验证的定义，单次注册中任一项无效则整组不生效。修改已有定义时创建新客户端。SDK 复用现有身份、PlantId、超时、取消和命令单次发送规则。注册只为客户端声明已发布接口，不会部署后端功能或赋予访问权限。

**项目事实：** 单文件调试台认证后打开“接口扩展”，可直接粘贴 JSON、导入[示例文件](../js/demo/site.example.json)或点击“填入示例”。修改并点击“注册接口”后，通过已注册列表进入查询、Reading Function 或 Command。页面只解析 JSON，不执行上传脚本。命令仍需单独预览和确认。页面重新认证、断开或刷新时清除运行时扩展。

#### 复用现有查询

**项目事实：** 已有接口可以直接用普通 JS 函数封装。以下方法只组合 SDK 的查询能力，放在调用方即可，升级 SDK 时无需修改生成文件。

```js
function findMaterials(client, name, page = 1) {
  return client.apps.Material.sets.Materials.queryable()
    .contains("Name", name).orderBy("NId").thenBy("Id")
    .toPageListAsync(page, 10);
}
```

#### 向 C# 和 JS 同时添加内置接口

**项目事实：** 当两个 SDK 都需要内置同一份契约时，[契约提取器](../tools/Contracts/Program.cs)扫描核心程序集公开类型。浏览器不会自动发现服务器新发布的路由，也不读取外部业务程序集或运行时创建的 `CommandEndpoint`。以下步骤针对修改内置契约。纯 JS 注册无需执行这些步骤。

| 核心项目中增加的定义 | 生成的 JS 入口 | 现有参考 |
| --- | --- | --- |
| 实体类和公开静态 `ODataEntitySet<T>` 属性 | `client.apps.Site.sets.Items`，属性名为 Items，实际路径为 Site/odata/SiteItem | [MaterialApp](../Apps/Material/MaterialApp.cs) |
| 带 `OpcenterApp` 的具体 `ReadingFunctionBase` 子类 | `client.apps.Site.functions.FindItem` | [GetConfigurationKeyList](../Apps/Configuration/ReadingFunctions/GetConfigurationKeyList.cs) |
| 带 `OpcenterApp` 的具体 `AppCommandBase` 子类 | `client.apps.Site.commands.RegisterItem` | [UpdateMaterial](../Apps/Material/Commands/UpdateMaterial.cs) |

**项目事实：** 以下 `Site` 仅为隔离构建验证用的虚构 App，未加入交付的接口清单。真实接入时应依据目标 OP 已发布的实体集、字段、方法名和请求响应定义。示例放在核心项目内，例如 `Apps/Site/SiteApp.cs`。请求构造函数的必填参数由 [RequestParameterBinder](../Models/Requests/RequestParameterBinder.cs) 识别。

```csharp
namespace Opcenter.Sdk.Apps;

/// <summary>
/// Sample entity published by Site.
/// </summary>
[OpcenterApp("Site")]
public sealed class SiteItem : Entity<SiteItem>
{
    /// <summary>
    /// Item number.
    /// </summary>
    public string? NId { get; set; }
}

/// <summary>
/// Site entity sets.
/// </summary>
public static class SiteApp
{
    /// <summary>
    /// Published SiteItem collection.
    /// </summary>
    public static ODataEntitySet<SiteItem> Items { get; } = new("Site", "SiteItem");
}

/// <summary>
/// Required input for the example endpoints.
/// </summary>
public sealed class ItemInput
{
    /// <summary>
    /// Creates input for one item.
    /// </summary>
    public ItemInput(string nId) => NId = nId;

    /// <summary>
    /// Item number.
    /// </summary>
    public string NId { get; }
}

/// <summary>
/// Retrieves matching items.
/// </summary>
[OpcenterApp("Site")]
public sealed class FindItem : ReadingFunctionBase<FindItem, ItemInput, SiteItem> { }

/// <summary>
/// Example command contract.
/// </summary>
[OpcenterApp("Site")]
public sealed class RegisterItem : AppCommandBase<RegisterItem, ItemInput, CommandResponse> { }
```

**项目事实：** [生成脚本](../js/build.mjs)在写入浏览器文件前核对实体清单和契约摘要。按上文“契约生成与浏览器使用”准备依赖，从 SDK 仓库根目录操作。

1. 在修改契约前保留原 `js/obj/contracts.json` 用于比较。修改后执行以下命令提取新契约。

   ```powershell
   dotnet build Opcenter.Sdk.csproj -c Release
   dotnet build tools/Contracts/Contracts.csproj -c Release
   dotnet tools/Contracts/bin/Release/net6.0/Contracts.dll bin/Release/net6.0/Opcenter.Sdk.dll js/obj/contracts.json
   (Get-FileHash js/obj/contracts.json -Algorithm SHA256).Hash.ToLowerInvariant()
   ```
2. 核对新增的路由、字段、必填项和返回类型。若新增实体集，在[对应版本的清单](../tests/Opcenter.Sdk.Tests/OP2307.EntitySets.txt)中补充映射。示例隔离副本新增 `Opcenter.Sdk.Apps.SiteItem | Apps.SiteApp.Items | Site/SiteItem`。仅新增方法无需添加实体行。
3. 确认契约差异符合预期后，更新相应版本的 `js/build.mjs` 摘要及 [表单测试](../js/test/demo.mjs) 中的预期数量。现场私有扩展应使用独立副本维护相应基线，保留标准 OP2307 校验。
4. 执行 `npm.cmd --prefix js run build` 和 `npm.cmd --prefix js test`。SDK 脚本、类型声明和独立 HTML 同步生成。只执行 `node js/demo/build.mjs` 不会提取新契约。

```js
const site = client.apps.Site;
const url = site.sets.Items.queryable().where("NId", "eq", "A1").toUrl(true);
// 以下为调用形式，需对应的服务已发布。命令会写入，仅展示代码。
// const rows = await site.functions.FindItem.queryAsync({ NId: "A1" });
// const result = await site.commands.RegisterItem.sendCommand({ NId: "A1" });
```

**项目事实：** 此前的 C# 内置接口示例在隔离副本中生成 496 个实体集、117 个读取函数和 1,323 个命令。原有契约逐项比对一致，严格类型检查通过，普通脚本与压缩脚本分别通过 49 项检查，调试台表单遍历通过。示例接口通过离线 Fetch 验证，未接入现场。

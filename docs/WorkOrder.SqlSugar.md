# 工单三实体的 SqlSugar 约定映射

## 当前实现

**项目事实：** 「对照表.xlsx」的 Sheet1 第 188、190、193 行分别给出了三个 UDM_OP 实体在 EXPR 库里的物理表。Sheet3 确认三张表的主键均为 `Id`，类型为非自增、非空的 `uniqueidentifier`。

| SDK 实体 | 物理表 | 主键 | 工单外键 |
| --- | --- | --- | --- |
| `WorkOrder` | `dbo.WorkOrder_Siemens_S_552758459` | `Id` | — |
| `WorkOrderOperation` | `dbo.WorkOrderOperation__171792286` | `Id` | `(WorkOrder_IsDeleted, WorkOrder_Id)` |
| `WorkOrderUserField` | `dbo.WorkOrderUserField__677382887` | `Id` | `(WorkOrder_IsDeleted, WorkOrder_Id)` |

使用 `Opcenter.Sdk.SqlSugar`，在创建 SqlSugar 客户端前注册 `new ConfigureExternalServices().AddOpcenterMappings()`。同名标量按属性名映射，SqlSugar 可通过 `Includes` 加载工序、工单自定义字段及反向工单导航。已确认的物理表配置在 `Mappings/UDM_OP/WorkOrderMappings.cs`，核心 SDK 继续负责 OData 和写入 Command。

适配包从自身程序集自动发现继承 `OpcenterEntityMappings` 的映射类。基类统一处理主键、同名标量和导航。各功能块映射类声明物理表名及字段映射。

**项目事实：** Sheet3 第 21304–21330、21513–21536、22270–22287 行确认三张业务表各自存储继承字段，包括 `CreatedOn`、`LastUpdatedOn`、`IsDeleted` 和 `OptimisticVersion`。后者使用 SQL Server 的 `rowversion`，只参与读取。只有三列需要覆盖 CLR 的可空性。 `NId`、`UserFieldType` 是可空列，`OptimisticVersion` 是非空列。三张表均无 `ConcurrencyToken` 列。

**项目事实：** Sheet4 第 3400–3401、3522–3523 行显示两个子表都用 `(WorkOrder_IsDeleted, WorkOrder_Id)` 引用工单表的 `(IsDeleted, Id)` 唯一键。四个导航按两列匹配。两个子实体的 `WorkOrder_IsDeleted` 只参与数据库读取，OData 序列化及强类型查询继续使用原公开字段。

**项目事实：** 「对照表.xlsx」的 Sheet3 确认以下值对象的属性均是实体所在表上的可空列。点是物理列名的一部分。

| 实体属性 | 值对象属性 | 物理列 |
| --- | --- | --- |
| `WorkOrder.Status`、`WorkOrderOperation.Status` | `StateMachineNId` | `StateMachineNId.Status` |
| `WorkOrder.Status`、`WorkOrderOperation.Status` | `StatusNId` | `StatusNId.Status` |
| `WorkOrder.Quantity` | `UoMNId` | `UoMNId.Quantity` |
| `WorkOrder.Quantity` | `QuantityValue` | `QuantityValue.Quantity`（`decimal(28,14)`） |

适配包固定使用 `SqlSugarCore 5.1.4.167`。`WorkOrderMappings.OwnedProperties` 登记工单相关父属性。同表子列按值对象类型集中维护在 `Mappings/ValueObjects/OwnedColumnNames.cs`，其他实体使用相同类型和物理列名时只需登记父属性。`AddOpcenterMappings()` 在 SqlSugar 构建实体元数据后补齐父子映射。查询实体时会直接填充 `Status` 和 `Quantity`，这些列只参与读取。按状态筛选可使用参数化条件。

```csharp
var operations = db.Queryable<WorkOrderOperation>()
    .Where("[StatusNId.Status] = @status", new { status = "Ready" })
    .ToList();
```

**当前证据限制：** 数据库约束为启用但未受信任。线上数据与查询权限以实际连接验证为准。

## 原评审稿

以下代码和表名为实施前的设计示例，当前注册入口、物理表及字段范围见上文。

**设计建议：** 日常维护只改 `WorkOrderMappings.cs` 中的三张对照表：实体对应哪张表、哪些属性需要改列名、哪些属性是导航。`NId`、`Name`、`Sequence` 等同名标量由 SqlSugar 自动映射。注册入口统一处理主键、可空性和复杂属性。

**当前证据限制：** 本稿假定三张目标表与实体同名，包含要持久化的同名标量列（包括继承的系统字段），主键沿用 OP 的 GUID。两个子表都用 `WorkOrderId` 存储可空的工单外键。这比上一版的最小表多映射了列；若实际表缺少某个标量列，应为该属性显式配置 `IsIgnore`。表名、列类型和可空性以目标库 DDL 为准。

## WorkOrderMappings.cs

`Mappings/UDM_OP/WorkOrderMappings.cs` 是这组实体的映射清单。左边的键使用具体 CLR 类型和属性名，右边的物理表名、列名独立于 SDK 命名。

```csharp
using System;
using System.Collections.Generic;
using Opcenter.Sdk.Librarys.UDM_OP.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings.UDM_OP;

internal static class WorkOrderMappings
{
    internal static readonly Dictionary<Type, string> Tables = new()
    {
        [typeof(WorkOrder)] = "WorkOrder",
        [typeof(WorkOrderOperation)] = "WorkOrderOperation",
        [typeof(WorkOrderUserField)] = "WorkOrderUserField"
    };

    internal static readonly Dictionary<(Type, string), string> ColumnNames = new()
    {
        [(typeof(WorkOrderOperation), nameof(WorkOrderOperation.WorkOrder_Id))] = "WorkOrderId",
        [(typeof(WorkOrderUserField), nameof(WorkOrderUserField.WorkOrder_Id))] = "WorkOrderId"
    };

    internal static readonly Dictionary<(Type, string), (NavigateType Kind, string ForeignKey)> Navigations = new()
    {
        [(typeof(WorkOrder), nameof(WorkOrder.WorkOrderOperations))] =
            (NavigateType.OneToMany, nameof(WorkOrderOperation.WorkOrder_Id)),
        [(typeof(WorkOrder), nameof(WorkOrder.UserFields))] =
            (NavigateType.OneToMany, nameof(WorkOrderUserField.WorkOrder_Id)),
        [(typeof(WorkOrderOperation), nameof(WorkOrderOperation.WorkOrder))] =
            (NavigateType.ManyToOne, nameof(WorkOrderOperation.WorkOrder_Id)),
        [(typeof(WorkOrderUserField), nameof(WorkOrderUserField.WorkOrder))] =
            (NavigateType.ManyToOne, nameof(WorkOrderUserField.WorkOrder_Id))
    };
}
```

**项目事实：** 工单的 `UserFields` 指向 `WorkOrderUserField`，工序的 `UserFields` 指向另一种类型 `WorkOrderOperationUserField`。本稿只登记前者。导航里的外键名始终写 CLR 属性 `WorkOrder_Id`，其物理列名由 `ColumnNames` 解析。[工单](../Librarys/UDM_OP/Entities/WorkOrder.cs) · [工序](../Librarys/UDM_OP/Entities/WorkOrderOperation.cs) · [工单自定义字段](../Librarys/UDM_OP/Entities/WorkOrderUserField.cs)

## 注册入口与公共约定

`OpcenterSqlSugarExtensions.cs` 只对 `Tables` 中登记的类型应用约定。继承的 `Guid Id` 统一设为非自增主键。`CreatedOn`、`OptimisticVersion`（`byte[]`）和 `UserFieldType`（枚举）随同名标量映射。未登记为导航的复杂属性，如 `Quantity`、`Status` 和工序级集合，默认忽略。

```csharp
using System;
using System.Reflection;
using Opcenter.Sdk.SqlSugar.Mappings.UDM_OP;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar;

public static class OpcenterSqlSugarExtensions
{
    public static ConfigureExternalServices AddOpcenterMappings(this ConfigureExternalServices services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.EntityNameService += (type, table) =>
        {
            if (WorkOrderMappings.Tables.TryGetValue(type, out var name))
                table.DbTableName = name;
        };
        services.EntityService += ConfigureColumn;
        return services;
    }

    private static void ConfigureColumn(PropertyInfo property, EntityColumnInfo column)
    {
        var type = property.ReflectedType;
        if (type is null || !WorkOrderMappings.Tables.ContainsKey(type))
            return;

        var key = (type, property.Name);
        if (WorkOrderMappings.Navigations.TryGetValue(key, out var nav))
        {
            column.Navigat = new Navigate(nav.Kind, nav.ForeignKey);
            column.IsIgnore = true;
            return;
        }

        var valueType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        if (!IsScalar(valueType))
        {
            column.IsIgnore = true;
            return;
        }

        if (WorkOrderMappings.ColumnNames.TryGetValue(key, out var name))
            column.DbColumnName = name;

        if (property.DeclaringType == typeof(EntityBase) && property.Name == nameof(EntityBase.Id))
        {
            column.IsPrimarykey = true;
            column.IsIdentity = false;
        }
        column.IsNullable = new NullabilityInfoContext().Create(property).ReadState == NullabilityState.Nullable;
    }

    private static bool IsScalar(Type type) =>
        type.IsEnum || Type.GetTypeCode(type) != TypeCode.Object ||
        type == typeof(Guid) || type == typeof(DateTimeOffset) ||
        type == typeof(TimeSpan) || type == typeof(byte[]);
}
```

宿主在创建客户端前注册一次。若已配置其他回调，在同一份 `ConfigureExternalServices` 上追加 `AddOpcenterMappings()`。

```csharp
using Opcenter.Sdk.SqlSugar;
using SqlSugar;

var config = new ConnectionConfig
{
    DbType = DbType.SqlServer,
    InitKeyType = InitKeyType.Attribute,
    ConnectionString = connectionString,
    ConfigureExternalServices = new ConfigureExternalServices().AddOpcenterMappings()
};
```

**验证结果。** 文中代码已在 .NET 6、`SqlSugarCore 5.1.4.167` 下编译。内存元数据显示，工单映射 21 列、工序 19 列、工单自定义字段 15 列；四个导航的方向及关联属性、三个主键、两个外键列名和各列可空性均已核对。实际表结构仍待 DDL 确认。

SqlSugar 的回调机制见[实体配置](https://www.donet5.com/Home/Doc?typeId=1182)和[导航配置](https://www.donet5.com/home/Doc?typeId=1188)。

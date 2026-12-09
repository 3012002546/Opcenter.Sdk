# ReferenceData

**项目事实：** 按 OP2307 的 Configuration、Reference、Search、PICore App Reference Guide 中的 Entities、Public Commands 和 Reading Functions，SDK 覆盖以下参考数据入口。

| 发布 App | 实体查询 | Command | Reading Function |
|---|---:|---:|---:|
| [Configuration](../Apps/Configuration) | 3 | 10 | 2 |
| [Reference](../Apps/Reference) | 17 | 67 | 1 |
| [Search](../Apps/Search) | 0 | 1 | 0 |
| [PICore](../Apps/PICore) | 2 | 1 | 1 |
| 合计 | 22 | 79 | 4 |

例如，配置键类型位于 [Configuration_RF](../Librarys/Configuration_RF/Entities)，读取列表的函数位于 [Configuration/ReadingFunctions](../Apps/Configuration/ReadingFunctions)。PICore 同时发布主数据和运行数据接口，此表只计入参考数据。

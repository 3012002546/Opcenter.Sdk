# Opcenter.Sdk 项目约定

## C# 代码风格

- 同一类型内，相邻属性之间保留一个空行。下一属性有 XML 注释或 Attribute 时，空行放在它的注释或 Attribute 之前。
- 每个属性的 XML 注释、Attribute 和属性声明连续书写，作为一组阅读。
- XML 文档注释的起始标签、正文和结束标签各自独占一行。正文较长时可以换行。

## 测试组织

- 新用例统一加到 `tests/Opcenter.Sdk.Tests/OpcenterSdkTests.cs` 的 `OpcenterSdkTests` 类中。

## SqlSugar 依赖

- `Opcenter.Sdk.SqlSugar` 固定使用 `SqlSugarCore 5.1.4.167`。依赖版本变更须由用户明确决定。

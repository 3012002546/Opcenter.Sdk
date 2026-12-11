using Opcenter.Sdk.Librarys.ProductionHistory_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class ProductionHistory_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ContextFields)] = "dbo.ContextFields_Siem_1337469273",
        [typeof(ProductionHistoryRecord)] = "dbo.ProductionHistoryR_1247477467",
        [typeof(ProductionHistoryRecordUpdateDetails)] = "dbo.ProductionHistoryR_2066796202"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ProductionHistoryRecord), nameof(ProductionHistoryRecord.MessageId))] = true,
            [(typeof(ProductionHistoryRecord), nameof(ProductionHistoryRecord.SourceId))] = true,
            [(typeof(ProductionHistoryRecordUpdateDetails), nameof(ProductionHistoryRecordUpdateDetails.FieldType))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ProductionHistoryRecord), nameof(ProductionHistoryRecord.PHRUpdates))] = ToChildren(
                nameof(ProductionHistoryRecordUpdateDetails.PHRRecord_Id),
                nameof(ProductionHistoryRecordUpdateDetails.PHRRecord_IsDeleted)),
            [(typeof(ProductionHistoryRecord), nameof(ProductionHistoryRecord.ContextFields))] = ToChildren(
                nameof(ContextFields.PHRRecord_Id),
                nameof(ContextFields.PHRRecord_IsDeleted)),
            [(typeof(ContextFields), nameof(ContextFields.PHRRecord))] = ToParent(
                nameof(ContextFields.PHRRecord_Id), nameof(ContextFields.PHRRecord_IsDeleted)),
            [(typeof(ProductionHistoryRecordUpdateDetails), nameof(ProductionHistoryRecordUpdateDetails.PHRRecord))] = ToParent(
                nameof(ProductionHistoryRecordUpdateDetails.PHRRecord_Id), nameof(ProductionHistoryRecordUpdateDetails.PHRRecord_IsDeleted))
        };
}

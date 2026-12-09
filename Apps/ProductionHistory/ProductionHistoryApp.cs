using ProductionHistory_MS = Opcenter.Sdk.Librarys.ProductionHistory_MS.Entities;
using ProductionHistory_OP = Opcenter.Sdk.Librarys.ProductionHistory_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the ProductionHistory App.
/// </summary>
public static class ProductionHistoryApp
{
    /// <summary>
    /// Queries the ContextAliasAssociationWithEntity entity set.
    /// </summary>
    public static ODataEntitySet<ProductionHistory_MS.ContextAliasAssociationWithEntity> ContextAliasAssociationWithEntities { get; } = new(OpcenterApps.ProductionHistory, nameof(ProductionHistory_MS.ContextAliasAssociationWithEntity));

    /// <summary>
    /// Queries the ContextFields entity set.
    /// </summary>
    public static ODataEntitySet<ProductionHistory_OP.ContextFields> ContextFields { get; } = new(OpcenterApps.ProductionHistory, nameof(ProductionHistory_OP.ContextFields));

    /// <summary>
    /// Queries the ProductionHistoryRecord entity set.
    /// </summary>
    public static ODataEntitySet<ProductionHistory_OP.ProductionHistoryRecord> ProductionHistoryRecords { get; } = new(OpcenterApps.ProductionHistory, nameof(ProductionHistory_OP.ProductionHistoryRecord));

    /// <summary>
    /// Queries the ProductionHistoryRecordUpdateDetails entity set.
    /// </summary>
    public static ODataEntitySet<ProductionHistory_OP.ProductionHistoryRecordUpdateDetails> ProductionHistoryRecordUpdateDetails { get; } = new(OpcenterApps.ProductionHistory, nameof(ProductionHistory_OP.ProductionHistoryRecordUpdateDetails));
}

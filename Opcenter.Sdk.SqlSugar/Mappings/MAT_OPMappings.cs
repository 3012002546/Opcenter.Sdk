using Opcenter.Sdk.Librarys.MAT_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class MAT_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(MaterialLot)] = "dbo.MaterialLot_Siemen_1503124121",
        [typeof(MaterialLotProperty)] = "dbo.MaterialLotPropert_2085247210",
        [typeof(MaterialLotTemplate)] = "dbo.MaterialLotTemplat_1058786999",
        [typeof(MaterialLotTemplateProperty)] = "dbo.MaterialLotTemplate_547805931",
        [typeof(MaterialTrackingUnit)] = "dbo.MaterialTrackingUni_494706508",
        [typeof(MaterialTrackingUnitAggregate)] = "dbo.MaterialTrackingUni_501508027",
        [typeof(MaterialTrackingUnitAggregateProperty)] = "dbo.MaterialTrackingUn_1438492492",
        [typeof(MaterialTrackingUnitAggregateTemplate)] = "dbo.MaterialTrackingUni_993060729",
        [typeof(MaterialTrackingUnitAggregateTemplateProperty)] = "dbo.MaterialTrackingUn_1196636240",
        [typeof(MaterialTrackingUnitProperty)] = "dbo.MaterialTrackingUn_1899383600",
        [typeof(MaterialTrackingUnitTemplate)] = "dbo.MaterialTrackingUn_1840155486",
        [typeof(MaterialTrackingUnitTemplateProperty)] = "dbo.MaterialTrackingUn_1583982630"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(MaterialLot), nameof(MaterialLot.NId))] = true,
            [(typeof(MaterialLotProperty), nameof(MaterialLotProperty.NId))] = true,
            [(typeof(MaterialLotProperty), nameof(MaterialLotProperty.PropertyType))] = true,
            [(typeof(MaterialLotTemplate), nameof(MaterialLotTemplate.IsDefault))] = true,
            [(typeof(MaterialLotTemplate), nameof(MaterialLotTemplate.NId))] = true,
            [(typeof(MaterialLotTemplateProperty), nameof(MaterialLotTemplateProperty.NId))] = true,
            [(typeof(MaterialLotTemplateProperty), nameof(MaterialLotTemplateProperty.PropertyType))] = true,
            [(typeof(MaterialTrackingUnit), nameof(MaterialTrackingUnit.NId))] = true,
            [(typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.NId))] = true,
            [(typeof(MaterialTrackingUnitAggregateProperty), nameof(MaterialTrackingUnitAggregateProperty.NId))] = true,
            [(typeof(MaterialTrackingUnitAggregateProperty), nameof(MaterialTrackingUnitAggregateProperty.PropertyType))] = true,
            [(typeof(MaterialTrackingUnitAggregateTemplate), nameof(MaterialTrackingUnitAggregateTemplate.IsDefault))] = true,
            [(typeof(MaterialTrackingUnitAggregateTemplate), nameof(MaterialTrackingUnitAggregateTemplate.NId))] = true,
            [(typeof(MaterialTrackingUnitAggregateTemplateProperty), nameof(MaterialTrackingUnitAggregateTemplateProperty.NId))] = true,
            [(typeof(MaterialTrackingUnitAggregateTemplateProperty), nameof(MaterialTrackingUnitAggregateTemplateProperty.PropertyType))] = true,
            [(typeof(MaterialTrackingUnitProperty), nameof(MaterialTrackingUnitProperty.NId))] = true,
            [(typeof(MaterialTrackingUnitProperty), nameof(MaterialTrackingUnitProperty.PropertyType))] = true,
            [(typeof(MaterialTrackingUnitTemplate), nameof(MaterialTrackingUnitTemplate.IsDefault))] = true,
            [(typeof(MaterialTrackingUnitTemplate), nameof(MaterialTrackingUnitTemplate.NId))] = true,
            [(typeof(MaterialTrackingUnitTemplateProperty), nameof(MaterialTrackingUnitTemplateProperty.NId))] = true,
            [(typeof(MaterialTrackingUnitTemplateProperty), nameof(MaterialTrackingUnitTemplateProperty.PropertyType))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(MaterialLot), nameof(MaterialLot.Quantity)),
            (typeof(MaterialLot), nameof(MaterialLot.Status)),
            (typeof(MaterialTrackingUnit), nameof(MaterialTrackingUnit.Quantity)),
            (typeof(MaterialTrackingUnit), nameof(MaterialTrackingUnit.Status)),
            (typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.Quantity)),
            (typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.Status))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(MaterialLot), nameof(MaterialLot.Properties))] = ToChildren(
                nameof(MaterialLotProperty.MaterialLot_Id),
                nameof(MaterialLotProperty.MaterialLot_IsDeleted)),
            [(typeof(MaterialLotTemplate), nameof(MaterialLotTemplate.Properties))] = ToChildren(
                nameof(MaterialLotTemplateProperty.MaterialLotTemplate_Id),
                nameof(MaterialLotTemplateProperty.MaterialLotTemplate_IsDeleted)),
            [(typeof(MaterialTrackingUnit), nameof(MaterialTrackingUnit.Properties))] = ToChildren(
                nameof(MaterialTrackingUnitProperty.MaterialTrackingUnit_Id),
                nameof(MaterialTrackingUnitProperty.MaterialTrackingUnit_IsDeleted)),
            [(typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.Properties))] = ToChildren(
                nameof(MaterialTrackingUnitAggregateProperty.MaterialTrackingUnitAggregate_Id),
                nameof(MaterialTrackingUnitAggregateProperty.MaterialTrackingUnitAggregate_IsDeleted)),
            [(typeof(MaterialTrackingUnitAggregateTemplate), nameof(MaterialTrackingUnitAggregateTemplate.Properties))] = ToChildren(
                nameof(MaterialTrackingUnitAggregateTemplateProperty.MaterialTrackingUnitAggregateTemplate_Id),
                nameof(MaterialTrackingUnitAggregateTemplateProperty.MaterialTrackingUnitAggregateTemplate_IsDeleted)),
            [(typeof(MaterialTrackingUnitTemplate), nameof(MaterialTrackingUnitTemplate.Properties))] = ToChildren(
                nameof(MaterialTrackingUnitTemplateProperty.MaterialTrackingUnitTemplate_Id),
                nameof(MaterialTrackingUnitTemplateProperty.MaterialTrackingUnitTemplate_IsDeleted)),
            [(typeof(MaterialLot), nameof(MaterialLot.MaterialTrackingUnits))] = ToChildren(
                nameof(MaterialTrackingUnit.MaterialLot_Id), nameof(MaterialTrackingUnit.MaterialLot_IsDeleted)),
            [(typeof(MaterialLotProperty), nameof(MaterialLotProperty.MaterialLot))] = ToParent(
                nameof(MaterialLotProperty.MaterialLot_Id), nameof(MaterialLotProperty.MaterialLot_IsDeleted)),
            [(typeof(MaterialLotTemplateProperty), nameof(MaterialLotTemplateProperty.MaterialLotTemplate))] = ToParent(
                nameof(MaterialLotTemplateProperty.MaterialLotTemplate_Id), nameof(MaterialLotTemplateProperty.MaterialLotTemplate_IsDeleted)),
            [(typeof(MaterialTrackingUnit), nameof(MaterialTrackingUnit.MaterialLot))] = ToParent(
                nameof(MaterialTrackingUnit.MaterialLot_Id), nameof(MaterialTrackingUnit.MaterialLot_IsDeleted)),
            [(typeof(MaterialTrackingUnit), nameof(MaterialTrackingUnit.MaterialTrackingUnitAggregate))] = ToParent(
                nameof(MaterialTrackingUnit.MaterialTrackingUnitAggregate_Id), nameof(MaterialTrackingUnit.MaterialTrackingUnitAggregate_IsDeleted)),
            [(typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnitAggregatePosition))] = ToParent(
                nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnitAggregatePosition_Id), nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnitAggregatePosition_IsDeleted)),
            [(typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnitAggregates))] = ToChildren(
                nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnitAggregatePosition_Id), nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnitAggregatePosition_IsDeleted)),
            [(typeof(MaterialTrackingUnitAggregate), nameof(MaterialTrackingUnitAggregate.MaterialTrackingUnits))] = ToChildren(
                nameof(MaterialTrackingUnit.MaterialTrackingUnitAggregate_Id), nameof(MaterialTrackingUnit.MaterialTrackingUnitAggregate_IsDeleted)),
            [(typeof(MaterialTrackingUnitAggregateProperty), nameof(MaterialTrackingUnitAggregateProperty.MaterialTrackingUnitAggregate))] = ToParent(
                nameof(MaterialTrackingUnitAggregateProperty.MaterialTrackingUnitAggregate_Id), nameof(MaterialTrackingUnitAggregateProperty.MaterialTrackingUnitAggregate_IsDeleted)),
            [(typeof(MaterialTrackingUnitAggregateTemplateProperty), nameof(MaterialTrackingUnitAggregateTemplateProperty.MaterialTrackingUnitAggregateTemplate))] = ToParent(
                nameof(MaterialTrackingUnitAggregateTemplateProperty.MaterialTrackingUnitAggregateTemplate_Id), nameof(MaterialTrackingUnitAggregateTemplateProperty.MaterialTrackingUnitAggregateTemplate_IsDeleted)),
            [(typeof(MaterialTrackingUnitProperty), nameof(MaterialTrackingUnitProperty.MaterialTrackingUnit))] = ToParent(
                nameof(MaterialTrackingUnitProperty.MaterialTrackingUnit_Id), nameof(MaterialTrackingUnitProperty.MaterialTrackingUnit_IsDeleted)),
            [(typeof(MaterialTrackingUnitTemplateProperty), nameof(MaterialTrackingUnitTemplateProperty.MaterialTrackingUnitTemplate))] = ToParent(
                nameof(MaterialTrackingUnitTemplateProperty.MaterialTrackingUnitTemplate_Id), nameof(MaterialTrackingUnitTemplateProperty.MaterialTrackingUnitTemplate_IsDeleted))
        };
}

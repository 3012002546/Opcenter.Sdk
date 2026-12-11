using Opcenter.Sdk.Librarys.PITnT_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PITnT_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(EquipmentOperationTracking)] = "dbo.EquipmentOperation_1454680689",
        [typeof(EquipmentOperationTrackingProperty)] = "dbo.EquipmentOperation_1224731610",
        [typeof(EquipmentOperationTrackingPropertyAttribute)] = "dbo.EquipmentOperationT_144648749",
        [typeof(MTUOperationMaterial)] = "dbo.MTUOperationMateri_1953736380",
        [typeof(MTUOperationTracking)] = "dbo.MTUOperationTracki_1251369089",
        [typeof(MTUOperationTrackingProperty)] = "dbo.MTUOperationTracki_1982325539",
        [typeof(MTUOperationType)] = "dbo.MTUOperationType_S_1999203700",
        [typeof(MTUTrackingInconsistency)] = "dbo.MTUTrackingInconsi_1851357508"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(EquipmentOperationTracking), nameof(EquipmentOperationTracking.EquipmentId))] = true,
            [(typeof(EquipmentOperationTracking), nameof(EquipmentOperationTracking.Timestamp))] = true,
            [(typeof(EquipmentOperationTrackingProperty), nameof(EquipmentOperationTrackingProperty.NId))] = true,
            [(typeof(EquipmentOperationTrackingProperty), nameof(EquipmentOperationTrackingProperty.PropertyType))] = true,
            [(typeof(EquipmentOperationTrackingPropertyAttribute), nameof(EquipmentOperationTrackingPropertyAttribute.AttributeType))] = true,
            [(typeof(EquipmentOperationTrackingPropertyAttribute), nameof(EquipmentOperationTrackingPropertyAttribute.NId))] = true,
            [(typeof(MTUOperationTracking), nameof(MTUOperationTracking.Timestamp))] = true,
            [(typeof(MTUOperationTrackingProperty), nameof(MTUOperationTrackingProperty.PropertyNId))] = true,
            [(typeof(MTUOperationTrackingProperty), nameof(MTUOperationTrackingProperty.PropertyType))] = true,
            [(typeof(MTUOperationType), nameof(MTUOperationType.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(EquipmentOperationTracking), nameof(EquipmentOperationTracking.Properties))] = ToChildren(
                nameof(EquipmentOperationTrackingProperty.TrackedEquipment_Id),
                nameof(EquipmentOperationTrackingProperty.TrackedEquipment_IsDeleted)),
            [(typeof(EquipmentOperationTrackingProperty), nameof(EquipmentOperationTrackingProperty.Attributes))] = ToChildren(
                nameof(EquipmentOperationTrackingPropertyAttribute.TrackedProperty_Id),
                nameof(EquipmentOperationTrackingPropertyAttribute.TrackedProperty_IsDeleted)),
            [(typeof(MTUOperationMaterial), nameof(MTUOperationMaterial.MTUOperationsSource))] = ToChildren(
                nameof(MTUOperationTracking.SourceMaterial_Id),
                nameof(MTUOperationTracking.SourceMaterial_IsDeleted)),
            [(typeof(MTUOperationMaterial), nameof(MTUOperationMaterial.MTUOperationsDestination))] = ToChildren(
                nameof(MTUOperationTracking.DestinationMaterial_Id),
                nameof(MTUOperationTracking.DestinationMaterial_IsDeleted)),
            [(typeof(MTUOperationTracking), nameof(MTUOperationTracking.Properties))] = ToChildren(
                nameof(MTUOperationTrackingProperty.MTUOperationTracking_Id),
                nameof(MTUOperationTrackingProperty.MTUOperationTracking_IsDeleted)),
            [(typeof(MTUOperationTracking), nameof(MTUOperationTracking.MTUTrackingInconsistencies))] = ToChildren(
                nameof(MTUTrackingInconsistency.MTUOperationTracking_Id),
                nameof(MTUTrackingInconsistency.MTUOperationTracking_IsDeleted)),
            [(typeof(EquipmentOperationTrackingProperty), nameof(EquipmentOperationTrackingProperty.TrackedEquipment))] = ToParent(
                nameof(EquipmentOperationTrackingProperty.TrackedEquipment_Id), nameof(EquipmentOperationTrackingProperty.TrackedEquipment_IsDeleted)),
            [(typeof(EquipmentOperationTrackingPropertyAttribute), nameof(EquipmentOperationTrackingPropertyAttribute.TrackedProperty))] = ToParent(
                nameof(EquipmentOperationTrackingPropertyAttribute.TrackedProperty_Id), nameof(EquipmentOperationTrackingPropertyAttribute.TrackedProperty_IsDeleted)),
            [(typeof(MTUOperationTracking), nameof(MTUOperationTracking.DestinationMaterial))] = ToParent(
                nameof(MTUOperationTracking.DestinationMaterial_Id), nameof(MTUOperationTracking.DestinationMaterial_IsDeleted)),
            [(typeof(MTUOperationTracking), nameof(MTUOperationTracking.OperationType))] = ToParent(
                nameof(MTUOperationTracking.OperationType_Id), nameof(MTUOperationTracking.OperationType_IsDeleted)),
            [(typeof(MTUOperationTracking), nameof(MTUOperationTracking.SourceMaterial))] = ToParent(
                nameof(MTUOperationTracking.SourceMaterial_Id), nameof(MTUOperationTracking.SourceMaterial_IsDeleted)),
            [(typeof(MTUOperationTrackingProperty), nameof(MTUOperationTrackingProperty.MTUOperationTracking))] = ToParent(
                nameof(MTUOperationTrackingProperty.MTUOperationTracking_Id), nameof(MTUOperationTrackingProperty.MTUOperationTracking_IsDeleted)),
            [(typeof(MTUTrackingInconsistency), nameof(MTUTrackingInconsistency.MTUOperationTracking))] = ToParent(
                nameof(MTUTrackingInconsistency.MTUOperationTracking_Id), nameof(MTUTrackingInconsistency.MTUOperationTracking_IsDeleted))
        };
}

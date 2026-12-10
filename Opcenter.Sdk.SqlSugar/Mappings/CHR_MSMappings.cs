using Opcenter.Sdk.Librarys.CHR_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class CHR_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(BillOfQuality)] = "dbo.BillOfQuality_Siem_1380951739",
        [typeof(BoQInspectionOperationLink)] = "dbo.BoQInspectionOperat_761254712",
        [typeof(CharacteristicFailureAssociation)] = "dbo.CharacteristicFail_1153618594",
        [typeof(CharacteristicRepresentationFrequency)] = "dbo.CharacteristicRepre_574157976",
        [typeof(CharacteristicRepresentationReferencedEquipment)] = "dbo.CharacteristicRepre_413538556",
        [typeof(CharacteristicRepresentationReferencedMaterial)] = "dbo.CharacteristicRepre_577078516",
        [typeof(Criticality)] = "dbo.Criticality_Siemens_700643663",
        [typeof(InspectionOperation)] = "dbo.InspectionOperation_547376314",
        [typeof(InspectionOperationProcessDefintionLink)] = "dbo.InspectionOperationP_81599221"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(BillOfQuality), nameof(BillOfQuality.IsCurrent))] = true,
            [(typeof(BillOfQuality), nameof(BillOfQuality.NId))] = true,
            [(typeof(CharacteristicRepresentationFrequency), nameof(CharacteristicRepresentationFrequency.NId))] = true,
            [(typeof(Criticality), nameof(Criticality.IsSystemDefined))] = true,
            [(typeof(Criticality), nameof(Criticality.NId))] = true,
            [(typeof(InspectionOperation), nameof(InspectionOperation.IsCurrent))] = true,
            [(typeof(InspectionOperation), nameof(InspectionOperation.NId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(CharacteristicRepresentationReferencedMaterial), nameof(CharacteristicRepresentationReferencedMaterial.LowerTolerance)),
            (typeof(CharacteristicRepresentationReferencedMaterial), nameof(CharacteristicRepresentationReferencedMaterial.NominalValue)),
            (typeof(CharacteristicRepresentationReferencedMaterial), nameof(CharacteristicRepresentationReferencedMaterial.SampleQuantity)),
            (typeof(CharacteristicRepresentationReferencedMaterial), nameof(CharacteristicRepresentationReferencedMaterial.UpperTolerance))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(BillOfQuality), nameof(BillOfQuality.BoQInspectionOperationLink))] = ToChildren(
                nameof(BoQInspectionOperationLink.BillOfQuality_Id), nameof(BoQInspectionOperationLink.BillOfQuality_IsDeleted)),
            [(typeof(BoQInspectionOperationLink), nameof(BoQInspectionOperationLink.BillOfQuality))] = ToParent(
                nameof(BoQInspectionOperationLink.BillOfQuality_Id), nameof(BoQInspectionOperationLink.BillOfQuality_IsDeleted)),
            [(typeof(InspectionOperationProcessDefintionLink), nameof(InspectionOperationProcessDefintionLink.InspectionOperation))] = ToParent(
                nameof(InspectionOperationProcessDefintionLink.InspectionOperation_Id), nameof(InspectionOperationProcessDefintionLink.InspectionOperation_IsDeleted))
        };
}

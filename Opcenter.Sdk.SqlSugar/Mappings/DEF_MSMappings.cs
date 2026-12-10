using Opcenter.Sdk.Librarys.DEF_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class DEF_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(DCDQualityAction)] = "dbo.QualityAction_Sieme_826740324",
        [typeof(Failure)] = "dbo.Failure_Siemens_Op_1949421172",
        [typeof(FailureChild)] = "dbo.FailureChild_Sieme_1815082456",
        [typeof(FailureParent)] = "dbo.FailureParent_Siem_1194345608",
        [typeof(QualitySubAction)] = "dbo.QualitySubAction_Si_970669077",
        [typeof(Attachment)] = "dbo.Attachment_Siemens__264466462",
        [typeof(QualityAction)] = "dbo.QualityAction_Sieme_826740324"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Failure), nameof(Failure.IsCurrent))] = true,
            [(typeof(Failure), nameof(Failure.NId))] = true,
            [(typeof(QualitySubAction), nameof(QualitySubAction.NId))] = true,
            [(typeof(Attachment), nameof(Attachment.NId))] = true,
            [(typeof(QualityAction), nameof(QualityAction.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Failure), nameof(Failure.FailureParents))] = ToChildren(
                nameof(FailureParent.FailureChild_Id), nameof(FailureParent.FailureChild_IsDeleted)),
            [(typeof(FailureChild), nameof(FailureChild.FailureParent))] = ToParent(
                nameof(FailureChild.FailureParent_Id), nameof(FailureChild.FailureParent_IsDeleted)),
            [(typeof(FailureParent), nameof(FailureParent.FailureChild))] = ToParent(
                nameof(FailureParent.FailureChild_Id), nameof(FailureParent.FailureChild_IsDeleted)),
            [(typeof(QualityAction), nameof(QualityAction.SubAction))] = ToChildren(
                nameof(QualitySubAction.Action_Id), nameof(QualitySubAction.Action_IsDeleted)),
            [(typeof(QualitySubAction), nameof(QualitySubAction.Action))] = ToParent(
                nameof(QualitySubAction.Action_Id), nameof(QualitySubAction.Action_IsDeleted))
        };
}

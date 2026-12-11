using Opcenter.Sdk.Librarys.DEF_MS.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class DEF_MSMappings : StandardEntityMappings
{
    private const string AttachmentTable = "dbo.Attachment_Siemens__264466462";
    private const string FailureTable = "dbo.Failure_Siemens_Op_1949421172";
    private const string QualityActionTable = "dbo.QualityAction_Sieme_826740324";

    private static readonly AssociationTable FailureAttachments = new(
        typeof(FailureAttachmentLink),
        "dbo.Attachment-To-Failu_673408799",
        new(AttachmentTable,
            nameof(FailureAttachmentLink.Attachment_Id),
            nameof(FailureAttachmentLink.Attachment_IsDeleted)),
        new(FailureTable,
            nameof(FailureAttachmentLink.Failure_Id),
            nameof(FailureAttachmentLink.Failure_IsDeleted)));

    private static readonly AssociationTable FailureQualityActions = new(
        typeof(FailureQualityActionLink),
        "dbo.Failure-To-Quality_1866271857",
        new(QualityActionTable,
            nameof(FailureQualityActionLink.QualityAction_Id),
            nameof(FailureQualityActionLink.QualityAction_IsDeleted)),
        new(FailureTable,
            nameof(FailureQualityActionLink.Failure_Id),
            nameof(FailureQualityActionLink.Failure_IsDeleted)));

    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(FailureAttachmentLink)] = FailureAttachments.Table,
        [typeof(FailureQualityActionLink)] = FailureQualityActions.Table,
        [typeof(DCDQualityAction)] = QualityActionTable,
        [typeof(Failure)] = FailureTable,
        [typeof(FailureChild)] = "dbo.FailureChild_Sieme_1815082456",
        [typeof(FailureParent)] = "dbo.FailureParent_Siem_1194345608",
        [typeof(QualitySubAction)] = "dbo.QualitySubAction_Si_970669077",
        [typeof(Attachment)] = AttachmentTable,
        [typeof(QualityAction)] = QualityActionTable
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
            [(typeof(DCDQualityAction), nameof(DCDQualityAction.SubAction))] = ToChildren(
                nameof(QualitySubAction.Action_Id),
                nameof(QualitySubAction.Action_IsDeleted)),
            [(typeof(Failure), nameof(Failure.FailureChildren))] = ToChildren(
                nameof(FailureChild.FailureParent_Id),
                nameof(FailureChild.FailureParent_IsDeleted)),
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

    protected override IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>> AssociationNavigations { get; } =
        new Dictionary<(Type, string), Func<Navigate>>
        {
            [(typeof(Attachment), nameof(Attachment.Failures))] = FailureAttachments.FromLeft,
            [(typeof(DCDQualityAction), nameof(DCDQualityAction.Failures))] = FailureQualityActions.FromLeft,
            [(typeof(Failure), nameof(Failure.QualityActions))] = FailureQualityActions.FromRight,
            [(typeof(Failure), nameof(Failure.Attachments))] = FailureAttachments.FromRight,
            [(typeof(QualityAction), nameof(QualityAction.Failures))] = FailureQualityActions.FromLeft
        };

    private sealed class FailureAttachmentLink
    {
        public Guid Attachment_Id { get; set; }

        public long? Attachment_IsDeleted { get; set; }

        public Guid Failure_Id { get; set; }

        public long? Failure_IsDeleted { get; set; }
    }

    private sealed class FailureQualityActionLink
    {
        public Guid QualityAction_Id { get; set; }

        public long? QualityAction_IsDeleted { get; set; }

        public Guid Failure_Id { get; set; }

        public long? Failure_IsDeleted { get; set; }
    }
}

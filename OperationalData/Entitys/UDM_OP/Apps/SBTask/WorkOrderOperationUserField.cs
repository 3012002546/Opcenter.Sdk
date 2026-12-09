using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.UDM_OP.Apps.SBTask;

/// <summary>
/// Defines a Work Order Operation User Field.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public class WorkOrderOperationUserField : Entity<WorkOrderOperationUserField>
{
    /// <summary>
    /// The natural key identifier of the Work Order Operation User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Work Order Operation User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkOrderOperation? WorkOrderOperation { get; set; }

    /// <summary>
    /// The type of the Work Order Operation User Field.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkOrderOperation.
    /// </summary>
    public Guid? WorkOrderOperation_Id { get; set; }
}

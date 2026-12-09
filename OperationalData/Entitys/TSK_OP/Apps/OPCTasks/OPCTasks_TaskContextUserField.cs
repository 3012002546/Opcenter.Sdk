using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.TSK_OP.Apps.OPCTasks;

/// <summary>
/// Defines the User Field related to a Task Context entity.
/// </summary>
[OpcenterApp(OpcenterApps.OPCTasks)]
public class OPCTasks_TaskContextUserField : Entity<OPCTasks_TaskContextUserField>
{
    /// <summary>
    /// The natural key identifier of the Task Context User Field. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Task Context User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public OPCTasks_TaskContext? TaskContext { get; set; }

    /// <summary>
    /// The type of the Task Context User Field.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TaskContext.
    /// </summary>
    public Guid? TaskContext_Id { get; set; }
}

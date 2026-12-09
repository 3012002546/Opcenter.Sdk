using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.BPF_OP.Apps.PICore;

/// <summary>
/// The User Fields for the Work Process Context.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class WorkProcessContextUserField : Entity<WorkProcessContextUserField>
{
    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkProcessContext? Context { get; set; }

    /// <summary>
    /// The natural key identifier of the User Field of the Work Process Context. Maximum length: 255 Part of
    /// the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the User Field of the Work Process Context. Maximum length: 255
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// The type of the User Field of the Work Process Context.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Context.
    /// </summary>
    public Guid? Context_Id { get; set; }
}

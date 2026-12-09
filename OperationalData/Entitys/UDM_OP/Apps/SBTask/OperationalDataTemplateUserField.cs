using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.UDM_OP.Apps.SBTask;

/// <summary>
/// Defines an Operational Data Template User Field.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public class OperationalDataTemplateUserField : Entity<OperationalDataTemplateUserField>
{
    /// <summary>
    /// The natural key identifier of the Operational DataTemplate User Field. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Operational Data Template User Field. Maximum length: 512
    /// </summary>
    public string? UserFieldValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public OperationalDataTemplate? OperationalDataTemplate { get; set; }

    /// <summary>
    /// The type of the Operational Data Template User Field.
    /// </summary>
    public SupportedTypes UserFieldType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by OperationalDataTemplate.
    /// </summary>
    public Guid? OperationalDataTemplate_Id { get; set; }
}

namespace Opcenter.Sdk.MasterData.Entitys.LBM_MS.Apps.EquipmentLabeling;

/// <summary>
/// Defines a Label Tag.
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentLabeling)]
public class EquipmentLabeling_LabelTag : Entity<EquipmentLabeling_LabelTag>
{
    /// <summary>
    /// The natural key identifier of the Label Tag. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Defines a type for the Label Tag. Maximum length: 255
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// A default value for the Label Tag, based on the type. Maximum length: 255
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// Defines a format for the Label Tag. Maximum length: 255
    /// </summary>
    public string? Format { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public EquipmentLabeling_LabelType? LabelType { get; set; }

    /// <summary>
    /// Defines a variable name for the Label Tag. This variable name is used for tag substitution in the file
    /// defined on a Label Template. Maximum length: 255
    /// </summary>
    public string? VariableName { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by LabelType.
    /// </summary>
    public Guid? LabelType_Id { get; set; }
}

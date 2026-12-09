namespace Opcenter.Sdk.OperationalData.Entitys.EQU_OP.Apps.PICore;

/// <summary>
/// Represents a Group of Equipment, which is a collection of Equipment with similar capabilities or which can
/// be used as alternatives in a routing node.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class EquipmentGroup : Entity<EquipmentGroup>
{
    /// <summary>
    /// The natural key identifier of the Equipment Group. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the Equipment Group. Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// A label that classifies the Equipment Group either from a logical or a functional point of view. This
    /// parameter can be used to create implicit relationships among different Equipment Groups. Maximum
    /// length: 255
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// The description of the Equipment Group. Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The collection of Equipment that belong to the Equipment Group.
    /// </summary>
    public List<Equipment>? Equipment { get; set; }

    /// <summary>
    /// The unique identifier of the Equipment Group Configuration from which the Equipment Group is to be
    /// instantiated.
    /// </summary>
    public Guid EquipmentGroupConfigurationId { get; set; }
}

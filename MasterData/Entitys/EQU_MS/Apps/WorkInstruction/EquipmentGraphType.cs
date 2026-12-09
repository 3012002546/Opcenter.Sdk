namespace Opcenter.Sdk.MasterData.Entitys.EQU_MS.Apps.WorkInstruction;

/// <summary>
/// Represents the Type of an Equipment Graph. The types provided by the system are Hierarchy and Flow; you
/// can use this entity to define a custom type.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class EquipmentGraphType : Entity<EquipmentGraphType>
{
    /// <summary>
    /// The natural key identifier of the Equipment Graph Type. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Additional information on the Equipment Graph Type.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The name assigned to the Equipment Graph Type.
    /// </summary>
    public string? Name { get; set; }
}

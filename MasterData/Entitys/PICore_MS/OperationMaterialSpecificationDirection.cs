namespace Opcenter.Sdk.MasterData.Entitys.PICore_MS;

/// <summary>
/// Represents a value that the direction property of the Operation Material Specification can assume. The
/// system provides two values for the direction property: INPUT and OUTPUT. Use this entity to define a
/// custom value for the direction property.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OperationMaterialSpecificationDirection : Entity<OperationMaterialSpecificationDirection>
{
    /// <summary>
    /// The natural identifier of the value. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the value.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the value specifying when it can be used.
    /// </summary>
    public string? Description { get; set; }
}

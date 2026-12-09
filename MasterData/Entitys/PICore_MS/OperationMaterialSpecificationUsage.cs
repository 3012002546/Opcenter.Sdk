namespace Opcenter.Sdk.MasterData.Entitys.PICore_MS;

/// <summary>
/// Represents a value that the usage property of the Operation Material Specification can assume. Use this
/// entity to define a custom value for the usage property.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class OperationMaterialSpecificationUsage : Entity<OperationMaterialSpecificationUsage>
{
    /// <summary>
    /// The natural identifier of the value. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the value.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the value, which specifies when it can be used.
    /// </summary>
    public string? Description { get; set; }
}

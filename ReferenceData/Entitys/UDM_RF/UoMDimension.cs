namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Defines a physical category (for example length, time, volume, etc.). Units of Measures
/// defined for the same physical category are related to the same Unit of Measure Dimension.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class UoMDimension : Entity<UoMDimension>
{
    /// <summary>
    /// The natural key identifier of the Unit of Measure Dimension.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Flag that defines the visibility of the entity. If set to true, the entity is not
    /// displayed within the configuration environment.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool IsHidden { get; set; }

    /// <summary>
    /// Flag indicating if the Unit of Measure Dimension has been created by the system. If set
    /// to true, the Unit of Measure Dimension cannot be deleted.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool IsSystemDefined { get; set; }

    /// <summary>
    /// The name assigned to the Unit of Measure Dimension.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Unit of Measure Dimension.
    /// </summary>
    public string? Description { get; set; }
}

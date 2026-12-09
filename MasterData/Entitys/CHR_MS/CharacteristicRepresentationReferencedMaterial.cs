using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS;

/// <summary>
/// Represents a Referenced Material fon an Inspection Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class CharacteristicRepresentationReferencedMaterial : Entity<CharacteristicRepresentationReferencedMaterial>
{
    /// <summary>
    /// Composition that represents the linked referenced Materials for a Characteristic Representation, if
    /// any.
    /// </summary>
    public CharacteristicRepresentation? CharacteristicRepresentation { get; set; }

    /// <summary>
    /// Natural identifier of the referenced Material. Maximum length: 255
    /// </summary>
    public string? MaterialNId { get; set; }

    /// <summary>
    /// Revision of the referenced Material. Maximum length: 255
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// The quantity of sample to be collected and the Unit of Measure to express the quantity.
    /// </summary>
    public QuantityType? SampleQuantity { get; set; }

    /// <summary>
    /// The lower tolerance value of Variable Characteristic based on the Material.
    /// </summary>
    public QuantityType? LowerTolerance { get; set; }

    /// <summary>
    /// The upper tolerance value of Variable Characteristic based on the Material.
    /// </summary>
    public QuantityType? UpperTolerance { get; set; }

    /// <summary>
    /// The nominal value of Variable Characteristic based on the Material.
    /// </summary>
    public QuantityType? NominalValue { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicRepresentation.
    /// </summary>
    public Guid? CharacteristicRepresentation_Id { get; set; }
}
